# Atf.UI

Paginile apelează contractul neutru asincron. Fiecare așteptare observă starea o singură dată, calculează verdictul propriu și capturează contextul. Mecanica finalizată emite ACTION și nu creează aserțiuni business. Erorile capturii și publicării nu înlocuiesc respingerea existentă.

```mermaid
flowchart LR
    Operation["Neutral operation"] --> Observe["One observed value"] --> Compare["Independent verdict"] --> Sink["Owned evidence sink"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Exact un furnizor trebuie să corespundă motorului cerut înainte de deschiderea browserului.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.UI.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Observațiile URL eșuate sunt publicate o singură dată prin aceeași graniță de eroare ca observațiile text. Cauzele originale supraviețuiesc problemelor de captură și publicare.
