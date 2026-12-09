# Catalogul rapoartelor

## Pe scurt

Deschide rapoartele originale pentru cele șase scenarii Shop calificate sau pentru verificarea istorică a identității produsului din catalog.

<a id="shop-pliers-20261209"></a>

## Șase scenarii Shop pe Playwright și Selenium

Rularea din 9 decembrie 2026 a trecut 6/6 pe fiecare motor pe revizia `c934bb4`. Fiecare rulare a folosit două produse Pliers din stoc și un cont sintetic proaspăt în instanța izolată Toolshop Sprint 5.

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
