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

Proiectul depinde doar de Core. Publicația deține CSS-ul original și interacțiunea. Un profil al consumatorului, legat prin hash, ajustează geometria compactă; nu este selectat un renderer .NET.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Reporting.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

O sesiune cu EOF, răspuns corupt sau cerere trimisă și anulată nu este reutilizată. Respingerea corelată a unei operații permite în continuare cereri valide. Oprirea și accesul la canal au un singur responsabil; testele de componentă verifică și eliberarea concurentă.

Eliberarea raportului este comună apelanților concurenți. Căile candidaților sunt rezolvate față de rădăcina proiectului capturată. Fișierul publicat este extent-report.html. Vezi [auditul de randare](../../tests/Report.RenderChecks/README.md).

Observațiile întrerupte păstrează mecanicile finalizate sub dovada erorii. O acțiune finală nevalidată respinge PASS; saltul intenționat își păstrează contextul și rămâne SKIP. Vezi [contractul raportării](../../docs/Reporting.md).
