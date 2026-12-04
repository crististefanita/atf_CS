using System.Text.Json;
using Atf.Core;

namespace Atf.UI;

/// <summary>One read-only projection used by both providers with the same selector policy.</summary>
public static class DomSnapshot
{
    public const string Script = """
        selector => {
            const nodes = selector.startsWith('xpath=') ? (() => {
                const result = document.evaluate(selector.slice(6), document, null, XPathResult.ORDERED_NODE_SNAPSHOT_TYPE, null);
                return Array.from({length: result.snapshotLength}, (_, index) => result.snapshotItem(index));
            })() : document.querySelectorAll(selector);
            const element = nodes[0];
            if (!element) return {};
            const rect = element.getBoundingClientRect();
            const style = getComputedStyle(element);
            return {
                text: (element.innerText || element.textContent || '').trim(), value: element.value || '',
                href: element.getAttribute('href') || '', selectedText: element.selectedOptions?.[0]?.textContent?.trim() || '',
                display: style.display, visibility: style.visibility,
                visible: rect.width > 0 && rect.height > 0 && style.visibility !== 'hidden' && style.display !== 'none',
                enabled: !element.disabled && element.getAttribute('aria-disabled') !== 'true',
                count: nodes.length, width: rect.width, height: rect.height
            };
        }
        """;

    public static ElementState Read(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty("count", out var count))
            return ElementState.Absent;

        string Text(string name)
        {
            var property = value.GetProperty(name);
            return property.ValueKind == JsonValueKind.Null ? "" : property.ToString();
        }
        return new ElementState(Text("text"), Text("value"), Text("href"), Text("selectedText"), Text("display"),
            Text("visibility"), value.GetProperty("visible").GetBoolean(), value.GetProperty("enabled").GetBoolean(),
            count.GetInt32(), value.GetProperty("width").GetDouble(), value.GetProperty("height").GetDouble());
    }
}
