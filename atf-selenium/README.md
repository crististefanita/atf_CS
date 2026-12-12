# Atf.Selenium

<a id="at-a-glance"></a>

## Pe scurt

Adaptează contractul UI neutru la operații WebDriver. Așteptările explicite limitate și ajustarea viewport-ului păstrează granița configurată a observației.

- **Responsabilitate:** ChromeDriverService, ChromeDriver, așteptările de vizibilitate și observațiile viewport-ului.
- **Graniță:** Compatibilitatea browser/driver se configurează; testele aplicației nu importă WebDriver.
- **Verificare:** [Verificările native](src/test/Atf.Selenium.Checks.csproj) acoperă admiterea și eliberarea. [Contractul în browser local](src/test/BrowserComponentTests.cs) verifică completarea și selecția.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Api | source | `runtime` — Folosește API-urile HTTP limitate și dovezile pasive | [Declarație](../atf-api/src/main/Atf.Api.csproj) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Contracte neutre pentru browser și așteptări | [Declarație](../atf-ui/src/main/Atf.UI.csproj) |
| Selenium.WebDriver | 4.54.0 | `runtime` — Responsabilitatea ChromeDriver și a serviciului | [Declarație](src/main/Atf.Selenium.csproj) |
| Selenium.Support | 4.54.0 | `runtime` — Așteptări limitate pentru vizibilitate și clic | [Declarație](src/main/Atf.Selenium.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.Selenium.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.Selenium.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.Selenium.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Action["Click sau scriere"] -->|localizează| Match["Prima potrivire CSS"]
    Match -->|verifică| Ready["Așteptare explicită"]
    Ready -->|execută în| Browser["Chrome"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- WebDriver folosește prima potrivire CSS. Așteptarea verifică vizibilitatea și starea activă. Completarea cere și un câmp editabil.
- Adaptorul deține driverul și eliberează sesiunea. ChromeDriver aplică limita configurată pentru navigare.
- Transportul acordă cel puțin trei minute, cu o rezervă de cinci secunde peste limitele mai mari ale browserului.
- După acțiune, scenariul așteaptă starea aplicației și face comparația.

</details>

<details>
<summary>Referințe</summary>

- [atf-ui](../atf-ui/README.md)
- [Configurare](../docs/Configuration.md)

</details>

<a id="ui-provider-behavior"></a>

## Comportamentul adaptorului UI

Pornește din [catalogul comun](../atf-ui/README.md#ui-interactions). Urmărește [căutarea unui produs](../atf-ui/README.md#ui-catalog-example) pentru click și verificarea rezultatului sau [selecția nativă](../atf-ui/README.md#ui-select-example) pentru alegerea după etichetă.

| Operație | Comportament în browser |
|---|---|
| Navigare | WebDriver deschide URI-ul. Folosește o observație DOM ca să verifici când aplicația este pregătită. |
| Click și scriere | Așteptările explicite verifică vizibilitatea și starea activă. Completarea cere și un câmp editabil. |
| Citire și selecție | Citirea textului așteaptă vizibilitatea. Selecția nativă folosește eticheta opțiunii. Observația DOM inspectează prima potrivire. |

Când elementul rămâne ascuns sau inactiv, verifică starea pe care o așteaptă scenariul. Dacă WebDriver a găsit elementul, dar clickul eșuează, inspectează ce se află deasupra țintei.

[Implementarea adaptorului](src/main/SeleniumEngine.cs).

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.Selenium.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.Selenium.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

Quit închide și eliberează WebDriver conform [contractului Selenium](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebDriver.html). Adaptorul nu repetă Dispose pe driver; eliberarea serviciului este încercată separat chiar când Quit eșuează.

Vezi [standardul documentației](../docs/governance/Documentation.md).
