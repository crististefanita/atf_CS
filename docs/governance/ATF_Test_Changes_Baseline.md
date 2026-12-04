# Registrul local al modificărilor testelor

## Pe scurt

Registrul identifică verificările deținute de proiect. [Registrul bibliotecilor comune](https://github.com/crististefanita/atf_j0/blob/main_RO/docs/governance/ATF_Test_Changes_Baseline.md) stabilește controalele la producător.

## Controale locale

- [Guvernanța proiectului C# și a documentației](../../atf-governance/src/test/ProjectGovernanceTests.cs). Păstrați regulile NUnit, inventarele proiectelor .NET și admiterea dovezilor la responsabilii C#. Puntea Java păstrează contractul publicat.
- [Contractul documentelor](../../atf-governance/src/test/DocumentationLayoutTests.cs). Controlul păstrează probele de respingere și de remediere.

## Dovada unei modificări

1. Identificați calea exactă, responsabilul și baza Git revizuită.
2. Înregistrați selecția nativă, oracolul și un caz de respingere relevant.
3. Păstrați dovada execuției în TMP și legați rezultatul validat de diff-ul verificat.

[Feedback activ](../feedback/README.md) · [Guvernanța bibliotecilor](https://github.com/crististefanita/atf_j0/blob/main_RO/docs/governance/ATF_Governance_Library.md).
