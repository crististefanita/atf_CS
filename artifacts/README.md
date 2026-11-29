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
