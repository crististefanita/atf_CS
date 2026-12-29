# Atf.Shop

<a id="at-a-glance"></a>

## Pe scurt

Shop furnizează paginile, fluxurile și serviciile suitei magazinului demonstrativ. Ambii furnizori folosesc aceleași cazuri și așteptări.

- **Responsabilitate:** Catalogul, conturile, coșul, finalizarea comenzii și dovezile de serviciu.
- **Graniță:** Modulul aplicației folosește contractele neutre UI și API. Verificările selectează și compun furnizorul.
- **Verificare:** [Verificările native](src/test/Atf.Shop.Checks.csproj) califică componentele și cele șase scenarii opționale de aplicație.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului. `source` indică o referință locală.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../atf-ui/src/main/Atf.UI.csproj) |
| Atf.Api | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../atf-api/src/main/Atf.Api.csproj) |
| Atf.ShopContracts | source | `runtime` — Furnizează contractele de domeniu | [Declarație](../atf-shop-contracts/src/main/Atf.ShopContracts.csproj) |
| Atf.NUnit | source | `verification` — Compune rularea nativă a aplicației | [Declarație](src/test/Atf.Shop.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compune rularea nativă a aplicației | [Declarație](src/test/Atf.Shop.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compune rularea nativă a aplicației | [Declarație](src/test/Atf.Shop.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Rulează verificările native | [Declarație](src/test/Atf.Shop.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările în runnerul nativ | [Declarație](src/test/Atf.Shop.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește rularea și emite rezultate TRX | [Declarație](src/test/Atf.Shop.Checks.csproj) |

</details>

## Flux și responsabilități

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Catalog"] -->|selects| B["Account and cart"] -->|proceeds to| C["Checkout"] -->|reports| D["Order evidence"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Cazul selectat declară punctul de intrare, observațiile și rezultatul așteptat.
- Scenariile de comandă disting observațiile din UI de cele susținute și prin API.
- [Checkout](src/main/Flows/CheckoutStage.cs#L121-L181) păstrează aria pozitivă lângă fiecare mesaj. Fluxul consolidat grupează verificările în același checkpoint.

</details>

<details>
<summary>Referințe</summary>

- [Strategia de testare](../docs/Testing.md)
- [atf-shop-contracts](../atf-shop-contracts/README.md)

</details>

## Responsabilitatea surselor și a testelor

| Zonă | Responsabilitate |
|---|---|
| `src/main/Configuration` | Citește setările Shop și datele contului sintetic |
| `src/main/Pages` | Păstrează locatorii din catalog și pagina de produs |
| `src/main/Flows` | Compune etapele de cont, coș și finalizare a comenzii |
| `src/main/Services` | Pregătește contul de test. [Adaptorul UI](../atf-ui/README.md) selectează schimburile observate |
| `src/main/Validation` | Atașează comparațiile la dovezi. [Contractele Shop](../atf-shop-contracts/README.md) definesc regulile |
| Probe de flux | [Cont](src/test/Flows/AccountStageTests.cs), [checkout](src/test/Flows/CheckoutStageTests.cs) și [lifecycle-ul scenariului](src/test/Flows/ShopJourneyTests.cs) |
| Fixture-uri de test | [Port local de observare](src/test/Fixtures/ShopFlowFixture.cs) și [schimburi HTTP sintetice](src/test/Fixtures/ShopTrafficFixture.cs) |
| `src/test/UI` | Rulează același fixture NUnit cu oricare dintre furnizori |

### Dovezi de componentă pentru cont și checkout

| Caz | Dovadă verificată |
|---|---|
| Cont autentificat și pregătit | Titlul confirmat din citirea stabilizată, corelat cu autentificarea acceptată |
| Autentificare acceptată și cont nepregătit | Eșecul inițial al așteptării UI și schimbul acceptat într-un punct de control separat |
| Autentificare respinsă, HTTP 401 | 200 așteptat, 401 observat și o singură trimitere a datelor de autentificare |
| Comandă respinsă, HTTP 409 | HTTP 2xx așteptat, 409 observat, confirmare lipsă și o singură mutație capturată |

Probele verifică evenimentele de audit tipizate prin portul UI local. Cazurile de eșec păstrează cauza principală și atașează eroarea punctului de control ca diagnostic secundar.

[Testarea](../docs/Testing.md) listează cazurile și datele necesare rulării.
