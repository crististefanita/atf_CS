# Harta conversiei funcționale

Conversia unu-la-unu păstrează responsabilitățile, cheile de configurare, selecția de
business și semantica dovezilor. [Proveniența conversiei](../conversion-provenance.json)
identifică sursa; sintaxa limbajului și timpul de execuție depind de platformă.

## Ce rămâne la fel?

```mermaid
flowchart LR
    Contract["Preserved contract"] -->|maps to| CSharp["C# ownership"]
    CSharp -->|executes| Native["NUnit outcome"]
    CSharp -->|publishes via| Jar["Original Java JAR"]
```

<details>
<summary>Legendă — păstrarea contractului cu responsabilități explicite</summary>

Contractul sursă este mapat către responsabili .NET. NUnit oferă execuția nativă; observațiile tipizate ajung la aceeași publicație Java originală. Randarea comună nu face identice rezultatele native sau duratele.

</details>

<details>
<summary>Harta responsabilităților, modul cu modul</summary>

| Responsabil sursă | Responsabil .NET | Contract păstrat |
|---|---|---|
| atf-core | Atf.Core | Setări imuabile, comparații și cauze originale |
| atf-ui | Atf.UI | Mecanică neutră și o observație per comparație |
| atf-playwright | Atf.Playwright | Ciclu Chromium propriu și viewport complet |
| atf-selenium | Atf.Selenium | Ciclu WebDriver și așteptări explicite |
| atf-reporting | Atf.Reporting + Java bridge | API original, renderer și inventar inspectat |
| atf-testng | Atf.NUnit | Configurare, corp, eliberare și rezultate native |
| atf-tests | Atf.Tests + checks | Aceleași pagini, o metodă și patru așteptări |
| atf-governance | Atf.Governance | Granițe pentru sursă/documente și constatări constructive |

</details>

## Mapări necesare între platforme

| Aspect | Alegerea .NET | Semnificație păstrată |
|---|---|---|
| Runner nativ | NUnit înlocuiește TestNG | Configurare/corp/eliberare și succes/eșec/omitere |
| Erori secundare | Exception.Data în Atf.Suppressed | Prima cauză rămâne primară |
| Operații ale furnizorului | Task asincron | Aceeași intenție neutră pentru browser |
| Configurație | Proprietăți UTF-8 și suprascrieri de mediu | Nouă chei validate, capturate înaintea configurării |
| Publicare | Proces Java local și JAR/POM exacți | API original pentru dovezi și renderer |

Puntea adaugă interoperabilitate, fără extinderea fluxurilor aplicației. Metoda unică
de catalog și cele patru așteptări se păstrează; [testarea](Testing.md) deține selecția
actuală de componente și limitele dovezilor.

## Verifică o afirmație de conversie

- Folosește [responsabilul arhitecturii](Architecture.md) pentru dependențe și ciclul de viață.
- Folosește [raportarea](Reporting.md) pentru sensul comparațiilor și granițele publicării.
- Inspectează rezultatele native originale și confirmările artefactelor înaintea echivalenței.

<details>
<summary>Referințe primare ale platformelor</summary>

- [Instalarea Microsoft .NET](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [Contextul și rezultatele NUnit](https://docs.nunit.org/articles/nunit/writing-tests/TestContext.html)
- [Configurarea și eliberarea NUnit](https://docs.nunit.org/articles/nunit/writing-tests/setup-and-teardown.html)
- [Alegerea browserului Playwright .NET](https://playwright.dev/dotnet/docs/browsers)

</details>
