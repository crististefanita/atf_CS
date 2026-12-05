# Catalogul rapoartelor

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
