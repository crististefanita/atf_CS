# Java reporting bridge

## At a glance

Java 21 hosts the exact original Reporting publication. The C# adapter launches an
owned process using argument-list APIs, then exchanges UTF-8 JSON-lines.

- The bridge composes evidence; the original JAR owns rendering and artifact inspection.
- stdout carries protocol acknowledgements; publication diagnostics go to stderr.
- [Reporting checks](../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) exercise the real JAR and protocol faults.

## Who owns the request and result?

```mermaid
flowchart LR
    Request["Typed request"] -->|correlates| Channel["Owned channel"] -->|calls| Jar["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary>Legend — correlation and publication</summary>

Each request has a versioned owner ID; replies must match it. The channel transports caller evidence, while the original publication renders HTML. Java code does not execute application UI.

</details>

<details>
<summary>Protocol groups and measured limits</summary>

| Group | Owner | Admission |
|---|---|---|
| hello / open | Runtime identity and run | Loaded hash must match provenance |
| case / ready | One invocation | Finish the previous case first |
| event / failure / skip | Caller observations | Retain comparison values and original causes |
| cleanup / finish | Terminal evidence | Cleanup precedes reconciled outcome |
| flush / audit / close | Closed inventory and artifact | Reject unfinished or contradicted evidence |

Protocol version is 1. Both [C# transport](../src/Atf.Reporting/JavaReportTransport.cs)
and [Java admission](src/main/java/com/atf/bridge/Bridge.java) cap a line at
16,777,216 UTF-16 code units through string length checks. This is not a UTF-8 byte cap;
the existing diagnostic uses the historical wording 16 MiB.

</details>

## Presentation stays a consumer concern

The original JAR remains unchanged. One packaged CSS profile adjusts geometry;
removing it recovers the original HTML hash. Artifact and profile inspection precede
acceptance; observations, verdicts, scripts and original styles are preserved.

See [reporting](../docs/Reporting.md) and the [build declaration](pom.xml).
