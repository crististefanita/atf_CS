# Biblioteci Java publicate

## Pe scurt

ATF include artefactele exacte ale producătorului selectate pentru acest proiect. Cele două punți Java expun operații precise către .NET.

| Bibliotecă | Pereche selectată | Proveniență |
|---|---|---|
| Reporting | [JAR](atf-reporting-1.0.0-j34.jar) · [POM](atf-reporting-1.0.0-j34.pom) | [Metadate de raportare](library-provenance.json) |
| Governance Kit | [JAR](atf-governance-kit-1.0.0-g19.jar) · [POM](atf-governance-kit-1.0.0-g19.pom) | [Metadate de guvernanță](governance-provenance.json) |
| Core | [JAR](atf-core-1.0.0-c6.jar) · [POM](atf-core-1.0.0-c6.pom) | [Metadate de guvernanță](governance-provenance.json) |

## Pachetul Reporting adoptat

[JAR-ul](atf-reporting-1.0.0-j34.jar) și [POM-ul](atf-reporting-1.0.0-j34.pom) se distribuie împreună. [Calificarea producătorului](https://github.com/crististefanita/atf_j0/blob/main_RO/release/reporting/1.0.0-j34/README.md) le leagă de sursă și de testele native.

Build-ul proiectului selectează această versiune. Vezi [verificarea consumatorului](../artifacts/reporting-j34/README.md).

## Verifică granița producătorului

- [Verificările de raportare](../atf-reporting/src/test/Atf.Reporting.Checks.csproj) verifică rendererul încărcat și transportul nativ.
- [Verificările de guvernanță](../atf-governance/src/test/Atf.Governance.Checks.csproj) verifică perechea selectată, regulile comune Markdown și revizia modificării testelor.
- [Catalogul istoric al rapoartelor](../artifacts/reports/README.md) leagă rendererul original de domeniul capturii.
