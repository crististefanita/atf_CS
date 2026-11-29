# Biblioteca publicată originală

## Pe scurt

JAR-ul și POM-ul Java originale se păstrează octet cu octet. Identitatea producătorului
selectat și valorile SHA-256 sunt în [proveniența bibliotecii](../library-provenance.json).

- Publicația deține API-ul dovezilor, rendererul și inspectorul artefactelor.
- [Proveniența conversiei](../conversion-provenance.json) leagă snapshot-ul sursei selectate.
- Verificările perechii fizice și JAR-ului încărcat validează octeții, nu doar eticheta versiunii.

| Artefact | Coordonată | Rol |
|---|---|---|
| [Reporting JAR](atf-reporting-1.0.0-j26.jar) | atf.api:atf-reporting:1.0.0-j26 | Renderer și API public originale |
| [Reporting POM](atf-reporting-1.0.0-j26.pom) | Aceeași publicație | Versiuni de dependențe declarate |

## Verifică granița producătorului

Folosește [guvernanța sursei](../tests/Atf.Governance.Checks/ProjectGovernanceTests.cs) pentru
perechea fizică și [verificările raportării](../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj)
pentru publicația încărcată. Numerele istorice ale producătorului nu demonstrează o rulare nouă.

Înlocuiește perechea doar prin selectarea explicită și explicată a unei publicații.
Sursa rendererului aparține publicației Java, în afara punții consumatorului.
