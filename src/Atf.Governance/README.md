# Atf.Governance

Roslyn inspectează namespace-uri, zone de cod și referințe reale către SDK fără a trata datele text ca importuri. Declarațiile proiectelor, octeții publicației, tehnologiile și documentele au reguli proprii. Respingerile includ recomandări, controale negative și exemple reparate. CLI-ul edițiilor auditează ambii arbori reali.

```mermaid
flowchart LR
    Source["Live source + documents"] --> Rules["Owned governance rules"] --> Findings["Actionable repair hints"] --> Repair["Rejected and repaired controls"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Aceste verificări limitate completează revizia semantică și vizuală; nu demonstrează complet limba sau sensul diagramelor.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Governance.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Inventarul testelor vizibil în documentație este verificat față de sursă și script. Calificarea globală a numelor și numele identice de proiecte externe nu trebuie să poată ocoli responsabilitățile. Fiecare refuz include o direcție de remediere.
