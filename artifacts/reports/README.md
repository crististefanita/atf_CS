# Catalogul rapoartelor

<a id="pe-scurt"></a>
<a id="read-shop-report"></a>

## Pe scurt

### Cum citești un raport Shop

Descarcă raportul Extent din [rezultatele Shop](#shop-pliers-flow-parity) și deschide-l în browser. Caută scenariul după titlu.

- **Acțiuni.** Urmărește pașii din browser, de la pregătire la corpul testului. Un clic consemnează o acțiune.
- **Validări.** Compară valoarea așteptată cu cea observată la fiecare aserțiune. Fluxul exclusiv UI grupează comparațiile într-o singură validare.
- **Dovadă API.** În scenariile cu verificări API, găsești cererea din browser, răspunsul și comparațiile făcute pe baza lor.
- **Verdict.** Regăsește scenariul în rezultatul NUnit TRX. Audit JSON păstrează pașii și comparațiile în ordine, pentru o verificare independentă.

<a id="shop-configured-product"></a>

## Shop cu produs configurabil

Cele șase scenarii au trecut pe fiecare motor. Cumpărările au folosit două bucăți Hammer din stoc. Fiecare motor a folosit un cont sintetic proaspăt și a trecut verificarea sursei.

[Manifestul rulărilor](shop-configured-product/manifest.json)

| Motor | Raport | Rezultat nativ | Audit și timpi |
| --- | --- | --- | --- |
| Playwright · 6/6 | [Extent](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/extent-report.html) | [NUnit TRX](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/Shop.trx) | [Audit JSON](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/audit.json) · [Lifecycle](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/lifecycle.json) |
| Selenium · 6/6 | [Extent](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/extent-report.html) | [NUnit TRX](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/Shop.trx) | [Audit JSON](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/audit.json) · [Lifecycle](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/lifecycle.json) |

<a id="shop-pliers-flow-parity"></a>

## Calificarea fluxului Shop

Cele șase scenarii au trecut pe fiecare motor. Cumpărările au folosit două bucăți Pliers din stoc, iar scenariile de cont au folosit conturi sintetice proaspete. Sursa fiecărei rulări a fost verificată.

[Manifestul rulărilor](shop-pliers-flow-parity/manifest.json)

| Motor | Extent | Rezultat nativ | Audit și timpi |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/extent-report.html) | [NUnit TRX](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/Shop.trx) | [Audit JSON](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/audit.json) · [Timpi](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/lifecycle.json) |
| Selenium | [Extent](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/extent-report.html) | [NUnit TRX](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/Shop.trx) | [Audit JSON](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/audit.json) · [Timpi](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/lifecycle.json) |

<a id="shop-pliers-verified-source"></a>

## Shop pe sursa verificată

Selecția Shop folosește Pliers din stoc și un cont proaspăt pentru fiecare motor. Recipisa identifică sursa care a produs rularea și leagă rezultatul nativ de Extent.

[Manifestul rulărilor](shop-pliers-verified-source/manifest.json)

| Motor | Extent | Rezultat nativ | Audit și timpi |
| --- | --- | --- | --- |
| Playwright · 6/6 | [Extent](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/extent-report.html) | [Rezultat nativ](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/Shop.trx) | [Audit JSON](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/audit.json) · [Timpi](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/lifecycle.json) |
| Selenium · 6/6 | [Extent](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/extent-report.html) | [Rezultat nativ](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/Shop.trx) | [Audit JSON](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/audit.json) · [Timpi](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/lifecycle.json) |

<a id="selenium-stalled-page"></a>

## Probă de componentă Selenium cu o pagină blocată

O pagină locală acceptă conexiunea și nu trimite niciun răspuns. Proba de componentă confirmă că, la expirarea celor 15 secunde pentru încărcarea paginii, ChromeDriver transmite către Selenium eroarea nativă de navigare.

[Testul de componentă](../../atf-selenium/src/test/BrowserComponentTests.cs) · [TRX NUnit pentru main](selenium-stalled-page/main.trx) · [TRX NUnit pentru main_RO](selenium-stalled-page/main-ro.trx) · [Manifestul rulărilor](selenium-stalled-page/manifest.json)

<a id="shop-pliers-native-evidence"></a>

## Dovezile Shop pe motoare

Toate cele șase scenarii au trecut pe fiecare motor, cu Pliers din stoc și un cont sintetic nou pentru fiecare rulare.

Fiecare selecție Shop păstrează un singur raport Extent, fișierul TRX original din NUnit și măsurătorile de execuție.

Verificarea sursei a confirmat că rezultatul provine din codul și mediul de execuție consemnate. [Manifestul rulărilor](shop-pliers-native-evidence/manifest.json)

| Motor | Extent | Rezultat NUnit | Timpi și sursă |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/extent-report.html) | [TRX](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/Shop.trx) | [Timpi](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/lifecycle.json) · [Sursă](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/source-receipt.json) |
| Selenium | [Extent](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/extent-report.html) | [TRX](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/Shop.trx) | [Timpi](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/lifecycle.json) · [Sursă](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/source-receipt.json) |

<a id="shop-pliers-current-source-20261209"></a>

## Pliers cu dovada sursei de execuție

Cele șase scenarii Shop existente au trecut pe fiecare motor pentru revizia `733c343`. Calificarea a folosit două produse Pliers din stoc și un cont sintetic nou per rulare.

Verificarea `--current-source` a confirmat sursa și artefactele de execuție. [Manifestul și amprentele fișierelor](shop-pliers-current-source-20261209/manifest.json)

| Motor | Extent | Rezultat nativ și dovada sursei |
|---|---|---|
| Playwright | [Extent](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/extent-report.html) | [TRX](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/Shop.trx) · [SHA-256](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/source-receipt.json) |
| Selenium | [Extent](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/extent-report.html) | [TRX](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/Shop.trx) · [SHA-256](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/source-receipt.json) |

<a id="shop-pliers-20261209"></a>

## Șase scenarii Shop pe Playwright și Selenium

Calificarea Pliers arhivată a trecut 6/6 pe fiecare motor la revizia `c934bb4`. Fiecare rulare a folosit două produse Pliers din stoc și un cont sintetic nou în instanța izolată Toolshop.

[Manifestul](shop-pliers-20261209/manifest.json) leagă fișierele originale, revizia și datele de intrare.

| Motor | Raport Extent | Comparații | Rezultat nativ |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-20261209/playwright/extent-report.html) | [Audit](shop-pliers-20261209/playwright/audit.json) | [6/6](shop-pliers-20261209/playwright/Shop.trx) |
| Selenium | [Extent](shop-pliers-20261209/selenium/extent-report.html) | [Audit](shop-pliers-20261209/selenium/audit.json) | [6/6](shop-pliers-20261209/selenium/Shop.trx) |

## Verificarea istorică a identității din catalog

Aceste rapoarte păstrează verificarea identității produsului din catalog, pe revizia `2c17624`, pentru fiecare motor. [Strategia de testare](../../docs/Testing.md) descrie și selecția completă a aplicației.

| Motor | HTML versionat | Dovezi alăturate |
|---|---|---|
| Playwright | [Raport Extent](accepted/playwright/extent-report.html) | TRX nativ și confirmarea randării |
| Selenium | [Raport Extent](accepted/selenium/extent-report.html) | TRX nativ și confirmarea randării |

[Manifestul](accepted/manifest.json) leagă revizia testată, publicația originală, profilul de prezentare și hash-urile exacte HTML/nativ/randare.

Edițiile păstrează snapshot-uri identice; schimbarea ulterioară a sursei nu este acoperită automat de confirmarea veche.

## Califică o selecție curentă

1. Păstrează rezultatul nativ al fiecărei metode Shop selectate.
2. Verifică HTML-ul Extent față de dovezile cazului și hash-ul publicației.
3. Inspectează raportul salvat și leagă confirmarea randării de HTML-ul exact.
4. Publică dovezile cu revizia, furnizorul și domeniul efectiv selectate.

Fișierele execuției curente ajung în `artifacts/runs`; modulele scriu TRX în `artifacts/test-results`.
[Testarea](../../docs/Testing.md) și [raportarea](../../docs/Reporting.md) stabilesc
dovezile necesare înaintea acceptării unei versiuni noi.

<a id="shop-shared-pliers"></a>

## Pliers pe ambele motoare

Aceeași instanță ToolShop, același produs și câte un cont proaspăt pe motor. Manifestul leagă cele 12 verdicte de fișierele originale și de sursa rulării. [Manifestul rulărilor](shop-shared-pliers/manifest.json)

<a id="shop-pliers-driver-trace"></a>

## Pliers și închiderea browserului

[Manifestul rulărilor](shop-pliers-driver-trace/manifest.json)

<a id="shop-checkpoint-parity"></a>

## Paritatea checkpointurilor Shop

Ambele motoare trec cele șase cazuri Shop cu același contract pentru checkpointuri și API. [Recipise native](shop-checkpoint-parity/manifest.json)
