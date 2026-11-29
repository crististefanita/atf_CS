# Puntea Java de raportare

Java 21 găzduiește publicația Reporting originală. Maven rezolvă perechea locală
JAR/POM exactă și dependențele declarate. Clientul C# pornește procesul cu o listă
de argumente, fără comenzi construite pentru shell. stdout este rezervat confirmărilor;
diagnosticele bibliotecii sunt trimise în stderr.

| Grup de comenzi | Responsabilitate | Regulă |
|---|---|---|
| hello / open | Identitatea runtime-ului și rularea | Hash-ul JAR-ului încărcat trebuie să corespundă provenienței |
| case / ready | O invocare | Încheie întâi cazul precedent |
| event / failure / skip | Observațiile consumatorului | Păstrează comparațiile și diagnosticele originale |
| cleanup / finish | Dovezi terminale | Eliberarea precedă rezultatul reconciliat |
| flush / audit | Inventarul închis și candidații HTML | Respinge verdictele alterate față de inventarul sursă |
| close | Sesiune și inspectorul artefactului | Nicio invocare activă neîncheiată |

Versiunea protocolului este 1. Cererile au identificatori crescători și limită de
16 MiB per mesaj. Puntea deleagă întreaga randare publicației și nu poate executa UI.
Vezi [raportarea](../docs/Reporting.md) și [declarația compilării](pom.xml).

JAR-ul original rămâne neschimbat. ReportPresentation adaugă un profil CSS geometric împachetat, păstrează hash-ul HTML-ului original recuperabil și publică atomic unde sistemul permite. Inspecția originală și cea a profilului preced acceptanța. Nu rescriem observații, verdicte, scripturi sau stiluri originale.
