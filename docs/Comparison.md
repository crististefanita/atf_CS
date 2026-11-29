# Java și .NET: comportament păstrat, limite explicite

Revizia și fișierele originale sunt păstrate în [proveniența conversiei](../conversion-provenance.json).
Aplicația păstrează un singur scenariu neutru de catalog cu patru comparații business.
Verificările suplimentare protejează componentele și nu extind fluxurile aplicației.

```mermaid
flowchart LR
    Contract["One neutral business flow"] --> Java["Java / TestNG"]
    Contract --> DotNet["C# / NUnit"]
    Java --> Jar["Original Reporting publication"]
    DotNet --> Pipe["Versioned local process boundary"]
    Pipe --> Jar
    Jar --> Evidence["Extent + independently checked outcomes"]
```

<details>
<summary>Legendă — implementare și dovadă</summary>

Săgețile arată granițele implementării și publicării. Ambele versiuni folosesc
același API Reporting original; runnerele native păstrează autoritate independentă.
Un renderer neschimbat nu demonstrează singur succesul browserului sau ciclului de viață.

</details>

| Graniță | Implementare Java | Implementare .NET |
|---|---|---|
| Pagini business | Contract UI neutru | Aceiași selectori și așteptări prin UI asincron |
| Selecție | Configurație înaintea alocării | Aceleași identități și validări ale furnizorilor |
| Rezultat nativ | TestNG | Rezultate NUnit pentru corp și teardown |
| Domeniul raportului | Sesiune per suită | Sesiune per fixture și cazuri per invocare |
| Renderer | JAR publicat în același proces | Același JAR fizic într-un proces Java propriu |
| Eroare la eliberare | Prima cauză și excepții suprimate | Aceeași ordine prin Core și Atf.Suppressed |
| Descoperirea rădăcinii | Suprascrierea JVM goală activează descoperirea | Suprascrierea goală din mediu urmează aceeași regulă |
| Dovada portabilității | Calificarea Java păstrată | Build .NET curat, căi Unicode și JAR relocat |

## Ce verifică revizia curentă

Publicarea diagnosticului sau fazei nu condiționează eliberarea browserului.
Cleanup-ul furnizorilor încearcă fiecare responsabil și păstrează prima cauză.
Controalele resping defectele originale și verifică remedierea; probele NUnit
native folosesc în continuare publicația Java originală de raportare.

[Strategia vizibilă](Testing.md) este corelată cu adnotările sursei și selecția
runnerului. Calificatorii SDK și numele proiectelor nu ocolesc responsabilitățile.
[Registrul de feedback](feedback/README.md) înregistrează acceptanța remedierilor.

## Limitele interpretării

Echivalența funcțională nu presupune timpi sau XML nativ identice. Granița .NET
adaugă pornirea JVM-ului și costul publicării între procese. Calificarea curentă
acoperă Windows, .NET 10, Java 21 și browserul desktop selectat; alte sisteme și
stabilitatea temporală de lungă durată nu sunt demonstrate.

Comparația sursei Java și dovezile Java păstrate sunt identificate separat de
execuția .NET nouă. Numerele istorice ale producătorului nu reprezintă o rulare nouă.

Profilul compact al consumatorului este o diferență explicită a livrării .NET: blocurile originale de stil Java rămân identice, cu un profil geometric suplimentar. Un raport E2E al aplicației din referința Java calibrează ierarhia fazelor și responsabilitatea dovezilor; este dovadă istorică, nu o rulare Java nouă.

Comparația separă arhitectura reutilizabilă, sensul dovezilor, lizibilitatea raportului și amploarea exemplelor păstrate. Exemplul unic de catalog nu implică o suită mai mare. Acceptanța .NET nouă, nativă și vizuală, este separată de revizia Java fără modificări și de rapoartele istorice. Identitățile referințelor, hash-urile fișierelor și limitele evaluării aparțin dosarului datat.
