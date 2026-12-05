# Atf.UI

<a id="at-a-glance"></a>

## Pe scurt

Paginile apelează un singur contract asincron neutru. Fiecare comparație publică un verdict calculat independent.

- **Responsabilitate:** Selectarea motorului, operații auditabile și comparații între așteptări și observații.
- **Graniță:** Furnizorii dețin mecanica browserului; acțiunile finalizate nu demonstrează singure acceptanța.
- **Verificare:** [Verificările native](src/test/Atf.UI.Checks.csproj) verifică observația unică, respingerea și păstrarea cauzei originale.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Folosește API-urile HTTP limitate și dovezile pasive | [Declarație](../atf-api/src/main/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.UI.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Page["Obiect de pagină"] -->|apelează| Actions["UiActions"]
    Actions -->|delegă| Engine["Contract UI"]
    Engine -->|folosește| Playwright["Playwright"]
    Engine -->|folosește| Selenium["Selenium"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Obiectul de pagină exprimă intenția prin operații comune și selectori CSS.
- Configurația selectează un singur adaptor pentru rulare.
- Adaptorul execută acțiunea. Comparația decide dacă rezultatul este cel așteptat.

</details>

<details>
<summary>Referințe</summary>

- [Arhitectură](../docs/Architecture.md)
- [Raportare](../docs/Reporting.md)

</details>

<a id="ui-interactions"></a>

## Interacțiuni UI

Folosește `UiActions` în obiectele de pagină. Alege motorul la pornire și păstrează aceleași acțiuni și așteptări în scenariu.

| Acțiune | UiActions | Când o folosești |
|---|---|---|
| Deschide pagina | `OpenAsync` | Navighează la un URI. Verifică separat când pagina este pregătită pentru acțiune. |
| Apasă un control | `ClickAsync` | Apasă prima potrivire CSS când permite interacțiunea. Alege un selector care identifică precis controlul. |
| Completează un câmp | `FillAsync` | Înlocuiește valoarea într-un câmp vizibil, activ și editabil. |
| Alege o opțiune | `SelectAsync` | Selectează o opțiune HTML nativă după eticheta vizibilă. |
| Citește textul vizibil | `ReadTextAsync` | Citește prima potrivire când devine vizibilă și elimină spațiile de la capete. |
| Inspectează starea DOM | `ObserveAsync` | Citește prima potrivire și numărul total. Poți verifica vizibilitatea, starea activă, valoarea sau textul selectat. |
| Așteaptă starea dorită | `AwaitAsync` | Repetă citirea stării într-un singur termen până când condiția este îndeplinită. |
| Verifică textul exact | `ExpectTextAsync` | Compară textul observat cu valoarea așteptată. |
| Verifică prezența textului | `ExpectNonBlankAsync` | Cere o valoare completată când textul concret poate varia. |
| Verifică navigarea | `ExpectPathPrefixAsync` | Compară calea URL curentă cu prefixul așteptat. |
| Verifică un rezultat de business | `CheckpointAsync` | Evaluează comparațiile pregătite și, unde este cazul, rezultatele API capturate. |
| Pornește captura pasivă | `CaptureTrafficAsync` | Observă schimburile browserului pentru originea configurată. |
| Marchează începutul acțiunii | `TrafficMarkerAsync` | Ia un reper imediat înainte de acțiunea UI asociată cererii așteptate. |
| Citește schimburile capturate | `TrafficSinceAsync` | Citește schimburile originale apărute după reper. |
| Inspectează lipsurile din captură | `TrafficDiagnosticsSinceAsync` | Citește diagnosticul capturii pornind de la același reper. |

Disponibilitatea browserului, capturile de ecran și închiderea resurselor țin de ciclul de viață al rulării. Pentru trafic, consultă [contractul API](../atf-api/README.md).

### Exemplu de căutare în catalog

Exemplul primește un `ui` pregătit și un selector `productCss` pentru produsul așteptat. Căutarea apasă butonul o singură dată. Așteptarea repetă citirea rezultatului.

```csharp
await ui.OpenAsync(catalogUri);
await ui.FillAsync("Enter product name", "input#search-query", productName);
await ui.ClickAsync("Submit product search", "button[data-test='search-submit']");
await ui.AwaitAsync("Product result appears", productCss,
    () => ui.ObserveAsync(productCss), state => state.Visible);
```

Pentru diferențele de execuție, vezi [Playwright](../atf-playwright/README.md#ui-provider-behavior) și [Selenium](../atf-selenium/README.md#ui-provider-behavior).

Exact un furnizor trebuie să corespundă motorului cerut înainte de deschiderea browserului.

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.UI.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.UI.Checks.csproj) | Contracte native deținute de modul |
| [Observare API din browser](src/main/Api/BrowserApi.cs) | Selectează schimburile capturate și păstrează cauza eșecului. [Probe de componentă](src/test/Api/BrowserApiTests.cs) |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

Observațiile URL eșuate sunt publicate o singură dată prin aceeași graniță de eroare ca observațiile text. Cauzele originale supraviețuiesc problemelor de captură și publicare.

## Termenul așteptării

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Wait["Readiness wait"] -->|shares| Deadline["One deadline"]
    Deadline -->|admits| Ready["Timely result"]
    Deadline -->|rejects| Failure["Failure evidence"]
    Failure -->|active read| Release["Deferred release"]
```

<details>
<summary><strong>Legendă — termen și eliberare</strong></summary>

- Același termen, calculat cu un ceas monoton, acoperă verificările, citirile și decizia de acceptare.
- Expirarea înregistrează un singur eșec. O observație întârziată nu poate valida așteptarea.
- Citirea activă păstrează sesiunea până la încheiere. Invocarea respinge operațiile noi în browser.

</details>

<details>
<summary><strong>Referințe — implementare și verificarea componentei</strong></summary>

[Implementarea așteptării](src/main/UiActions.cs) · [Verificări de componentă](src/test/UiContractTests.cs)

</details>

Vezi [standardul documentației](../docs/governance/Documentation.md).
