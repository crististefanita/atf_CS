# Atf.Tests

Producția conține doar CatalogPage și ProductPage. Proiectul de verificări compune NUnit și cei doi furnizori, apoi rulează metoda neutră de catalog existentă. Sunt păstrați aceiași selectori și patru așteptări de business din sursă. Corpul business nu conține ramificări după furnizor.

```mermaid
flowchart LR
    Catalog["Observe first named product"] --> Detail["Open selected product"] --> Identity["Check route and name"] --> Action["Check purchase-action text"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Scenariul citește demonstrația publică configurată. Helperele și verificările componentelor aparțin modulelor responsabile.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Tests.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |
