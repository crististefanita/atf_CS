# Configuration as a captured contract

Capture the framework properties once, before allocating a browser or report.
File loading and direct construction share admission in [RunConfiguration](../atf-core/src/main/RunConfiguration.cs).

## .NET build configuration

Each .NET project loads the shared build settings through a project-relative import.

| File | Responsibility |
|---|---|
| [Build.props](../config/dotnet/Build.props) | Target framework, compiler, restore and package source |
| [Packages.props](../config/dotnet/Packages.props) | Central package versions imported by the shared build settings |
| [Atf.slnx](../Atf.slnx) | Solution entry point for the CLI and IDE |
| [global.json](../global.json) | SDK selection for commands launched in the checkout |

Project restore uses the public `nuget.org` feed declared in `Build.props`.
NuGet source administration follows the local NuGet configuration.

## How do settings become an invocation?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Input["File + overrides"] -->|validates| Admission["Admission"] -->|captures| Snapshot["Root + settings"] -->|configures| Resources["Resource setup"]
```

<details>
<summary><strong>Legend — admission before allocation</strong></summary>

- The properties file and environment overrides form one input.
- Admission validates paths and values and captures the root. Later working-directory changes leave resources at that root.

</details>

<details>
<summary>References</summary>

- [atf-core](../atf-core/README.md)
- [Architecture](Architecture.md)

</details>

- Unknown keys, duplicates and malformed values fail admission.
- Relative binaries and output resolve against the captured project root.
- Optional binaries must name existing files; an explicit absolute output directory is supported.

<details>
<summary><strong>Exact keys, defaults and admission</strong></summary>

The defaults are in [atf.properties](../config/atf.properties). The file uses UTF-8
key=value syntax, without Java property escape processing.

| Key | Default | Admission |
|---|---|---|
| ui.engine | playwright | playwright or selenium |
| ui.headless | true | Boolean |
| ui.timeout.seconds | 20 | Integer 1..300 in the properties file |
| ui.viewport.width | 1440 | Integer 320..3840 |
| ui.viewport.height | 900 | Integer 200..2160 |
| ui.browser.binary | empty | Optional existing file |
| ui.driver.binary | empty | Optional existing file |
| app.base.url | https://practicesoftwaretesting.com | HTTP(S) host, no embedded credentials |
| reports.directory | artifacts/runs | Captured-root relative; no relative escape |

Direct construction accepts a positive timeout up to 300 seconds; the file parser
requires whole seconds. The [Core checks](../atf-core/src/test/Atf.Core.Checks.csproj)
protect both admission paths.

</details>

## Root and environment ownership

| Input | Meaning | Failure boundary |
|---|---|---|
| ATF_PROJECT_ROOT | Explicit root, with discovery when blank | Root needs Atf.slnx and config/atf.properties |
| ATF_UI_* | Uppercase property key with dots replaced by underscores | Unknown UI overrides are rejected |
| ATF_APP_BASE_URL / ATF_REPORTS_DIRECTORY | Application URL and output overrides | Same admission as file values |
| JAVA_HOME | Java installation; blank selects java through PATH | The bridge must already be built |

- Keep workstation paths outside tracked files.
- Use optional overrides to select a browser or driver explicitly.
- Playwright uses prepared Chromium or a selected executable. Selenium requires a compatible driver.
- Use Playwright's matching Chromium for HTTP evidence across page navigation.
- The configured timeout bounds Selenium driver initialization and browser operations.

<details>
<summary><strong>Use locally installed browser and driver binaries</strong></summary>

```powershell
$env:ATF_UI_ENGINE='selenium'
$env:ATF_UI_BROWSER_BINARY='<installed-browser-path>'
$env:ATF_UI_DRIVER_BINARY='<matching-driver-path>'
./test.ps1 -Engine selenium -IncludeUi
```

</details>

## Reporting settings have a separate owner

[atf.yaml](../config/atf.yaml) configures the Java publication, including extent-report.html and the 240-character assertion preview. It is separate from the nine C# properties.

Candidate inspection resolves paths against the captured root; see [reporting](Reporting.md) and the qualified boundaries in [testing](Testing.md).

## Shop settings and account ownership

| Input | Scope |
|---|---|
| [Shop properties](../config/practice-shop.properties) | API host, named product, quantity, billing and payment expectations |
| `shop.account.file` | Root-relative private test-account properties |
| Public demo configuration | One product, a configured delivery address and Cash on Delivery |

Keep the account file in `config/` with the `.local.properties` suffix. Its values are supplied by the test environment.
