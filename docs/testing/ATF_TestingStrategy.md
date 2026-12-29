# Strategia de testare ATF C#

[Alegerea nivelului](#choose-test-level) · [Matricea modulelor](#module-test-matrix) · [Selecții native](#native-selections) · [Dovada UI](#ui-operation-proof)

## Pe scurt

ATF C# rulează contractul comun Shop prin Playwright și Selenium. [Inventarul verificărilor](../Testing.md) listează selecțiile și numărul cazurilor native.

<a id="choose-test-level"></a>

## Alege proba

| Nivel | Perimetru |
| --- | --- |
| Unitar | Calcule deterministe, construirea cererilor și reguli de configurare. |
| Componentă | Contracte izolate cu intrări controlate, inclusiv checkout local și verificarea furnizorului de browser. |
| Integrare | Colaborare reală, cum ar fi invocarea punții JVM de raportare din .NET și confruntarea rezultatului. |
| E2E | Parcursuri Shop selectate explicit în aplicația configurată, cu un cont sintetic pregătit când este necesar. |

Alege cea mai mică probă care poate observa defectul. Rulează aplicația pe fiecare furnizor relevant când schimbarea afectează browserul real sau parcursul complet.

## Păstrează dovezile

- Rezultatele native NUnit identifică selecția executată și verdictul.
- Extent păstrează cazul, comportamentul așteptat și observat și comparațiile originale.
- Verifică HTML-ul salvat și auditul lui față de revizia și rularea arhivate.

Consultă [regulile de guvernanță](../governance/Governance.md) și [catalogul rapoartelor](../../artifacts/reports/README.md) pentru admiterea și păstrarea dovezilor.

<a id="module-test-matrix"></a>

## Matricea modulelor

Responsabilitățile urmează modulele din [Atf.slnx](../../Atf.slnx).

Consultă [selecțiile native](#native-selections) pentru a alege dovada necesară.

| Modul | Implicit | Explicit | Granița verificată |
| --- | --- | --- | --- |
| [atf-core](../../atf-core/README.md) | Unitar · Componentă | — | Configurație, căi relative la rădăcină și păstrarea cauzelor |
| [atf-api](../../atf-api/README.md) | Unitar · Componentă | — | Validarea cererilor HTTP, anonimizare și dovezi pasive |
| [atf-ui](../../atf-ui/README.md) | Componentă | — | Observări, validare și diagnosticarea traficului pasiv |
| [atf-playwright](../../atf-playwright/README.md) | Componentă | [Local](#native-selections) | Captură Playwright, eliberarea resurselor și operații în browser |
| [atf-selenium](../../atf-selenium/README.md) | Componentă | [Local](#native-selections) | Captură Selenium, responsabilitatea driverului și operații în browser |
| [atf-reporting](../../atf-reporting/README.md) | Componentă · Integrare | — | Publicare Extent, valori de audit și rezultate terminale |
| [atf-nunit](../../atf-nunit/README.md) | Unitar · Componentă · Integrare | — | Runner nativ, pregătire, omitere și eliberare amânată |
| [atf-shop-contracts](../../atf-shop-contracts/README.md) | Unitar | — | Așteptări pentru comandă, totaluri și reguli pentru dovezi API |
| [atf-shop](../../atf-shop/README.md) | Componentă | [Shop](#native-selections) | Componente de cont și checkout, parcursuri de cumpărare în aplicație |
| [atf-rag](../../atf-rag/README.md) | Componentă | — | Domeniul surselor, identitatea octeților și intervalele citărilor |
| [atf-governance](../../atf-governance/README.md) | Unitar · Componentă · Integrare | — | Responsabilități, documentație și admiterea dovezilor păstrate |

- `Local` selectează proba de integrare în browser pe o pagină controlată.
- `Shop` selectează scenariile aplicației pe unul dintre cele două motoare.
- Verificările parametrizate și fișierele ajutătoare rămân în responsabilitatea modulului. Selecția de rulare stabilește cazurile executate.

<a id="native-selections"></a>

## Selecții native

| Scop | Selecție | Dovadă |
|---|---|---|
| Contracte locale | [`test.ps1`](../../test.ps1) | Rezultate native pentru module |
| Integrare browser | [`-ProviderBrowser`](../../test.ps1) | [Playwright](../../atf-playwright/src/test/BrowserComponentTests.cs) · [Selenium](../../atf-selenium/src/test/BrowserComponentTests.cs) |
| Aplicația Shop | [`-IncludeUi`](../../test.ps1) | Rezultatul nativ, auditul și raportul Extent al motorului |

[Verificarea selecțiilor](../../atf-governance/src/main/Policy/TestInventoryRules.cs) controlează inventarul modulelor și trimiterile către aceste declarații.

<a id="ui-operation-proof"></a>

## Dovada UI

Într-un caz UI + API, corelează răspunsul original cu factura afișată.

[Contractele Shop](../../atf-shop/README.md).
