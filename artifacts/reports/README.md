# Catalogul rapoartelor

## Pe scurt

Metoda de catalog păstrată are un snapshot HTML calificat per motor. Fiecare selecție
păstrează împreună rezultatul nativ, dovezile randate și revizia testată.

| Motor | HTML versionat | Dovezi alăturate |
|---|---|---|
| Playwright | [Raport Extent](accepted/playwright/extent-report.html) | TRX nativ și confirmarea randării |
| Selenium | [Raport Extent](accepted/selenium/extent-report.html) | TRX nativ și confirmarea randării |

[Manifestul](accepted/manifest.json) leagă revizia testată, publicația originală, profilul
de prezentare și hash-urile exacte HTML/nativ/randare. Edițiile păstrează snapshot-uri
identice; schimbarea ulterioară a sursei nu este acoperită automat de confirmarea veche.

## Actualizează o selecție

1. Califică rezultatul nativ și cele patru comparații observate ale metodei păstrate.
2. Închide și inspectează dovezile Extent originale, apoi verifică interacțiunea/geometria offline.
3. Păstrează octeții originali și hash-ul recuperării profilului lângă confirmările noi.
4. Actualizează manifestul doar pentru domeniul selectat trecut; păstrează selecția anterioară.

Exporturile curente generate rămân în current/playwright sau current/selenium, ignorate.
Devin dovezi versionate doar prin calificare. [Testarea](../../docs/Testing.md) și
[raportarea](../../docs/Reporting.md) explică nivelurile independente ale acceptanței.
