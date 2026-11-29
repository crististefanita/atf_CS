# Original published library

The JAR and POM are copied byte-for-byte from the selected Java framework.
[Library provenance](../library-provenance.json) preserves producer identity and
SHA-256 values. [Conversion provenance](../conversion-provenance.json) binds the
source snapshot. Historical producer counts are not a new .NET execution.

| Artifact | Coordinate | Use |
|---|---|---|
| [Reporting JAR](atf-reporting-1.0.0-j26.jar) | atf.api:atf-reporting:1.0.0-j26 | Original renderer and public evidence API |
| [Reporting POM](atf-reporting-1.0.0-j26.pom) | Same publication | Exact dependency declaration |

Do not copy renderer source or repin an unexplained binary. Runtime admission
checks the physical loaded JAR, not only a declared version string.
