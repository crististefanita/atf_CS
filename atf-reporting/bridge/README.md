# Puntea Java pentru raportare

## Pe scurt

Java 21 găzduiește publicația Reporting originală exactă. Adaptorul C# pornește un proces
propriu prin API-uri cu listă de argumente, apoi schimbă mesaje JSON-lines UTF-8.

- Puntea compune dovezi; JAR-ul original deține randarea și inspecția artefactelor.
- stdout transportă confirmările protocolului; diagnozele publicației ajung în stderr.
- [Verificările Reporting](../src/test/Atf.Reporting.Checks.csproj) exercită JAR-ul real și erorile protocolului.

## Cine deține cererea și rezultatul?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Request["Typed request"] -->|correlates| Channel["Owned channel"] -->|calls| Jar["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary><strong>Legendă — corelare și publicare</strong></summary>

- Fiecare cerere are un identificator de responsabil și o versiune; răspunsurile trebuie să corespundă.
- Canalul transportă dovezile apelantului, iar publicația originală generează HTML.
- Codul Java nu execută UI-ul aplicației.

</details>

<details>
<summary>Referințe</summary>

- [atf-reporting](../README.md)
- [Raportare](../../docs/Reporting.md)

</details>

<details>
<summary><strong>Grupurile protocolului și limitele măsurate</strong></summary>

| Grup | Responsabil | Validare |
|---|---|---|
| hello / open | Identitate de runtime și rulare | Hash-ul încărcat corespunde provenienței |
| case / ready | O singură invocare | Invocarea precedentă trebuie finalizată |
| event / failure / skip | Observațiile apelantului | Păstrează valorile comparațiilor și cauzele originale |
| cleanup / finish | Dovezi terminale | Eliberarea precede rezultatul reconciliat |
| flush / audit / close | Inventar închis și artefact | Respinge dovezi nefinalizate sau contradictorii |

Versiunea protocolului este 1. [Transportul C#](../src/main/JavaReportTransport.cs) și [admiterea Java](src/main/java/com/atf/reporting/bridge/Bridge.java) limitează o linie la 16,777,216 unități de cod UTF-16 prin verificarea lungimii șirului.

Nu este o limită de octeți UTF-8; diagnoza existentă păstrează formularea istorică 16 MiB.

</details>

## Ieșirile de raportare și audit

JAR-ul Reporting publică HTML-ul Extent. Puntea consemnează hash-ul HTML și
dovezile cazurilor în `audit.json`. Rapoartele istorice de catalog păstrează
[profilul original de prezentare](historical/extent-responsive.css) în manifestul propriu.

Vezi [raportarea](../../docs/Reporting.md) și [declarația de build](pom.xml).

Răspunsul de audit citește previzualizarea comparației. Deschide detaliile valorii în Extent pentru a citi valoarea integrală.

[Modulul de guvernanță](../../atf-governance/README.md) deține puntea Java separată pentru verificările Markdown comune.
