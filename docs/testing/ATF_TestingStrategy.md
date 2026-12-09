# ATF C# testing strategy

## At a glance

ATF C# uses the shared Shop contract through Playwright and Selenium. This document defines test scope and acceptable evidence. The [testing guide](../Testing.md) keeps the selection commands, case inventory and audit instructions.

## Select the proof

| Level | Scope |
| --- | --- |
| Unit | Deterministic calculations, request construction and configuration rules. |
| Component | Owned contracts with controlled inputs, including local checkout and browser provider checks. |
| Integration | Real collaboration, such as the .NET reporting adapter invoking the JVM bridge and reconciling its output. |
| E2E | Explicit Shop journeys against the configured application with a prepared account fixture where needed. |

Select the smallest check that can detect the failure. Run the application on each relevant provider when a change affects the real browser or the end-to-end journey.

## Keep the evidence

- Native NUnit results identify the actual selection and verdict.
- Extent records the case, expected and observed behavior, and original comparisons.
- Check saved HTML and its audit against the archived source and run identity.

Read the [governance rules](../governance/Governance.md) and [report catalog](../../artifacts/reports/README.md) for admission and retained versions.
