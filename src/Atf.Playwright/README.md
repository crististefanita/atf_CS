# Atf.Playwright

Furnizorul deține runtime-ul SDK, browserul Chromium, contextul și pagina. Aplică localizarea en-US, durate explicite și viewportul configurat. Locatorii vizează primul rezultat; capturile păstrează viewportul complet. Eșecul configurării eliberează resursele deja alocate.

```mermaid
flowchart LR
    Config["Captured configuration"] --> Runtime["Playwright runtime"] --> Context["Owned browser context"] --> Page["Neutral page operations"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Motorul greșit este respins înaintea creării SDK-ului. Mecanica browserului rămâne în afara paginilor aplicației.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Playwright.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Contextul, browserul și runtime-ul sunt eliberate în ordine, chiar dacă o etapă eșuează. Eșecul runtime-ului nu înlocuiește prima cauză. Controalele interfețelor SDK verifică ordinea și idempotenta fără alocarea unui browser.
