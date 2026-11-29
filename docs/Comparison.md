# Java and .NET: preserved behavior, explicit limits

Compare implementations by owned contracts and executed evidence. The maintained
example is one neutral catalog method with four business comparisons; source identity
is recorded in [conversion provenance](../conversion-provenance.json).

## What is shared, and who still owns the verdict?

```mermaid
flowchart LR
    Contract["Shared expectations"] -->|executes in| Java["Java runner"]
    Contract -->|executes in| DotNet["NUnit runner"]
    Java -->|publishes| Jar["Original Java JAR"]
    DotNet -->|calls via bridge| Jar
    Jar -->|renders| Evidence["Extent evidence"]
```

<details>
<summary>Legend — shared publication, separate native authority</summary>

The implementations share business intent and the original reporting API. Java publishes in process; .NET uses an owned bridge process. Each runner retains its native outcomes, independently of the shared HTML renderer.

</details>

| Boundary | Java implementation | .NET implementation |
|---|---|---|
| Pages | Neutral UI contract | Same selectors and expectations through asynchronous UI |
| Provider selection | Captured before setup | Same two identities; neutral application body |
| Native outcome | TestNG | NUnit body and teardown outcomes |
| Report scope | Suite-owned session | Fixture-owned run with invocation cases |
| Renderer | Original JAR in process | Same physical JAR in an owned process |
| Secondary failures | Suppressed causes | Atf.Suppressed preserves first-cause ownership |

## Assess each claim at its own level

| Axis | Required evidence | Interpretation limit |
|---|---|---|
| Reusable architecture | Source and declared dependency direction | Source review does not prove a browser run |
| Behavior | Original native result and observed comparisons | A single scenario does not establish broad application coverage |
| Readability | Rendered checkpoints and interaction receipt | Screenshots alone do not prove a business verdict |
| Portability | Actual relocated execution and admitted paths | One OS/browser matrix does not prove every platform |
| Governance | Independent rejected defects and repaired examples | Static bounds do not prove all natural-language meaning |

Use [testing](Testing.md) for current selection, [reporting](Reporting.md) for evidence
semantics and [feedback](feedback/README.md) for owned gaps. Dated scores and execution
receipts belong beside their acceptance dossier rather than in this stable comparison.

<details>
<summary>Platform and presentation differences</summary>

- .NET requires a JVM for the original publication and adds process startup/transport overhead.
- A geometry-only consumer profile changes the compact layout; original styles stay recoverable.
- Retained qualification covers Windows, .NET 10, Java 21 and selected desktop browsers.
- Historical Java source/readers and a fresh .NET run are different evidence; timings are not identical.

</details>
