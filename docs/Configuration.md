# Configurația ca un contract capturat

Fișierul simplu UTF-8 [atf.properties](../config/atf.properties) păstrează cele nouă
chei din sursă. Construcția directă și încărcarea fișierului folosesc aceeași validare.
Cheile necunoscute, intrările duplicate și valorile incorecte sunt respinse înaintea alocării.

| Cheie | Implicit | Validare |
|---|---|---|
| ui.engine | playwright | playwright sau selenium |
| ui.headless | true | Valoare booleană |
| ui.timeout.seconds | 20 | Întreg 1..300 |
| ui.viewport.width | 1440 | Întreg 320..3840 |
| ui.viewport.height | 900 | Întreg 200..2160 |
| ui.browser.binary | gol | Fișier existent opțional |
| ui.driver.binary | gol | Fișier existent opțional |
| app.base.url | https://practicesoftwaretesting.com | HTTP(S), gazdă, fără acreditări în URL |
| reports.directory | artifacts/runs | Relativ la rădăcina capturată; fără ieșire relativă |

## Căi portabile și suprascrieri

Descoperirea rădăcinii urcă din directorul curent până la global.json și fișierul
de configurare. ATF_PROJECT_ROOT fixează explicit rădăcina pentru rulări din afară.
Binarele și rezultatele relative se rezolvă față de această rădăcină, nu față de un
CWD ulterior. Un director de rezultate explicit absolut rămâne acceptat.

Suprascrierile din mediu folosesc ATF_ și cheia cu majuscule, cu punctele înlocuite
prin underscore. De exemplu, ui.browser.binary devine ATF_UI_BROWSER_BINARY. Cheile
ATF_UI_ necunoscute sunt respinse. Parserul acceptă formatul declarat key=value, nu escape-uri Java.

<details>
<summary>Folosește browsere instalate fără configurație locală în cod</summary>

```powershell
$env:ATF_UI_ENGINE='selenium'
$env:ATF_UI_BROWSER_BINARY='<installed-browser-path>'
$env:ATF_UI_DRIVER_BINARY='<matching-driver-path>'
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Lasă binarele goale pentru descoperirea furnizorului. Playwright necesită Chromium
instalat corespunzător sau un executabil desktop selectat explicit. Selenium necesită
un browser și driver compatibile. [Testarea](Testing.md) precizează matricea calificată.

Suprascrierea ATF_PROJECT_ROOT este curățată de spații; o valoare goală activează descoperirea din directorul de pornire. JAVA_HOME gol sau format doar din spații selectează java din PATH. Rădăcina transportului este capturată ca o cale absolută înaintea pornirii, iar argumentele classpath rămân relative.

Numele raportului este extent-report.html, aliniat în puntea Java, atf.yaml și guvernanța artefactelor. Inspecția rezolvă căile relative față de rădăcina proiectului capturată, independent de schimbarea ulterioară a directorului curent.
