using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;

namespace Atf.Api;

/// <summary>Explicit, bounded HTTP operations for an independently selected service origin.</summary>
public sealed class ApiClient : IDisposable
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private readonly Uri origin;
    private readonly TimeSpan timeout;
    private readonly HttpClient client;

    public ApiClient(Uri origin, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(origin);
        if (!origin.IsAbsoluteUri || origin.Scheme != Uri.UriSchemeHttps || origin.Host.Length == 0
            || origin.UserInfo.Length != 0 || origin.Query.Length != 0 || origin.Fragment.Length != 0
            || timeout <= TimeSpan.Zero)
            throw new ArgumentException("API operations require an HTTPS origin and a positive timeout.");

        this.origin = origin;
        this.timeout = timeout;
        client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        {
            Timeout = Timeout.InfiniteTimeSpan
        };
    }

    public Task<ApiResult> GetAsync(string path, string? bearerToken = null, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Get, path, null, bearerToken, cancellationToken);

    public Task<ApiResult> PostAsync(string path, JsonNode body, string? bearerToken = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SendAsync(HttpMethod.Post, path, body, bearerToken, cancellationToken);
    }

    private async Task<ApiResult> SendAsync(HttpMethod method, string path, JsonNode? body, string? bearerToken,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (!path.StartsWith('/') || path.StartsWith("//", StringComparison.Ordinal) || path.Contains('#') || path.Contains('\\')
            || !Uri.TryCreate(origin, path, out var address) || address.GetLeftPart(UriPartial.Authority) != origin.GetLeftPart(UriPartial.Authority))
            throw new ArgumentException("API operation requires an absolute path on its configured origin.", nameof(path));

        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(timeout);
        using var request = new HttpRequestMessage(method, address);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (bearerToken is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        if (body is not null)
        {
            var json = body.ToJsonString();
            if (Encoding.UTF8.GetByteCount(json) > JsonEvidence.MaximumBytes)
                throw new ArgumentException("API request exceeded the declared budget.", nameof(body));
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, budget.Token);
        await using var stream = await response.Content.ReadAsStreamAsync(budget.Token);
        var buffer = new byte[JsonEvidence.MaximumBytes + 1];
        var count = await stream.ReadAtLeastAsync(buffer, buffer.Length, false, budget.Token);
        if (count > JsonEvidence.MaximumBytes) throw new InvalidOperationException("API response exceeded the declared budget.");
        return new ApiResult((int)response.StatusCode, JsonEvidence.Read(StrictUtf8.GetString(buffer, 0, count)));
    }

    public void Dispose() => client.Dispose();
}

public sealed record ApiResult(int Status, JsonNode? Body)
{
    public override string ToString() => $"API result HTTP {Status} [body withheld]";
}
