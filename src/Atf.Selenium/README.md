# Atf.Selenium

Furnizorul deține ChromeDriverService și ChromeDriver. Așteptarea implicită este dezactivată; o singură așteptare explicită limitată observă vizibilitatea sau posibilitatea de click. Localizarea și scala sunt explicite. Ajustarea ferestrei păstrează viewportul interior cerut, fără a-l confunda cu dimensiunea exterioară.

```mermaid
flowchart LR
    Config["Admitted browser / driver"] --> Service["Owned driver service"] --> Wait["Bounded explicit wait"] --> Evidence["Full viewport observation"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Folosește binare compatibile prin configurație; testele aplicației nu importă WebDriver.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Selenium.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Quit închide și eliberează WebDriver conform [contractului Selenium](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebDriver.html). Adaptorul nu repetă Dispose pe driver; eliberarea serviciului este încercată separat chiar când Quit eșuează.
