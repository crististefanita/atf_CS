# Responsabilitatea și păstrarea artefactelor

Dovezile generate rămân în afara codului de producție. Fiecare execuție primește
un director unic; o rulare ulterioară nu suprascrie rezultatele native originale.

| Director | Dovezi | Păstrare |
|---|---|---|
| test-results | TRX original per modul, XML NUnit intern și jurnale de proces | Păstrează acceptanța selectată; controalele temporare sunt ignorate |
| runs | HTML Extent Java original cu capturi inline | Un director per rulare |
| reports/current | Raport acceptat selectat pentru fiecare motor | Înlocuiește doar după calificare; păstrează selecția anterioară extern |

[Catalogul rapoartelor](reports/README.md), [strategia de testare](../docs/Testing.md)
și [semantica raportării](../docs/Reporting.md) explică responsabilitățile. Existența
unui HTML nu implică acceptanță; rezultatele native și inspecția artefactului trebuie să concorde.

Directorul reports/accepted este versionat: păstrează doar selecția acceptată pentru fiecare motor și dovezile aferente. Directoarele runs, test-results și reports/current rămân ieșiri regenerabile. Capturile acceptate anterioare rămân recuperabile în istoricul Git.

Confirmările de randare offline și imaginile comparațiilor aparțin dosarului acceptanței selectate. Demonstrează comportamentul raportului separat de verdictul aplicației. Versionăm doar extent-report.html acceptat și dovezile native/de randare guvernate.
