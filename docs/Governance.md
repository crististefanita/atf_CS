# Guvernanță constructivă

Fiecare constatare indică responsabilul și o recomandare de remediere. Controalele
negative trebuie să eșueze pentru defectul urmărit, iar exemplul reparat să treacă.
Verificările folosesc sintaxa Roslyn; numele SDK din date localizate nu devin importuri.

| Regulă | Situație respinsă | Direcție de remediere |
|---|---|---|
| SDK-OWNER / PROJECT-EDGE | SDK sau dependență în modulul greșit | Folosește contractul UI neutru |
| NAMESPACE-PATH / TEST-SCOPE | Namespace divergent sau teste executabile în producție | Restabilește responsabilitatea modulului și sursei |
| CODE-ENGLISH | Identificatori sau comentarii localizate | Cod în engleză; literalele localizate rămân date |
| LIBRARY-ORIGIN | Publicația fizică sau încărcată diferă | Restaurează perechea publicată originală |
| DOC-README-ORIENTATION / FACTS | Orientare lipsă, ascunsă, duplicată sau întârziată | Pe scurt vizibil prima; responsabilitate, graniță și verificare concise |
| DOC-README-STACK / ANCHOR / TABLE | Inventar deschis, deplasat sau incorect | O secțiune numită închisă, ancore stabile și tabel compact cu patru coloane |
| DOC-TECHNOLOGY | Versiune absentă/veche sau responsabil greșit | Urmează SDK-ul, versiunile centrale și POM-ul real |
| DOC-DIRECTION / DOC-LEGEND | Flux vertical sau legendă împrumutată | Flux orizontal util și legendă proprie |
| DOC-DIAGRAM-SIZE | Diagramă de înțelegere cu unul/două noduri | Trei noduri utile sau explicație/tabel concis |
| DOC-COMMAND / DOC-FENCE | Comenzi vizibile sau bloc neînchis | Secțiune operațională colapsată și delimitatori corecți |
| DOC-LINK / DOC-PROSE | Legătură absentă/absolută sau text dens | Legături relative și structură lizibilă |
| EDITION-LANGUAGE / EDITION-CODE | Text netradus sau diferențe executabile | Tradu Markdown, păstrează octeții comuni |

Aceste controale inspectează un domeniu limitat; nu demonstrează complet limba,
sensul Mermaid sau toate evaluările MSBuild. Inspecția vizuală a raportului și
revizia semantică rămân pași de acceptanță separați.

[Standardul documentației](Documentation.md) deține structura primului ecran pentru
README-ul principal și cele opt module de producție. Proiectele fizice de producție
și verificări determină tehnologiile și domeniile fiecărui modul. Atât guvernanța nativă,
cât și CLI-ul edițiilor inspectează aceste documente; etichetele în română nu pot fi
înlocuite de o secțiune tehnologică în engleză în ediția română.

<details>
<summary>Auditează edițiile reale pereche</summary>

```powershell
dotnet run --project src/Atf.Governance -c Release --no-build -- --audit-editions <english-root> <romanian-root>
```

</details>

## Inventar și responsabilități verificabile

TEST-INVENTORY corelează tabelul vizibil din Testing.md, adnotările testelor și selecția explicită din test.ps1. Sursele dinamice TestCaseSource necesită un inventar nativ explicit și nu primesc un număr dedus. Calificatorii global:: nu ocolesc responsabilitatea SDK sau zona de test; ProjectReference folosește calea canonică către modul, nu doar un nume de fișier identic.

ARTIFACT-SNAPSHOT verifică cele două HTML-uri versionate, coordonata și hash-ul publicației, reviziile testate, rezultatul nativ al metodei existente și confirmările de randare. Modificarea unui HTML fără o nouă calificare este respinsă prin hash. DOC-LINK respinge ieșirea din proiect, iar TEST-INVENTORY refuză duplicatele prin recomandări de remediere.

## Contractele randării și publicării

ARTIFACT-SNAPSHOT leagă publicația originală, numele explicit, verdictul nativ, HTML-ul exact și profilul geometric. RENDER-READABILITY cere confirmări distincte la 1440/1100 px, navigator vizibil, patru comparații, extinderi funcționale și zero depășiri sau celule tăiate. Controalele negative corup separat fiecare dimensiune și cer recomandări constructive.

REPORT-EVIDENCE inspectează independent sensul comparațiilor și celulele ordonate ale acțiunilor. Controalele negative păstrează insignele reușite, dar corup așteptarea, ruta, identitatea, finalizarea, secvența, ținta sau durata. Fiecare contradicție produce o recomandare proprie. Auditorul browserului și admiterea instantaneelor folosesc aceleași reguli semantice pure.
