# Functional conversion map

One-to-one conversion preserves responsibilities, configuration keys, the retained
business selection and evidence semantics. [Conversion provenance](../conversion-provenance.json)
identifies the selected source; language syntax and wall-clock timing are platform-specific.

## What remains the same?

```mermaid
flowchart LR
    Contract["Preserved contract"] -->|maps to| CSharp["C# ownership"]
    CSharp -->|executes| Native["NUnit outcome"]
    CSharp -->|publishes via| Jar["Original Java JAR"]
```

<details>
<summary>Legend — preservation with explicit platform ownership</summary>

The source contract maps to .NET owners. NUnit supplies native execution; typed observations still reach the same original Java publication. Shared rendering does not make native outcomes or timing identical.

</details>

<details>
<summary>Module-by-module responsibility map</summary>

| Source owner | .NET owner | Preserved contract |
|---|---|---|
| atf-core | Atf.Core | Immutable settings, comparisons and original causes |
| atf-ui | Atf.UI | Neutral mechanics and one observation per comparison |
| atf-playwright | Atf.Playwright | Owned Chromium lifecycle and full viewport |
| atf-selenium | Atf.Selenium | WebDriver lifecycle and explicit waits |
| atf-reporting | Atf.Reporting + Java bridge | Original API, renderer and inspected inventory |
| atf-testng | Atf.NUnit | Native setup, body, cleanup and outcomes |
| atf-tests | Atf.Tests + checks | Same pages, single method and four expectations |
| atf-governance | Atf.Governance | Source/document boundaries and constructive findings |

</details>

## Necessary platform mappings

| Concern | .NET choice | Preserved meaning |
|---|---|---|
| Native runner | NUnit replaces TestNG | Setup/body/cleanup and success/failure/skip |
| Secondary failures | Exception.Data under Atf.Suppressed | First cause remains primary |
| Provider operations | Asynchronous Task | Same neutral browser intent |
| Configuration | UTF-8 properties and environment overrides | Nine admitted keys captured before setup |
| Publication | Local Java process and exact JAR/POM | Original evidence API and renderer |

The bridge adds interoperability, without expanding application flows. The single
catalog method and four expectations remain unchanged; [testing](Testing.md) owns
the current component selection and evidence limits.

## Verify a conversion claim

- Use the [architecture owner](Architecture.md) for dependency and lifecycle decisions.
- Use [reporting](Reporting.md) for comparison meaning and publication boundaries.
- Inspect original native results and retained artifact receipts before claiming equivalence.

<details>
<summary>Primary platform references</summary>

- [Microsoft .NET installation](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [NUnit context and outcomes](https://docs.nunit.org/articles/nunit/writing-tests/TestContext.html)
- [NUnit setup and teardown](https://docs.nunit.org/articles/nunit/writing-tests/setup-and-teardown.html)
- [Playwright .NET browser selection](https://playwright.dev/dotnet/docs/browsers)

</details>
