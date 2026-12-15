using System.Text;
using System.Text.Json;

namespace Atf.Api;

/// <summary>Settles original CDP observations with up to two bounded reads of the stored body.</summary>
public sealed class PassiveTraffic(TrafficJournal journal, Func<string, Task<PassiveTraffic.Body>> readBody)
{
    private const int PendingLimit = 256;
    private const int MaximumObservations = 2;
    private readonly object gate = new();
    private readonly Dictionary<string, Capture> pending = new(StringComparer.Ordinal);

    public void Accept(string eventName, JsonElement parameters)
    {
        var id = Text(parameters, "requestId");
        if (string.IsNullOrWhiteSpace(id)) return;
        lock (gate)
        {
            if (eventName == "Network.requestWillBeSent")
            {
                RecordRequest(id, parameters);
                return;
            }
            if (!pending.TryGetValue(id, out var capture)) return;
            switch (eventName)
            {
                case "Network.responseReceived":
                    if (parameters.TryGetProperty("response", out var response) && response.ValueKind == JsonValueKind.Object)
                    {
                        capture.Status = Status(response);
                        capture.ContentType = Text(response, "mimeType");
                    }
                    break;
                case "Network.loadingFinished":
                    capture.Ended = Time(parameters);
                    break;
                case "Network.loadingFailed":
                    pending.Remove(id);
                    capture.Ended = Time(parameters);
                    if (capture.ValidStatus) Unavailable(capture, "network-loading-failed");
                    else journal.Failed(capture.Request, "network-loading-failed");
                    break;
            }
        }
    }

    private void RecordRequest(string id, JsonElement parameters)
    {
        if (pending.Remove(id, out var previous)) journal.Failed(previous.Request, "request-id-reused-before-completion");
        if (!parameters.TryGetProperty("request", out var request) || request.ValueKind != JsonValueKind.Object) return;
        var body = Text(request, "postData");
        if (request.TryGetProperty("hasPostData", out var hasValue) && hasValue.ValueKind == JsonValueKind.True && body.Length == 0)
            body = JsonEvidence.Unavailable("original-request-not-readable");

        var admitted = journal.Request(Text(request, "method"), Text(request, "url"), body);
        if (admitted is null) return;
        if (pending.Count == PendingLimit)
        {
            journal.Failed(admitted, "pending-capture-overflow");
            throw new InvalidOperationException("Pending traffic capture exceeded its budget.");
        }
        pending.Add(id, new(admitted, Time(parameters)));
    }

    public async Task FlushAsync()
    {
        KeyValuePair<string, Capture>[] observation;
        lock (gate) observation = pending.ToArray();
        foreach (var (id, capture) in observation)
            await ReadCompletedAsync(id, eagerMutation: false, expected: capture);
    }

    /// <summary>Uses the first stored-body read as soon as the original mutation completes.</summary>
    public Task ObserveCompletedMutationAsync(string requestId) => ReadCompletedAsync(requestId, eagerMutation: true);

    private async Task ReadCompletedAsync(string id, bool eagerMutation, Capture? expected = null)
    {
        var capture = BeginRead(id, eagerMutation, expected);
        if (capture is null) return;

        string? body = null;
        try { body = (await readBody(id)).Decoded(); }
        catch (Exception failure) when (failure is not OperationCanceledException)
        {
            // The next observation can retry this stored-body read once.
        }
        finally { FinishRead(id, capture, body); }
    }

    private Capture? BeginRead(string id, bool eagerMutation, Capture? expected)
    {
        lock (gate)
        {
            if (!pending.TryGetValue(id, out var capture) || capture.Ended is null || capture.Reading) return null;
            if (expected is not null && !ReferenceEquals(capture, expected)) return null;
            if (eagerMutation && (!capture.ValidStatus || capture.BodyReads != 0
                || capture.Request.Method is not ("POST" or "PUT" or "PATCH" or "DELETE")))
                return null;
            if (!capture.ValidStatus)
            {
                if (++capture.MetadataObservations >= MaximumObservations)
                {
                    pending.Remove(id);
                    journal.Failed(capture.Request, "response-metadata-unavailable");
                }
                return null;
            }
            capture.BodyReads++;
            capture.Reading = true;
            return capture;
        }
    }

    private void FinishRead(string id, Capture capture, string? body)
    {
        lock (gate)
        {
            if (!pending.TryGetValue(id, out var current) || !ReferenceEquals(current, capture)) return;
            capture.Reading = false;
            if (body is null && capture.BodyReads < MaximumObservations) return;
            pending.Remove(id);
            if (body is null) Unavailable(capture, "original-response-not-readable");
            else journal.Complete(capture.Request, capture.Status, body, capture.ContentType, capture.ElapsedNanos);
        }
    }

    private void Unavailable(Capture capture, string reason) =>
        journal.Complete(capture.Request, capture.Status, JsonEvidence.Unavailable(reason), capture.ContentType, capture.ElapsedNanos);

    private static string Text(JsonElement node, string key) =>
        node.ValueKind == JsonValueKind.Object && node.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
        ? value.GetString()! : "";

    private static int Status(JsonElement response) =>
        response.TryGetProperty("status", out var value) && value.ValueKind == JsonValueKind.Number
        && value.TryGetDouble(out var code) && code is >= 100 and <= 599 && code == Math.Truncate(code) ? (int)code : 0;

    private static double Time(JsonElement node) =>
        node.TryGetProperty("timestamp", out var value) && value.ValueKind == JsonValueKind.Number
        && value.TryGetDouble(out var seconds) && double.IsFinite(seconds) ? seconds : 0;

    public sealed record Body(string Text, bool Base64Encoded)
    {
        public static Body FromProtocol(JsonElement response)
        {
            if (response.ValueKind != JsonValueKind.Object || !response.TryGetProperty("body", out var body)
                || body.ValueKind != JsonValueKind.String)
                throw new InvalidOperationException("Original response body is absent.");
            return new(body.GetString()!, response.TryGetProperty("base64Encoded", out var encoded)
                && encoded.ValueKind == JsonValueKind.True);
        }

        internal string Decoded()
        {
            if (!Base64Encoded) return Text;
            if (Text.Length > ((JsonEvidence.MaximumBytes + 2) / 3) * 4)
                throw new InvalidOperationException("Original body exceeds the capture budget.");
            var bytes = Convert.FromBase64String(Text);
            return new UTF8Encoding(false, true).GetString(bytes);
        }
    }

    private sealed class Capture(TrafficJournal.Pending request, double started)
    {
        public TrafficJournal.Pending Request { get; } = request;
        public int Status { get; set; }
        public string ContentType { get; set; } = "";
        public double? Ended { get; set; }
        public int MetadataObservations { get; set; }
        public int BodyReads { get; set; }
        public bool Reading { get; set; }
        public bool ValidStatus => Status is >= 100 and <= 599;
        public long ElapsedNanos => Ended is double end
            ? (long)Math.Clamp((end - started) * 1_000_000_000, 0, (double)(long.MaxValue / 2)) : 0;
    }
}
