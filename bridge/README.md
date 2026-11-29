# Java reporting bridge

Java 21 hosts the original Reporting publication. Maven resolves the exact local
JAR/POM and its declared dependencies. The C# client uses argument-list process
launching, not shell-built commands. stdout is reserved for protocol acknowledgements;
library diagnostics go to stderr.

| Command group | Owner | Rule |
|---|---|---|
| hello / open | Runtime identity and report run | Loaded JAR hash must match provenance |
| case / ready | One invocation | Finish the previous case first |
| event / failure / skip | Caller observations | Preserve comparisons and original diagnostics |
| cleanup / finish | Terminal evidence | Cleanup precedes the reconciled outcome |
| flush / audit | Closed inventory and HTML candidates | Reject changed verdicts against the source inventory |
| close | Session and artifact inspector | No active unfinished invocation |

Protocol version is 1. Requests have increasing IDs and a 16 MiB frame limit.
The bridge delegates all rendering to the publication and cannot execute UI.
See [reporting](../docs/Reporting.md) and [build declaration](pom.xml).

The original JAR remains unchanged. ReportPresentation appends one packaged geometry-only CSS profile, retains the recoverable original HTML hash and publishes the result atomically where supported. Original artifact inspection and consumer-profile inspection both precede acceptance. No observation, verdict, script or original style is rewritten.
