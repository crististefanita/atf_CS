# Active feedback

## At a glance

Track pending work with an owner and an observable closure criterion. Stable rules belong in [governance](../Governance.md).

| ID | Priority | Owner | ToDo and closure criterion |
|---|---|---|---|
| F-032 | P2 | [NUnit](../../atf-nunit/README.md) | Retain measured acquisition, preparation, release and report shutdown durations per run and verify expected phase coverage |
| F-039 | P2 | [Governance](../Governance.md) | Retain native refusal and repair evidence for the matrix routes and NUnit selections. [Review scope](Testing_Selection_Review.md) |
| F-040 | P2 | [Governance](../Governance.md) | Retain the native refusal and repair for the shared RAG selector profile. [Review scope](Testing_Selection_Review.md#rag-selection-scope) |
| F-041 | P2 | [RAG](../../atf-rag/README.md) | Cite only committed Git sources and bind the native reader to the same commit as the pilot. [Acceptance](#rag-source-admission) |
| F-036 | P3 | [RAG](../../atf-rag/README.md) | Add a path-specific diagnostic for malformed UTF-8. A mixed-corpus check must preserve valid citations and reject malformed sources selected explicitly |

<a id="rag-source-admission"></a>

## F-041 · Git source admission

The native reader can cite an ignored Markdown file under `docs/` while the pilot's Git status command reports a clean checkout. Use the reviewed commit as the source inventory and read its regular Git blobs.

| Check | Acceptance |
| --- | --- |
| Native retrieval | Keep an eligible committed document. Exclude an ignored file, an untracked file, a staged addition and a Git link. |
| Explicit source selection | Reject paths absent from the reviewed commit and name the rejected path in the diagnostic. |
| Replay | Bind citations to bytes from the same commit used by the pilot. A local edit cannot alter excerpts. Advancing the commit requires a new capture. |

Keep the existing pilot evidence inventory and retained verdict. Apply F-036 to UTF-8 decoding of admitted blobs.

[Native reader](../../atf-rag/src/main/SourceRetrieval.cs) · [Pilot](../../atf-rag/pilot/pilot.mjs) · [Source checks](../../atf-rag/src/test/SourceRetrievalTests.cs)

## F-034 · Full Shop evidence

Closed on December 9, 2026. Each engine passed the six existing NUnit scenarios. The native comparison admitted the same ordered business evidence, and the admission tests cover foreign TRX files and conflicting product names. [Cohort manifest](../../artifacts/reports/shop-pliers-20261209/manifest.json) · [Native admission tests](../../atf-governance/src/test/NativeRunEvidenceTests.cs)
