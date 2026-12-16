# Atf.UI

<a id="at-a-glance"></a>

## At a glance

Pages call one neutral asynchronous contract. Each comparison publishes an independently computed verdict.

- **Owns:** Engine selection, audited operations and expected/actual comparisons.
- **Boundary:** Providers own browser mechanics; completed actions alone cannot prove acceptance.
- **Verification:** [Native checks](src/test/Atf.UI.Checks.csproj) check single observation, rejection and original-cause preservation.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Use the bounded HTTP and passive evidence APIs | [Declaration](../atf-api/src/main/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.UI.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Page["Page object"] -->|calls| Actions["UiActions"]
    Actions -->|delegates to| Engine["UI contract"]
    Engine -->|implemented by| Playwright["Playwright"]
    Engine -->|implemented by| Selenium["Selenium"]
    Actions -->|compares| Result["Expected and actual"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- The page object uses shared operations and CSS selectors.
- Configuration selects one adapter for the run. The two engine arrows show the available implementations.
- The comparison branch checks the observed value against the scenario expectation.

</details>

<details>
<summary>References</summary>

- [Architecture](../docs/Architecture.md)
- [Reporting](../docs/Reporting.md)

</details>

<a id="ui-interactions"></a>

## UI interactions

Use `UiActions` in page objects. Select the engine at startup and keep the same actions and expectations in the scenario.

| Task | UiActions | When to use it |
|---|---|---|
| Open a page | `OpenAsync` | Navigate to a URI. Wait for business readiness separately. |
| Click a control | `ClickAsync` | Click the first CSS match when actionable. Use a selector that identifies the intended control. |
| Set an input | `FillAsync` | Replace the value in a visible, enabled and editable input. |
| Choose an option | `SelectAsync` | Select a native HTML option by its visible label. |
| Read visible text | `ReadTextAsync` | Read the first matching element once visible and trim outer whitespace. |
| Inspect DOM state | `ObserveAsync` | Read the first match and total match count. Use visibility, enablement, value or selected text in a check. |
| Wait for readiness | `AwaitAsync` | Repeat a state read within one deadline until a predicate succeeds. |
| Check exact text | `ExpectTextAsync` | Compare the observed text with the supplied expectation. |
| Check presence of text | `ExpectNonBlankAsync` | Require a populated value when the specific text can vary. |
| Read the current URL | `CurrentUrlAsync` | Observe the browser URI for a navigation check. |
| Check navigation | `ExpectPathPrefixAsync` | Compare the current URL path with the expected prefix. |
| Check a business outcome | `CheckpointAsync` | Evaluate prepared comparisons and, where needed, captured API results. |
| Start passive capture | `CaptureTrafficAsync` | Observe browser exchanges for the configured origin. |
| Mark an action boundary | `TrafficMarkerAsync` | Take a marker just before the UI action associated with the expected request. |
| Read captured exchanges | `TrafficSinceAsync` | Read original exchanges after that marker. |
| Inspect capture gaps | `TrafficDiagnosticsSinceAsync` | Read capture diagnostics from the same boundary. |

Browser availability, screenshots and resource release belong to the run lifecycle. For traffic, see the [API contract](../atf-api/README.md).

<a id="ui-catalog-example"></a>

### Search and check the product name

Start with prepared `ui`, the catalog URI, the product ID and the expected name from scenario data. The selector identifies the product by ID. The comparison reads the displayed name separately.

```csharp
var resultCss = "a[data-test='product-" + productId + "'] [data-test='product-name']";
await ui.OpenAsync(catalogUri);
await ui.FillAsync("Enter product name", "input#search-query", expectedName);
await ui.ClickAsync("Submit product search", "button[data-test='search-submit']");
await ui.AwaitAsync("Product result is ready", resultCss,
    () => ui.ObserveAsync(resultCss), state => state.Count == 1 && state.Visible);
await ui.ExpectTextAsync("Check product name", resultCss, expectedName);
```

The wait requires one visible match and repeats only the read. The example checks the visible card name. To verify the filter, wait for the application’s results update and check the resulting list.

<a id="ui-select-example"></a>

### Choose an option in a native control

On the registration form, `countryLabel` is the visible country label. Choose the option once and check the selected text.

```csharp
const string countryCss = "select#country";
await ui.SelectAsync("Select registration country", countryCss, countryLabel);
await ui.AwaitAsync("Country option is selected", countryCss,
    () => ui.ObserveAsync(countryCss), state => state.SelectedText == countryLabel);
```

The [example governance check](../atf-governance/src/test/UiCatalogExamplesTests.cs) compiles these snippets against the UI assembly built from this checkout. Update the calls here when the API changes.

For execution details, see [Playwright](../atf-playwright/README.md#ui-provider-behavior) and [Selenium](../atf-selenium/README.md#ui-provider-behavior).

Exactly one provider must match the requested engine before any browser opens.

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.UI.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.UI.Checks.csproj) | Native contracts owned by the module |
| [Browser API observation](src/main/Api/BrowserApi.cs) | Selects captured exchanges and preserves the failure cause. [Component checks](src/test/Api/BrowserApiTests.cs) |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

Failed URL observations publish exactly once through the same failure boundary as text observations. Original causes survive capture and publication issues.

## Readiness deadline

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Wait["Readiness wait"] -->|shares| Deadline["One deadline"]
    Deadline -->|admits| Ready["Timely result"]
    Deadline -->|rejects| Failure["Failure evidence"]
    Failure -->|active read| Release["Deferred release"]
```

<details>
<summary><strong>Legend — deadline and release</strong></summary>

- One monotonic deadline covers polling, each read and the readiness decision.
- Expiry records one failure. A late observation cannot satisfy the wait.
- An active read keeps browser ownership until it exits. The invocation rejects further browser work.

</details>

<details>
<summary><strong>References — implementation and component proof</strong></summary>

[Wait implementation](src/main/UiActions.cs) · [Component checks](src/test/UiContractTests.cs)

</details>

See the [documentation standard](../docs/governance/Documentation.md).
