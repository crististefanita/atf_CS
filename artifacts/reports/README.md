# Report catalog

Each real provider publishes the original Java Extent extent-report.html after report
closure and artifact inspection. Selected current exports are ignored generated
files, not source documents.

| Selection | Evidence owner | Required acceptance |
|---|---|---|
| current/playwright | Same catalog scenario through Playwright .NET | Native PASS and four reported comparisons |
| current/selenium | Same catalog scenario through Selenium .NET | Native PASS and four reported comparisons |

The adjacent execution receipt identifies the source revision, engine, physical
publication hash and original report. [Testing](../../docs/Testing.md) explains
the run selection; [reporting](../../docs/Reporting.md) explains business evidence.

## Git-versioned snapshots

[Playwright](accepted/playwright/extent-report.html) and [Selenium](accepted/selenium/extent-report.html) are complete HTML files from the original JAR. The [manifest](accepted/manifest.json) binds the tested revision and hashes of HTML, TRX and rendering receipt. Both editions retain identical snapshots; they do not automatically claim to cover later source changes. Refresh only after qualification.

Each snapshot records the native UI source revision and the consumer presentation hash separately. Removing the single inline profile recovers the original rendered bytes and their recorded hash. Refresh snapshots only after native and offline rendering acceptance.
