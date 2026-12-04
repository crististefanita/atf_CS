namespace Atf.Core;

/// <summary>An immutable, sanitized observation of one actual request and response.</summary>
public sealed record NetworkExchange
{
    private const string UnavailableCapture = "\"capture\":\"unavailable\"";

    public NetworkExchange(long sequence, string method, Uri url, int status, string requestJson,
        string responseJson, string contentType, long elapsedNanos)
    {
        ArgumentNullException.ThrowIfNull(url);
        if (sequence < 1 || status is < 100 or > 599 || elapsedNanos < 0)
            throw new ArgumentException("Invalid captured network observation.");
        if (!url.IsAbsoluteUri || string.IsNullOrEmpty(url.Host) || url.UserInfo.Length != 0 || url.Fragment.Length != 0)
            throw new ArgumentException("Evidence URL requires a host without credentials or fragment.", nameof(url));

        Sequence = sequence;
        Method = method ?? throw new ArgumentNullException(nameof(method));
        Url = url;
        Status = status;
        RequestJson = requestJson ?? throw new ArgumentNullException(nameof(requestJson));
        ResponseJson = responseJson ?? throw new ArgumentNullException(nameof(responseJson));
        ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        ElapsedNanos = elapsedNanos;
    }

    public long Sequence { get; }
    public string Method { get; }
    public Uri Url { get; }
    public int Status { get; }
    public string RequestJson { get; }
    public string ResponseJson { get; }
    public string ContentType { get; }
    public long ElapsedNanos { get; }
    public bool RequestCaptured => !RequestJson.Contains(UnavailableCapture, StringComparison.Ordinal);
    public bool ResponseCaptured => !ResponseJson.Contains(UnavailableCapture, StringComparison.Ordinal);
}
