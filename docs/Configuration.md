# Configurația ca un contract capturat

Fixează proprietățile frameworkului înaintea alocării browserului sau raportului.
Încărcarea fișierului și construcția directă folosesc aceeași validare în [RunConfiguration](../atf-core/src/main/RunConfiguration.cs).

## Configurația compilării .NET

Fiecare proiect .NET încarcă setările comune de compilare printr-un import cu o cale relativă la proiect.

| Fișier | Responsabilitate |
|---|---|
| [Build.props](../config/dotnet/Build.props) | Platforma țintă, compilarea, restaurarea și sursa pachetelor |
| [Packages.props](../config/dotnet/Packages.props) | Versiunile centralizate ale pachetelor, importate de configurația comună de compilare |
| [Atf.slnx](../Atf.slnx) | Punctul de intrare al soluției pentru CLI și IDE |
| [global.json](../global.json) | Selectarea SDK-ului pentru comenzile lansate în copia locală |

Restaurarea proiectelor folosește sursa publică `nuget.org` declarată în `Build.props`.
Administrarea surselor NuGet urmează configurația locală NuGet.

## Cum devin setările o invocare?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Input["File + overrides"] -->|validates| Admission["Admission"] -->|captures| Snapshot["Root + settings"] -->|configures| Resources["Resource setup"]
```

<details>
<summary><strong>Legendă — validare înaintea alocării</strong></summary>

- Fișierul și suprascrierile de mediu formează o singură intrare.
- Validarea confirmă valorile și căile și fixează rădăcina. Schimbarea directorului curent păstrează resursele la acea rădăcină.

</details>

<details>
<summary>Referințe</summary>

- [atf-core](../atf-core/README.md)
- [Arhitectură](Architecture.md)

</details>

- Cheile necunoscute, duplicatele și valorile incorecte sunt respinse la admitere.
- Binarele și ieșirile relative se rezolvă față de rădăcina capturată a proiectului.
- Binarele opționale trebuie să existe; ieșirea poate fi și un director absolut explicit.

<details>
<summary><strong>Cheile exacte, valorile implicite și validarea</strong></summary>

Valorile implicite sunt în [atf.properties](../config/atf.properties). Fișierul folosește
sintaxa UTF-8 key=value, fără procesarea secvențelor de escape Java.

| Cheie | Valoare implicită | Validare |
|---|---|---|
| ui.engine | playwright | playwright sau selenium |
| ui.headless | true | Boolean |
| ui.timeout.seconds | 20 | Întreg 1..300 în fișierul de proprietăți |
| ui.viewport.width | 1440 | Întreg 320..3840 |
| ui.viewport.height | 900 | Întreg 200..2160 |
| ui.browser.binary | gol | Fișier existent opțional |
| ui.driver.binary | gol | Fișier existent opțional |
| app.base.url | https://practicesoftwaretesting.com | Gazdă HTTP(S), fără acreditări în URL |
| reports.directory | artifacts/runs | Relativ la rădăcina capturată; fără ieșire relativă |

Construcția directă acceptă o durată pozitivă până la 300 de secunde; parserul fișierului
cere secunde întregi. [Verificările Core](../atf-core/src/test/Atf.Core.Checks.csproj)
protejează ambele căi de validare.

</details>

## Responsabilitatea rădăcinii și mediului

| Intrare | Semnificație | Granița eșecului |
|---|---|---|
| ATF_PROJECT_ROOT | Rădăcină explicită, cu descoperire când lipsește | Rădăcina necesită Atf.slnx și config/atf.properties |
| ATF_UI_* | Cheia cu majuscule și punctele înlocuite prin underscore | Suprascrierile UI necunoscute sunt respinse |
| ATF_APP_BASE_URL / ATF_REPORTS_DIRECTORY | Suprascrieri pentru URL și ieșire | Aceeași validare ca pentru fișier |
| JAVA_HOME | Instalarea Java; gol selectează java din PATH | Puntea trebuie deja compilată |

- Păstrează căile stației în afara fișierelor versionate.
- Folosește suprascrierile opționale pentru a selecta explicit un browser sau un driver.
- Playwright folosește Chromium pregătit sau un executabil selectat. Selenium cere un driver compatibil.
- Pentru dovezi HTTP păstrate între navigări, folosește Chromium-ul aferent versiunii Playwright.
- Timpul configurat limitează pornirea driverului Selenium și operațiile în browser.

<details>
<summary><strong>Folosește binarele browser și driver instalate local</strong></summary>

```powershell
$env:ATF_UI_ENGINE='selenium'
$env:ATF_UI_BROWSER_BINARY='<installed-browser-path>'
$env:ATF_UI_DRIVER_BINARY='<matching-driver-path>'
./test.ps1 -Engine selenium -IncludeUi
```

</details>

## Setările raportării au alt responsabil

[atf.yaml](../config/atf.yaml) configurează publicația Java, inclusiv extent-report.html și previzualizarea de 240 de caractere pentru comparații. Este separat de cele nouă proprietăți C#.

Inspecția candidaților folosește rădăcina capturată; vezi [raportarea](Reporting.md) și granițele calificate în [testare](Testing.md).

## Setările Shop și responsabilitatea contului

| Intrare | Domeniu |
|---|---|
| [Proprietăți Shop](../config/practice-shop.properties) | Gazdă API, produs, cantitate, facturare și plată |
| `shop.account.file` | Proprietățile contului privat de test, relative la rădăcină |
| Configurația demonstrației publice | Un produs, o adresă de livrare și plată ramburs |

Păstrează fișierul contului în `config/`, cu sufixul `.local.properties`. Mediul de test furnizează valorile.
