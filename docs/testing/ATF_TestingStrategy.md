# Strategia de testare ATF C#

## Pe scurt

ATF C# rulează contractul comun Shop prin Playwright și Selenium. Documentul stabilește perimetrul testelor și dovezile acceptate. [Ghidul de testare](../Testing.md) păstrează comenzile, inventarul cazurilor și instrucțiunile de audit.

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
