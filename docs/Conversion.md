# Harta conversiei funcționale

Snapshotul sursei este fixat prin [proveniența conversiei](../conversion-provenance.json).
Echivalența 1:1 păstrează responsabilitățile, cheile de configurare, selecția business
și semantica dovezilor. Nu presupune sintaxă sau durate identice între limbaje.

| Responsabil în sursă | Responsabil .NET | Contract păstrat |
|---|---|---|
| atf-core | Atf.Core | Setări imuabile, comparații și cauze originale |
| atf-ui | Atf.UI | Mecanică neutră și o observație per comparație |
| atf-playwright | Atf.Playwright | Ciclu Chromium propriu și capturi complete de viewport |
| atf-selenium | Atf.Selenium | Ciclu WebDriver și așteptări explicite |
| atf-reporting | Atf.Reporting + punte Java | API publicat original, renderer și inventar inspectat |
| atf-testng | Atf.NUnit | Configurare/corp/eliberare, rezultate native distincte și execuție secvențială |
| atf-tests | Atf.Tests + verificările sale | Aceleași pagini de catalog, scenariu unic și patru așteptări |
| atf-governance | Atf.Governance | Responsabilități, documente, hash-uri ale publicației și remedieri |

## Adaptările necesare platformei

NUnit înlocuiește TestNG; XML-ul său nativ rămâne autoritatea .NET. NUnit păstrează
eșecul original al corpului și adaugă problemele din teardown. Erorile operațiilor C#
păstrează cauzele secundare în Exception.Data, sub Atf.Suppressed, în locul mecanismului
Java pentru excepții suprimate. Async Task înlocuiește apelurile sincrone ale furnizorilor.

Transportul adaugă interoperabilitate, nu un flux nou al aplicației. Cele nouă
proprietăți declarate folosesc UTF-8 key=value și suprascrieri din mediu în locul
proprietăților JVM. Scenariul business păstrat este același; controalele noi vizează exclusiv componentele conversiei. Inventarul curent verificat se află în Testing.md.

JAR-ul și POM-ul publicației rămân exacte. Doar adaptoarele consumatorului și DTO-urile
sunt cod Java în punte. Java nu execută browserul aplicației. Atlas, extinderea API
sau scenarii E2E suplimentare nu fac parte din această conversie.

## Referințe primare ale platformelor

- [Instalarea Microsoft .NET](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [Contextul și rezultatele NUnit](https://docs.nunit.org/articles/nunit/writing-tests/TestContext.html)
- [Configurarea și eliberarea NUnit](https://docs.nunit.org/articles/nunit/writing-tests/setup-and-teardown.html)
- [Selectarea browserelor Playwright .NET](https://playwright.dev/dotnet/docs/browsers)
