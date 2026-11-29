# Atf.Reporting

Adaptorul .NET trimite observații tipizate printr-un canal Java serializat. Pornirea verifică JAR-ul original încărcat efectiv. Adaptorul Java definește inventarul fazelor și comparațiilor; publicația generează și inspectează Extent. Auditul candidaților poate respinge un verdict HTML modificat față de inventarul închis.

```mermaid
flowchart LR
    Evidence["C# comparisons + PNG"] --> Protocol["Versioned JSON-lines"] --> Publication["Original Java JAR"] --> HTML["Inspected Extent HTML"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Proiectul depinde doar de Core. Publicația deține CSS și interacțiunea; nu este selectat un renderer .NET.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Reporting.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |
