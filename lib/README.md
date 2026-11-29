# Biblioteca publicată originală

JAR-ul și POM-ul sunt copiate octet cu octet din framework-ul Java selectat.
[Proveniența bibliotecii](../library-provenance.json) păstrează identitatea producătorului
și valorile SHA-256. [Proveniența conversiei](../conversion-provenance.json) fixează
snapshotul sursei. Numerele istorice ale producătorului nu reprezintă o execuție .NET nouă.

| Artefact | Coordonată | Utilizare |
|---|---|---|
| [JAR Reporting](atf-reporting-1.0.0-j26.jar) | atf.api:atf-reporting:1.0.0-j26 | Renderer original și API public de dovezi |
| [POM Reporting](atf-reporting-1.0.0-j26.pom) | Aceeași publicație | Declarația exactă a dependențelor |

Nu copia sursa rendererului și nu schimba hash-ul unui binar neexplicat. Validarea
runtime-ului verifică JAR-ul încărcat fizic, nu doar o versiune declarată.
