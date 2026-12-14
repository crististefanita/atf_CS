# Responsabilitatea și păstrarea artefactelor

## Pe scurt

Dovada are o rulare producătoare, o revizie de sursă testată și o graniță de acceptanță.
Ieșirile generate și snapshot-urile versionate selectate au cicluri de viață diferite.

## Când devine ieșirea generată acceptată?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Run["Execution"] -->|produces| Evidence["Run evidence"] -->|qualifies| Review["Acceptance gate"] -->|selects| Snapshot["Accepted snapshot"]
```

<details>
<summary><strong>Legendă — execuția nu înseamnă acceptanță automată</strong></summary>

- Rularea produce rezultate native și dovezi în raport.
- Calificarea compară rezultatele, sensul artefactului și randarea; doar domeniul selectat trecut devine snapshot acceptat.
- Un fișier HTML singur nu reprezintă acceptanță.

</details>

<details>
<summary>Referințe</summary>

- [Catalogul dovezilor](reports/README.md)
- [Strategia de testare](../docs/Testing.md)

</details>

| Director | Conținut | Păstrare |
|---|---|---|
| test-results | TRX de modul, XML NUnit intern și controale de proces | Generat; păstrează calificarea selectată separat |
| test-results/governance/ | Fișiere TRX ale verificărilor selectate | În afara catalogului public; folosește un director distinct pe rulare |
| runs | HTML Extent per rulare, cu capturi inline | Generat; director unic per rulare |
| reports/current | Exporturi selectate opțional per motor | Generat; actualizează doar după calificare |
| reports/accepted | Două snapshot-uri guvernate și confirmări alăturate | Versionat; selecțiile vechi se recuperează din Git |

## Păstrează dovezi utile

- Fiecare rulare primește un director unic, păstrând rezultatele native originale.
- Păstrează imaginile verificărilor și confirmările lângă dosarul calificării selectate.
- Comite doar fișiere extent-report.html calificate și confirmările native/de randare guvernate.
- Păstrează revizia sursei și hash-urile exacte când actualizezi snapshot-ul selectat.

[Catalogul rapoartelor](reports/README.md), [strategia de testare](../docs/Testing.md) și
[semantica raportării](../docs/Reporting.md) identifică responsabilii producerii și acceptării.

[Controlul comun pentru rapoarte](../.github/workflows/report-artifacts.yml) verifică destinațiile din [profilul proiectului](../config/atf-report-artifacts.json).
