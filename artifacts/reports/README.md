# Catalogul rapoartelor

<a id="shop-pliers-20261209"></a>

## Șase scenarii Shop pe Playwright și Selenium

Rularea din 9 decembrie 2026 a trecut 6/6 pe fiecare motor pe revizia `c934bb4`. Instanța izolată Toolshop Sprint 5 a folosit Pliers din stoc, cantitatea 2 și câte un cont sintetic proaspăt. [Manifestul](shop-pliers-20261209/manifest.json) leagă fișierele originale, revizia și intrările rulării.

| Motor | Raport Extent | Comparații | Rezultat nativ |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-20261209/playwright/extent-report.html) | [Audit](shop-pliers-20261209/playwright/audit.json) | [6/6](shop-pliers-20261209/playwright/Shop.trx) |
| Selenium | [Extent](shop-pliers-20261209/selenium/extent-report.html) | [Audit](shop-pliers-20261209/selenium/audit.json) | [6/6](shop-pliers-20261209/selenium/Shop.trx) |

## Pe scurt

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
