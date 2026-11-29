# Java și .NET: comportament păstrat, limite explicite

Compară implementările prin contractele deținute și dovezile executate. Exemplul
menținut este o metodă neutră de catalog cu patru comparații de business; sursa este
identificată în [proveniența conversiei](../conversion-provenance.json).

## Ce este comun și cine deține verdictul?

```mermaid
flowchart LR
    Contract["Shared expectations"] -->|executes in| Java["Java runner"]
    Contract -->|executes in| DotNet["NUnit runner"]
    Java -->|publishes| Jar["Original Java JAR"]
    DotNet -->|calls via bridge| Jar
    Jar -->|renders| Evidence["Extent evidence"]
```

<details>
<summary>Legendă — publicație comună, autoritate nativă separată</summary>

Implementările împart intenția de business și API-ul original de raportare. Java publică în proces; .NET folosește un proces propriu de punte. Fiecare runner păstrează rezultatele native independent de rendererul HTML comun.

</details>

| Graniță | Implementarea Java | Implementarea .NET |
|---|---|---|
| Pagini | Contract UI neutru | Aceiași selectori și așteptări prin UI asincron |
| Selectarea furnizorului | Capturată înaintea configurării | Aceleași două identități; corp de aplicație neutru |
| Rezultat nativ | TestNG | Rezultate NUnit ale corpului și eliberării |
| Domeniul raportului | Sesiune de suită | Rulare de fixture cu invocări proprii |
| Renderer | JAR original în proces | Același JAR fizic într-un proces propriu |
| Erori secundare | Cauze suprimate | Atf.Suppressed păstrează responsabilitatea primei cauze |

## Evaluează fiecare afirmație la nivelul ei

| Axă | Dovadă necesară | Limita interpretării |
|---|---|---|
| Arhitectură reutilizabilă | Sursă și direcția dependențelor declarate | Revizia sursei nu demonstrează o rulare de browser |
| Comportament | Rezultat nativ original și comparații observate | Un scenariu nu stabilește acoperire amplă de aplicație |
| Lizibilitate | Verificări randate și confirmarea interacțiunii | Capturile singure nu demonstrează verdictul de business |
| Portabilitate | Execuție relocată reală și căi validate | O matrice OS/browser nu dovedește toate platformele |
| Guvernanță | Defecte independente respinse și exemple reparate | Limitele statice nu demonstrează tot sensul limbajului natural |

Folosește [testarea](Testing.md) pentru selecția curentă, [raportarea](Reporting.md) pentru
semantica dovezilor și [feedback-ul](feedback/README.md) pentru abateri. Notele datate și
confirmările execuției aparțin dosarului acceptanței, nu acestei comparații stabile.

<details>
<summary>Diferențe de platformă și prezentare</summary>

- .NET necesită JVM pentru publicația originală și adaugă pornirea/transportul între procese.
- Un profil geometric al consumatorului schimbă vederea compactă; stilurile originale se recuperează.
- Calificarea păstrată acoperă Windows, .NET 10, Java 21 și browsere desktop selectate.
- Sursa/cititoarele Java istorice și rularea .NET nouă sunt dovezi distincte; duratele nu sunt identice.

</details>
