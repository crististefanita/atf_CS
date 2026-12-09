using System.Text.Json;
using System.Text.RegularExpressions;
namespace Atf.Governance.Evidence;

/// <summary>Independent semantic oracle for the retained catalog report, separate from browser geometry.</summary>
public static class ReportEvidenceRules
{
    public static IReadOnlyList<Finding> Inspect(JsonElement comparisons, JsonElement actions)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("REPORT-EVIDENCE", "artifacts/reports/accepted", message,
            "Restore the retained source-authored expectations, observed product identity and ordered completed mechanics; a passing badge alone is insufficient"));
        try
        {
            string[][] Rows(JsonElement value) => value.EnumerateArray().Select(row => row.EnumerateArray().Select(cell => cell.GetString() ?? "").ToArray()).ToArray();
            var rows = Rows(comparisons);
            var groups = actions.EnumerateArray().Select(Rows).ToArray();
            if (rows.Length != 4 || rows.Any(row => row.Length != 4) || groups.Length != 2 || groups[0].Length != 2 || groups[1].Length != 1
                || groups.SelectMany(group => group).Any(row => row.Length != 6)) { Add("The comparison/action inventory has the wrong shape"); return findings; }
            var names = new[] { "Catalog product has a name", "Product detail route", "Selected product name is preserved", "Product detail offers its purchase action" };
            for (int index = 0; index < names.Length; index++) if (rows[index][0] != names[index] || rows[index][3] != "✅") Add("Missing or promoted comparison: " + names[index]);
            if (rows[0][1] != "nonblank text" || string.IsNullOrWhiteSpace(rows[0][2])) Add("Catalog name does not satisfy the original nonblank expectation");
            if (rows[1][1] != "path starts with /product/" || !rows[1][2].StartsWith("/product/", StringComparison.Ordinal)) Add("Product route contradicts the source expectation");
            if (rows[2][1] != rows[0][2] || rows[2][2] != rows[0][2]) Add("The selected product identity is not preserved");
            if (rows[3][1] != "Add to cart" || rows[3][2] != "Add to cart") Add("The purchase-action text contradicts the source expectation");
            var mechanics = groups.SelectMany(group => group).ToArray();
            var operations = new[] { "Open page", "Observe first catalog product", "Open the selected product" };
            var targets = new[] { "", "a[data-test^='product-'] [data-test='product-name']", "a[data-test^='product-']" };
            for (int index = 0; index < mechanics.Length; index++)
            {
                var action = mechanics[index];
                if (!Regex.IsMatch(action[0], "^" + Regex.Escape(operations[index]) + @"\s+#" + (index + 1) + "$")) Add("Missing or reordered mechanic: " + operations[index]);
                if (index == 0)
                {
                    if (!Uri.TryCreate(action[1], UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || uri.Host.Length == 0 || uri.UserInfo.Length != 0) Add("The navigation target is not a captured HTTP(S) URL");
                }
                else if (action[1] != targets[index]) Add("The mechanic target differs: " + operations[index]);
                if (action[2] != "operation completes" || action[3] != "completed" || action[5] != "✅" || !Regex.IsMatch(action[4], @"^\d+ ms$")) Add("The completed mechanic has contradictory result or timing fields: " + operations[index]);
            }
        }
        catch (Exception failure) when (failure is JsonException or InvalidOperationException or FormatException) { Add("Malformed semantic evidence: " + failure.Message); }
        return findings;
    }
}
