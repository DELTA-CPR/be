# Testovací scénáře – Game of Tag

## Metodika

Každý testovací scénář obsahuje:

- ID scénáře
- Vazbu na edge case
- Prioritu
- Vstupní podmínky
- Postup testování
- Očekávaný výsledek
- Typ testu
- Stav automatizace

## Přehled scénářů

| ID        | Název                       | Edge case | Priorita |
| --------- | --------------------------- | --------- | -------- |
| TC-BE-001 | Připojení neplatným kódem   | EC-BE-001 | High     |
| TC-BE-002 | Spuštění hry s jedním týmem | EC-BE-004 | High     |
| TC-BE-003 | Změna konfigurace během hry | EC-BE-006 | Medium   |
| TC-BE-004 | Zásah dvou nepřátel         | EC-BE-010 | High     |
| TC-BE-005 | Duplicitní výstřel          | EC-BE-011 | High     |
| TC-BE-006 | Současný zásah jednoho cíle | EC-BE-012 | High     |

## TC-BE-001 – Připojení neplatným kódem

- Edge case: EC-BE-001
- Priorita: High
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Backend je dostupný.

### Postup

1. Připravit neexistující kód hry.
2. Odeslat POST /api/sessions/join.
3. Zkontrolovat odpověď serveru.

### Očekávaný výsledek

Připojení je odmítnuto.
Klient nezíská platný přístupový token.

## TC-BE-002 – Spuštění hry s jedním týmem

- Edge case: EC-BE-004
- Priorita: High
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Existuje lobby s hráči pouze v jednom týmu.

### Postup

1. Vytvořit herní session.
2. Registrovat hráče pouze do jednoho týmu.
3. Zavolat StartGame jako administrátor.
4. Zkontrolovat stav hry.

### Očekávaný výsledek

Spuštění je odmítnuto.
Hra zůstane ve stavu lobby.

## TC-BE-003 – Změna konfigurace během hry

- Edge case: EC-BE-006
- Priorita: Medium
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Hra je ve stavu running.

### Postup

1. Spustit hru.
2. Uložit aktuální konfiguraci.
3. Pokusit se změnit konfiguraci přes UpdateGameConfig.
4. Načíst aktuální stav hry.

### Očekávaný výsledek

Požadavek je odmítnut.
Původní konfigurace zůstane nezměněna.

## TC-BE-004 – Zásah dvou nepřátel

- Edge case: EC-BE-010
- Priorita: High
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Hra probíhá.
Střelec a dva nepřátelé jsou ve stavu alive.

### Postup

1. Zaznamenat počáteční skóre.
2. Odeslat jeden Fire požadavek se dvěma platnými cíli.
3. Zkontrolovat ShotResult.
4. Zkontrolovat stav obou cílů a skóre.

### Očekávaný výsledek

Oba cíle mají outcome eliminated.
Oba hráči přejdou do stavu respawning.
Skóre střelcova týmu se zvýší o dva body.

## TC-BE-005 – Duplicitní výstřel

- Edge case: EC-BE-011
- Priorita: High
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Hra probíhá a nepřátelský cíl je ve stavu alive.

### Postup

1. Odeslat platný Fire požadavek.
2. Odeslat stejný požadavek se stejným shotId.
3. Porovnat výsledky a skóre.

### Očekávaný výsledek

Druhý požadavek vrátí duplicate: true.
Vznikne pouze jedna eliminace.
Skóre se zvýší pouze o jeden bod.

## TC-BE-006 – Současný zásah jednoho cíle

- Edge case: EC-BE-012
- Priorita: High
- Typ: Integrační test
- Stav automatizace: K ověření

### Vstupní podmínky

Dva střelci stejného týmu a jeden nepřátelský cíl.
Všichni jsou ve stavu alive.

### Postup

1. Připravit dva Fire požadavky na stejný cíl.
2. Odeslat oba požadavky souběžně.
3. Zkontrolovat výsledky a skóre.

### Očekávaný výsledek

Pouze jeden požadavek způsobí eliminaci.
Druhý cíl bude odmítnut s TARGET_NOT_ALIVE.
Skóre se zvýší pouze o jeden bod.

## Přehled doplněných automatických testů

| Edge case        | Testovací třída | Případů | Výsledek |
| ---------------- | --------------- | ------: | -------- |
| EC-BE-001 až 006 | LobbyTests      |       6 | PASS     |
| EC-BE-010        | FireTests       |       1 | PASS     |
| EC-BE-025        | FireTests       |       1 | PASS     |
| EC-BE-026        | FireTests       |       1 | PASS     |
| EC-BE-035        | LobbyTests      |       2 | PASS     |
| EC-BE-036        | LobbyTests      |       4 | PASS     |
| EC-BE-037        | LobbyTests      |       2 | PASS     |
| EC-BE-038        | LobbyTests      |       3 | PASS     |
| EC-BE-039        | LobbyTests      |       1 | PASS     |
| EC-BE-040        | LobbyTests      |       1 | PASS     |
| EC-BE-041        | LobbyTests      |       1 | PASS     |
| EC-BE-042        | LobbyTests      |       1 | PASS     |
| EC-BE-043        | LobbyTests      |       1 | PASS     |
| EC-BE-044        | LobbyTests      |       2 | PASS     |
| EC-BE-045        | LobbyTests      |       1 | PASS     |
| EC-BE-046        | LobbyTests      |       1 | PASS     |
| Celkem           |                 |      29 | PASS     |

Všechny uvedené testy jsou automatizované
integrační testy využívající xUnit, SignalR
a testovací PostgreSQL databázi.
