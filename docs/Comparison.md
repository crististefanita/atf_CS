# Java and .NET: preserved behavior, explicit limits

The source revision and original files are recorded in [conversion provenance](../conversion-provenance.json).
The maintained application remains one neutral catalog scenario with four business
comparisons. Additional checks protect component behavior rather than expanding application flows.

```mermaid
flowchart LR
    Contract["One neutral business flow"] --> Java["Java / TestNG"]
    Contract --> DotNet["C# / NUnit"]
    Java --> Jar["Original Reporting publication"]
    DotNet --> Pipe["Versioned local process boundary"]
    Pipe --> Jar
    Jar --> Evidence["Extent + independently checked outcomes"]
```

<details>
<summary>Legend — implementation and proof</summary>

Arrows show implementation and publication boundaries. Both implementations call
the same original Reporting API; their native runners retain independent authority.
An unchanged renderer does not prove browser or lifecycle success by itself.

</details>

| Boundary | Java implementation | .NET implementation |
|---|---|---|
| Business pages | Neutral UI contract | Same selectors and expectations behind asynchronous UI |
| Selection | Configuration before setup | Same two provider identities and admission |
| Native outcome | TestNG | NUnit body and teardown outcomes |
| Report scope | Suite-owned session | Fixture-owned session and invocation cases |
| Renderer | Published JAR in process | Same physical JAR in an owned Java process |
| Release failure | First cause plus suppressed exceptions | Same order through Core helpers and Atf.Suppressed |
| Root discovery | Blank JVM override falls back to discovery | Blank environment override follows the same rule |
| Portability proof | Retained Java qualification | Fresh .NET build, Unicode roots and relocated JAR startup |

## What the current review verifies

Diagnostic or phase publication cannot gate browser release. Provider cleanup
attempts every owner and keeps the first cause. The component controls reject
the original defects and check the repaired behavior; native NUnit probes still
use the original Java reporting publication.

The visible [test strategy](Testing.md) is bound to source annotations and runner
selection. SDK qualifiers and project basenames cannot bypass declared ownership.
The [feedback ledger](feedback/README.md) records acceptance of these repairs.

## Interpretation limits

Functional equivalence does not mean identical timing or runner XML. The .NET
process boundary adds a JVM startup requirement and publication overhead. Current
qualification covers Windows, .NET 10, Java 21 and the selected desktop browser;
other operating systems and long-run timing stability are not established.

Java source comparison and retained Java evidence are identified separately from
fresh .NET execution. Historical producer counts are not a new producer run.

The compact consumer profile is an explicit .NET delivery difference: the original Java style blocks remain byte-identical, with one additional geometry profile. A retained application E2E report from the Java reference calibrates phase hierarchy and evidence ownership; it is historical evidence, not a fresh Java run.

Comparison separates reusable architecture, evidence meaning, report readability and the breadth of retained examples. A larger application suite is not inferred from the single catalog example. Fresh .NET native/rendering acceptance is distinguished from read-only Java source review and historical readers. Reference identities, selected file hashes and assessment limits belong to the dated acceptance dossier.
