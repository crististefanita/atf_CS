using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Atf.Api;

/// <summary>Parses bounded JSON and replaces private data before evidence leaves the capture boundary.</summary>
public static partial class JsonEvidence
{
    public const int MaximumBytes = 262_144;
    private static readonly JsonDocumentOptions Options = new() { MaxDepth = 64, AllowDuplicateProperties = false };
    private static readonly HashSet<string> PrivateNames = new(StringComparer.Ordinal)
    {
        "password", "email", "phone", "firstname", "lastname", "address", "street", "city", "state",
        "postalcode", "dob", "dateofbirth", "authorization", "token", "accesstoken", "refreshtoken",
        "ipaddress", "cookie", "setcookie", "secret", "apikey", "clientsecret", "bearer"
    };

    public static bool PrivateName(string name)
    {
        var key = NonLetters().Replace(name, "").ToLowerInvariant();
        return PrivateNames.Contains(key) || PrivateNames.Contains(OwnerPrefix().Replace(key, ""))
            || key.EndsWith("password", StringComparison.Ordinal);
    }

    public static JsonNode? Read(string? value)
    {
        if (value is null || Encoding.UTF8.GetByteCount(value) > MaximumBytes)
            throw new ArgumentException("JSON input exceeds the capture budget.", nameof(value));

        try
        {
            return JsonNode.Parse(value, documentOptions: Options);
        }
        catch (JsonException)
        {
            throw new ArgumentException("Input requires valid bounded JSON with unique keys.", nameof(value));
        }
    }

    public static string Sanitized(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        try
        {
            var parsed = Read(value);
            Redact(parsed);
            return parsed?.ToJsonString() ?? "null";
        }
        catch (ArgumentException)
        {
            return Unavailable("invalid-or-oversized-json");
        }
    }

    internal static string Unavailable(string reason) =>
        new JsonObject { ["capture"] = "unavailable", ["reason"] = reason }.ToJsonString();

    private static void Redact(JsonNode? value)
    {
        if (value is JsonObject node)
        {
            foreach (var item in node.ToArray())
            {
                if (PrivateName(item.Key))
                    node[item.Key] = item.Value is null || item.Value is JsonValue scalar
                        && scalar.TryGetValue<string>(out var text) && string.IsNullOrWhiteSpace(text)
                        ? "[absent]" : "[redacted]";
                else Redact(item.Value);
            }
        }
        else if (value is JsonArray array)
        {
            foreach (var item in array) Redact(item);
        }
    }

    [GeneratedRegex("[^A-Za-z]")]
    private static partial Regex NonLetters();

    [GeneratedRegex("^(?:billing|shipping|guest|customer)")]
    private static partial Regex OwnerPrefix();
}
