# Original published library

## At a glance

The original Java JAR and POM are preserved byte-for-byte. Their selected producer
identity and SHA-256 values are in [library provenance](../library-provenance.json).

- The publication owns the evidence API, renderer and artifact inspector.
- [Conversion provenance](../conversion-provenance.json) binds the selected source snapshot.
- Physical and loaded-JAR checks verify bytes, rather than accepting a version label.

| Artifact | Coordinate | Role |
|---|---|---|
| [Reporting JAR](atf-reporting-1.0.0-j26.jar) | atf.api:atf-reporting:1.0.0-j26 | Original renderer and public API |
| [Reporting POM](atf-reporting-1.0.0-j26.pom) | Same publication | Declared dependency versions |

## Verify the producer boundary

Use [source governance](../tests/Atf.Governance.Checks/ProjectGovernanceTests.cs) for
the physical pair and [reporting checks](../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj)
for the loaded publication. Historical producer counts do not establish a new run.

Replace the pair only through an explicit, explained publication selection.
The renderer source is owned by the Java publication, outside the consumer bridge.
