# Java reporting bridge

## At a glance

Java 21 hosts the exact original Reporting publication. The C# adapter launches an
owned process using argument-list APIs, then exchanges UTF-8 JSON-lines.

- The bridge composes evidence; the original JAR owns rendering and artifact inspection.
- stdout carries protocol acknowledgements; publication diagnostics go to stderr.
- [Reporting checks](../src/test/Atf.Reporting.Checks.csproj) exercise the real JAR and protocol faults.

## Who owns the request and result?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Request["Typed request"] -->|correlates| Channel["Owned channel"] -->|calls| Jar["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary><strong>Legend — correlation and publication</strong></summary>

- Each request has a versioned owner ID; replies must match it.
- The channel transports caller evidence, while the original publication renders HTML.
- Java code does not execute application UI.

</details>

<details>
<summary>References</summary>

- [atf-reporting](../README.md)
- [Reporting](../../docs/Reporting.md)

</details>

<details>
<summary><strong>Protocol groups and measured limits</strong></summary>

| Group | Owner | Admission |
|---|---|---|
| hello / open | Runtime identity and run | Loaded hash must match provenance |
| case / ready | One invocation | Finish the previous case first |
| event / failure / skip | Caller observations | Retain comparison values and original causes |
| cleanup / finish | Terminal evidence | Cleanup precedes reconciled outcome |
| flush / audit / close | Closed inventory and artifact | Reject unfinished or contradicted evidence |

Protocol version is 1. Both [C# transport](../src/main/JavaReportTransport.cs) and [Java admission](src/main/java/com/atf/reporting/bridge/Bridge.java) cap a line at 16,777,216 UTF-16 code units through string length checks.

This is not a UTF-8 byte cap; the existing diagnostic uses the historical wording 16 MiB.

</details>

## Report and audit outputs

The Reporting JAR publishes Extent HTML. The bridge records the HTML digest and
the case evidence in `audit.json`. Historical catalog reports retain their original
[presentation profile](historical/extent-responsive.css) under their own manifest.

See [reporting](../../docs/Reporting.md) and the [build declaration](pom.xml).

The audit response reads the comparison preview. Open the value disclosure in Extent to read the complete value.

The [governance module](../../atf-governance/README.md) owns the separate Java bridge for shared Markdown checks.
