# Catalogul rapoartelor

Fiecare furnizor real publică index.html Extent Java original după închiderea și
inspecția raportului. Exporturile curente selectate sunt fișiere generate ignorate,
nu documente sursă.

| Selecție | Responsabilul dovezii | Acceptanță necesară |
|---|---|---|
| current/playwright | Același scenariu de catalog prin Playwright .NET | PASS nativ și patru comparații raportate |
| current/selenium | Același scenariu de catalog prin Selenium .NET | PASS nativ și patru comparații raportate |

Confirmarea de execuție alăturată identifică revizia sursei, motorul, hash-ul
publicației fizice și raportul original. [Testarea](../../docs/Testing.md) explică
selecția rulării; [raportarea](../../docs/Reporting.md) explică dovezile de business.

## Capturi versionate în Git

[Playwright](accepted/playwright/index.html) și [Selenium](accepted/selenium/index.html) sunt HTML-uri complete generate de JAR-ul original. [Manifestul](accepted/manifest.json) fixează revizia testată și hash-urile HTML, TRX și confirmării de randare. Aceste capturi sunt păstrate identic în ambele ediții; ele nu pretind că reprezintă automat orice modificare ulterioară a codului. Se actualizează doar după calificare.
