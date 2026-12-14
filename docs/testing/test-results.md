# Výsledky testování – Game of Tag

## TR-001 – Výchozí testování backendu

- Datum: 14. 12. 2026
- Repozitář: be
- Větev: feat/testing-ci
- Framework: xUnit
- Code coverage: Coverlet
- Reporting: ReportGenerator
- CI: GitHub Actions

### Výsledky automatických testů

| Metrika             | Výsledek |
| ------------------- | -------: |
| Celkový počet testů |       33 |
| Úspěšné testy       |       33 |
| Neúspěšné testy     |        0 |
| Přeskočené testy    |        0 |

### Code coverage

| Metrika         | Lokální měření | GitHub Actions |
| --------------- | -------------: | -------------: |
| Line coverage   |         77,4 % |         77,4 % |
| Branch coverage |         46,6 % |         46,4 % |
| Method coverage |         88,2 % |            N/A |
| Pokryté řádky   |           2010 |           2010 |
| Nepokryté řádky |            586 |            586 |

### Security scan

- Počet unikátních nálezů: 1
- High: 1
- Evidovaný nález: SEC-001

### Závěr

Všechny existující automatické testy úspěšně prošly.
Automatizované testování, měření pokrytí a kontrola
závislostí byly zprovozněny.

Cílového pokrytí 80 % zatím nebylo dosaženo.

## Historie testování

| ID     | Datum        | Testy | Line coverage | Branch coverage |
| ------ | ------------ | ----- | ------------- | --------------- |
| TR-001 | 14. 12. 2026 | 33/33 | 77,4 %        | 46,4 %          |

## TR-002 – Rozšíření integračních testů

- Datum: 14. 12. 2026
- Větev: feat/testing-ci
- Nový soubor: Be.Tests/LobbyTests.cs
- Nové testovací případy: 17

### Výsledky testování

| Metrika        | Hodnota |
| -------------- | ------: |
| Celkem testů   |      50 |
| Úspěšné        |      50 |
| Neúspěšné      |       0 |
| Přeskočené     |       0 |
| Doba testování |  27,3 s |

### Code coverage

| Metrika         | Kompletní | Filtrovaná |
| --------------- | --------: | ---------: |
| Line coverage   |    77,6 % |     94,4 % |
| Branch coverage |    48,9 % |     75,0 % |
| Method coverage |    88,2 % |     95,2 % |

### Metodika filtrovaného měření

Z filtrovaného reportu je vyřazena třída
Microsoft.AspNetCore.OpenApi.Generated,
která obsahuje automaticky generovaný kód frameworku.

Vyřazeno bylo 465 měřitelných řádků,
z nichž 461 nebylo pokryto testy.

Kompletní report je nadále zachován.
Oba reporty vycházejí ze stejného běhu testů.

### Závěr

Všech 50 testovacích případů prošlo úspěšně.
Filtrovaná line coverage překračuje cílových 80 %.

Bezpečnostní nález SEC-001 zůstává otevřený.

## TR-003 – Finální lokální testování backendu

- Datum: 14. 12. 2026
- Repozitář: be
- Větev: feat/testing-ci
- Testovací framework: xUnit
- Coverage: Coverlet, ReportGenerator

### Výsledky testování

| Metrika                | Hodnota |
| ---------------------- | ------: |
| Celkem testů           |      62 |
| Úspěšné                |      62 |
| Neúspěšné              |       0 |
| Přeskočené             |       0 |
| Doba testování         |  34,8 s |
| Původní testy          |      33 |
| Nové testovací případy |      29 |

### Code coverage

| Metrika              | Kompletní | Filtrovaná |
| -------------------- | --------: | ---------: |
| Line coverage        |    79,2 % |     96,3 % |
| Branch coverage      |    51,1 % |     78,3 % |
| Method coverage      |    89,5 % |     96,5 % |
| Full method coverage |    83,2 % |       90 % |
| Pokryté řádky        |      2057 |       2053 |
| Nepokryté řádky      |       539 |         78 |
| Měřitelné řádky      |      2596 |       2131 |

### Vývoj pokrytí

| Měření | Testy | Line coverage | Branch coverage |
| ------ | ----: | ------------: | --------------: |
| TR-001 |    33 |        77,4 % |          46,6 % |
| TR-002 |    50 |        77,6 % |          48,9 % |
| TR-003 |    62 |        79,2 % |          51,1 % |

Tabulka vývoje používá kompletní lokální měření.

### Metodika

Filtrovaný report nezahrnuje automaticky
generovaný kód Microsoft.AspNetCore.OpenApi.Generated.

Kompletní report zůstává zachován.
Oba reporty vycházejí ze stejného běhu testů.

### Bezpečnost

SEC-001 zůstává otevřený.
Microsoft.Bcl.Cryptography 10.0.2 – High.

### Závěr

Všech 62 testovacích případů prošlo úspěšně.
Filtrovaná line coverage dosahuje 96,3 %
a překračuje cílovou hodnotu 80 %.

Pokrytí LobbyService bylo zvýšeno ze 71,2 % na 95 %.

Zbývá ověřit přesné hranice časové tolerance,
vyřešit bezpečnostní nález SEC-001 a ověřit
finální výsledky v GitHub Actions.
