# Configuration as a captured contract

The flat UTF-8 file [atf.properties](../config/atf.properties) retains the nine
source keys. Both direct construction and file loading use the same admission.
Unknown keys, duplicate entries and malformed values are rejected before resources.

| Key | Default | Admission |
|---|---|---|
| ui.engine | playwright | playwright or selenium |
| ui.headless | true | Boolean |
| ui.timeout.seconds | 20 | Integer 1..300 |
| ui.viewport.width | 1440 | Integer 320..3840 |
| ui.viewport.height | 900 | Integer 200..2160 |
| ui.browser.binary | empty | Optional existing file |
| ui.driver.binary | empty | Optional existing file |
| app.base.url | https://practicesoftwaretesting.com | HTTP(S), host, no embedded credentials |
| reports.directory | artifacts/runs | Relative to captured root; no relative escape |

## Portable paths and overrides

Root discovery walks from the current directory to global.json and the config
file. ATF_PROJECT_ROOT pins the root explicitly when running from outside it.
Relative binaries and output resolve against that captured root, not a later CWD.
An explicitly absolute output directory remains supported.

Environment overrides use ATF_ plus uppercase keys with dots replaced by underscores.
For example, ui.browser.binary becomes ATF_UI_BROWSER_BINARY. Unknown ATF_UI_ keys
are rejected. The parser supports the declared key=value format, not Java escape syntax.

<details>
<summary>Use installed browsers without machine-specific tracked configuration</summary>

```powershell
$env:ATF_UI_ENGINE='selenium'
$env:ATF_UI_BROWSER_BINARY='<installed-browser-path>'
$env:ATF_UI_DRIVER_BINARY='<matching-driver-path>'
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Leave binaries empty to use provider discovery. Playwright needs its matching
installed Chromium or an explicitly selected desktop executable. Selenium needs a
compatible browser/driver pair. [Testing](Testing.md) states the qualified matrix.

ATF_PROJECT_ROOT is trimmed; a blank value enables discovery from the starting directory. Blank or whitespace-only JAVA_HOME selects java from PATH. The transport captures an absolute root before launch while retaining relative classpath arguments.

The report filename is extent-report.html, aligned in the Java bridge, atf.yaml and artifact governance. Candidate inspection resolves relative paths against the captured project root, independently of a later working-directory change.
