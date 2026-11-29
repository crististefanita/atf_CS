# Puntea Java pentru raportare

## Pe scurt

Java 21 găzduiește publicația Reporting originală exactă. Adaptorul C# pornește un proces
propriu prin API-uri cu listă de argumente, apoi schimbă mesaje JSON-lines UTF-8.

- Puntea compune dovezi; JAR-ul original deține randarea și inspecția artefactelor.
- stdout transportă confirmările protocolului; diagnozele publicației ajung în stderr.
- [Verificările Reporting](../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) exercită JAR-ul real și erorile protocolului.

## Cine deține cererea și rezultatul?

```mermaid
flowchart LR
    Request["Typed request"] -->|correlates| Channel["Owned channel"] -->|calls| Jar["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary>Legendă — corelare și publicare</summary>

Fiecare cerere are un identificator de responsabil și o versiune; răspunsurile trebuie să corespundă. Canalul transportă dovezile apelantului, iar publicația originală generează HTML. Codul Java nu execută UI-ul aplicației.

</details>

<details>
<summary>Grupurile protocolului și limitele măsurate</summary>

| Grup | Responsabil | Validare |
|---|---|---|
| hello / open | Identitate de runtime și rulare | Hash-ul încărcat corespunde provenienței |
| case / ready | O singură invocare | Invocarea precedentă trebuie finalizată |
| event / failure / skip | Observațiile apelantului | Păstrează valorile comparațiilor și cauzele originale |
| cleanup / finish | Dovezi terminale | Eliberarea precede rezultatul reconciliat |
| flush / audit / close | Inventar închis și artefact | Respinge dovezi nefinalizate sau contradictorii |

Versiunea protocolului este 1. [Transportul C#](../src/Atf.Reporting/JavaReportTransport.cs)
și [admiterea Java](src/main/java/com/atf/bridge/Bridge.java) limitează o linie la
16,777,216 unități de cod UTF-16 prin verificarea lungimii șirului. Nu este o limită de
octeți UTF-8; diagnoza existentă păstrează formularea istorică 16 MiB.

</details>

## Prezentarea rămâne responsabilitatea consumatorului

JAR-ul original rămâne nemodificat. Un profil CSS inclus ajustează geometria;
eliminarea lui recuperează hash-ul HTML original. Inspecția artefactului și profilului
precede acceptanța; observațiile, verdictele, scripturile și stilurile originale se păstrează.

Vezi [raportarea](../docs/Reporting.md) și [declarația de build](pom.xml).
