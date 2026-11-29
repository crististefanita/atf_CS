# Functional conversion map

The source snapshot is bound by [conversion provenance](../conversion-provenance.json).
One-to-one means preserved responsibilities, configuration keys, business selection
and evidence semantics. It does not mean identical language syntax or wall-clock timings.

| Source owner | .NET owner | Preserved contract |
|---|---|---|
| atf-core | Atf.Core | Immutable settings, comparisons and original causes |
| atf-ui | Atf.UI | Neutral mechanics and one observation per comparison |
| atf-playwright | Atf.Playwright | Owned Chromium lifecycle and full viewport captures |
| atf-selenium | Atf.Selenium | WebDriver lifecycle and explicit waits |
| atf-reporting | Atf.Reporting + Java bridge | Original published API, renderer and inspected inventory |
| atf-testng | Atf.NUnit | Setup/body/cleanup, native success/failure/skip and sequential admission |
| atf-tests | Atf.Tests + its checks | Same catalog pages, single scenario and four expectations |
| atf-governance | Atf.Governance | Owner checks, document contracts, publication hashes and repair hints |

## Necessary platform mappings

NUnit replaces TestNG; its native XML remains the .NET authority. NUnit retains
the original body failure and appends teardown issues. C# operation failures retain
secondary causes in Exception.Data under Atf.Suppressed rather than Java suppressed
exceptions. Async Task replaces synchronous provider calls.

The transport is additional interoperability glue, not a new application flow.
The nine declared properties use UTF-8 key=value syntax and environment overrides
instead of JVM system properties. The retained business scenario is unchanged; additional controls target conversion components only. Testing.md contains the current governed inventory.

The publication JAR/POM remain exact. Only consumer adapters and DTOs are Java
source in the bridge. Java performs no application browser work. No Atlas, API
flow expansion or additional application E2E scenario belongs to this conversion.

## Primary platform references

- [Microsoft .NET installation](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [NUnit context and outcomes](https://docs.nunit.org/articles/nunit/writing-tests/TestContext.html)
- [NUnit setup and teardown](https://docs.nunit.org/articles/nunit/writing-tests/setup-and-teardown.html)
- [Playwright .NET browser selection](https://playwright.dev/dotnet/docs/browsers)
