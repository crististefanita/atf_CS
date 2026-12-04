# Published Java libraries

## At a glance

ATF carries the exact producer artifacts selected for this project. The two Java bridges expose specific library operations to .NET.

| Library | Selected pair | Provenance |
|---|---|---|
| Reporting | [JAR](atf-reporting-1.0.0-j31.jar) · [POM](atf-reporting-1.0.0-j31.pom) | [Reporting metadata](library-provenance.json) |
| Governance Kit | [JAR](atf-governance-kit-1.0.0-g8.jar) · [POM](atf-governance-kit-1.0.0-g8.pom) | [Governance metadata](governance-provenance.json) |
| Core | [JAR](atf-core-1.0.0-c6.jar) · [POM](atf-core-1.0.0-c6.pom) | [Governance metadata](governance-provenance.json) |

## Verify the producer boundary

- [Reporting checks](../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) verify the loaded renderer and native transport.
- [Governance checks](../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) verify the selected pair and exercise the shared Markdown mechanism.
- The [historical report catalog](../artifacts/reports/README.md) binds the original renderer and capture scope.
