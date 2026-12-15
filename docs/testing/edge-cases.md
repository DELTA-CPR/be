# Edge cases – Game of Tag

## Účel

Identifikace hraničních a nestandardních situací,
které mohou způsobit nesprávné chování aplikace.

## Backend

### Lobby a autentizace

| ID        | Situace                                | Očekávané chování                    |
| --------- | -------------------------------------- | ------------------------------------ |
| EC-BE-001 | Připojení pomocí neplatného kódu hry   | Připojení je odmítnuto               |
| EC-BE-002 | Požadavek bez JWT tokenu               | HTTP 401 u chráněného REST endpointu |
| EC-BE-003 | Použití neplatného JWT tokenu          | Přístup je odmítnut                  |
| EC-BE-004 | Spuštění hry s jediným obsazeným týmem | Hra se nespustí                      |
| EC-BE-005 | Spuštění hry bez hráčů                 | Hra se nespustí                      |
| EC-BE-006 | Změna konfigurace během hry            | Změna je odmítnuta                   |
| EC-BE-007 | Registrace již použitého markeru       | Registrace je odmítnuta              |
| EC-BE-008 | Registrace duplicitní přezdívky        | Registrace je odmítnuta              |
| EC-BE-009 | Opakované propojení hráče se zařízením | HTTP 409                             |

### Střelba a skóre

| ID        | Situace                                             | Očekávané chování                        |
| --------- | --------------------------------------------------- | ---------------------------------------- |
| EC-BE-010 | Dva platné nepřátelské cíle v jednom výstřelu       | Oba jsou eliminováni, skóre se zvýší o 2 |
| EC-BE-011 | Opakované odeslání stejného shotId                  | Skóre se nezvýší podruhé                 |
| EC-BE-012 | Dva hráči současně zasáhnou stejný cíl              | Pouze jedna eliminace a jeden bod        |
| EC-BE-013 | Hráč zasáhne sám sebe                               | Zásah je odmítnut                        |
| EC-BE-014 | Zásah spoluhráče při vypnutém friendly fire         | Zásah je odmítnut                        |
| EC-BE-015 | Zásah spoluhráče při zapnutém friendly fire         | Eliminace bez zvýšení skóre              |
| EC-BE-016 | Zásah již eliminovaného hráče                       | Zásah je odmítnut                        |
| EC-BE-017 | Zásah chráněného hráče                              | Zásah je odmítnut                        |
| EC-BE-018 | Eliminovaný hráč se pokusí vystřelit                | Výstřel je odmítnut                      |
| EC-BE-019 | Výstřel obsahuje neznámý cíl                        | Cíl je odmítnut                          |
| EC-BE-020 | Výstřel obsahuje spawn marker                       | Cíl je odmítnut                          |
| EC-BE-021 | Výstřel mimo probíhající hru                        | Výstřel je odmítnut                      |
| EC-BE-022 | Prázdný seznam cílů                                 | Výstřel je odmítnut                      |
| EC-BE-023 | Překročení maximálního počtu cílů                   | Výstřel je odmítnut                      |
| EC-BE-024 | Příliš časté odesílání výstřelů                     | RATE_LIMITED                             |
| EC-BE-025 | Čas výstřelu mimo povolenou toleranci               | TIMESTAMP_OUT_OF_RANGE                   |
| EC-BE-026 | Opakování již zpracovaného výstřelu po skončení hry | Vrácení původního výsledku               |
| EC-BE-027 | Současné ukončení hry a výstřel                     | Konzistentní stav a výsledné skóre       |

### Respawn

| ID        | Situace                                     | Očekávané chování                   |
| --------- | ------------------------------------------- | ----------------------------------- |
| EC-BE-028 | Použití spawn markeru cizího týmu           | Respawn je odmítnut                 |
| EC-BE-029 | Použití neplatného spawn markeru            | Respawn je odmítnut                 |
| EC-BE-030 | Současný automatický respawn a sken markeru | Pouze jeden respawn                 |
| EC-BE-031 | Vypršení časovače v QR režimu               | Hráč se automaticky neoživí         |
| EC-BE-032 | Pokus o respawn po skončení hry             | Respawn je odmítnut                 |
| EC-BE-033 | Vypršení ochrany po respawnu                | Hráč může být znovu zasažen         |
| EC-BE-034 | Vypnuté skenování základny                  | Automatický respawn zůstane funkční |

### Validace konfigurace a vstupních údajů

| ID        | Situace                                | Očekávané chování      |
| --------- | -------------------------------------- | ---------------------- |
| EC-BE-035 | RespawnSeconds mimo povolený rozsah    | INVALID_ARGUMENT       |
| EC-BE-036 | Hraniční platné hodnoty RespawnSeconds | Konfigurace je přijata |
| EC-BE-037 | FireWindowMs mimo povolený rozsah      | INVALID_ARGUMENT       |
| EC-BE-038 | Prázdná nebo příliš dlouhá přezdívka   | INVALID_ARGUMENT       |

### Správa hráčů a spawn pointů

| ID        | Situace                                | Očekávané chování                          |
| --------- | -------------------------------------- | ------------------------------------------ |
| EC-BE-039 | Změna přezdívky a týmu v lobby         | Údaje a mapping version se aktualizují     |
| EC-BE-040 | Změna týmu během hry                   | WRONG_PHASE                                |
| EC-BE-041 | Odstranění hráče                       | Hráč zmizí z mapping table a obdrží Kicked |
| EC-BE-042 | Odstranění neexistujícího hráče        | PLAYER_NOT_FOUND                           |
| EC-BE-043 | Registrace do neexistujícího týmu      | TEAM_NOT_FOUND                             |
| EC-BE-044 | Prázdný název spawn pointu             | INVALID_ARGUMENT                           |
| EC-BE-045 | Odstranění spawn pointu                | Marker zmizí z mapping table               |
| EC-BE-046 | Odstranění neexistujícího spawn pointu | SPAWN_POINT_NOT_FOUND                      |

## Mobilní aplikace – návrh k ověření

| ID        | Situace                               | Očekávané chování                         |
| --------- | ------------------------------------- | ----------------------------------------- |
| EC-FE-001 | Dva nepřátelé současně v zaměřovači   | Správná identifikace obou cílů            |
| EC-FE-002 | Osoba bez registrovaného markeru      | Není považována za platný cíl             |
| EC-FE-003 | Neznámý marker v záběru               | Není považován za platný cíl              |
| EC-FE-004 | Spawn marker v zaměřovači             | Není považován za hráče                   |
| EC-FE-005 | Opakovaná detekce stejného hráče      | Cíl není započítán vícekrát               |
| EC-FE-006 | Jeden stisk střelby během více snímků | Maximálně jeden požadavek na výstřel      |
| EC-FE-007 | Detekce po vypršení fireWindowMs      | Výstřel se neodešle                       |
| EC-FE-008 | Ztráta internetového připojení        | Upozornění, výstřel se nezařadí do fronty |
| EC-FE-009 | Obnovení internetového připojení      | Synchronizace aktuálního stavu hry        |
| EC-FE-010 | Zamítnutí oprávnění ke kameře         | Aplikace nespadne a informuje uživatele   |
| EC-FE-011 | Částečně zakrytý marker               | Nedojde k chybné identifikaci             |
| EC-FE-012 | Nedostatečné osvětlení                | Nedojde k falešnému zásahu                |

## Poznámky

Pravidlo skórování při friendly fire čeká na finální
potvrzení týmem.

Scénáře mobilní aplikace jsou předběžné a budou
upřesněny po analýze repozitáře app.

Scénáře venkovního režimu s GPS budou doplněny
po ověření jeho specifikace.

## Audit existujících automatických testů

Datum kontroly: 14. 12. 2026

### Pokryté edge cases

- EC-BE-007 až EC-BE-009
- EC-BE-011 až EC-BE-024
- EC-BE-027 až EC-BE-033

### Částečně pokryté edge cases

- EC-BE-025 – doplnit test času výstřelu v budoucnosti
  a ověřit hraniční hodnoty časové tolerance.

### Chybějící testy

| Edge case | Priorita | Stav |
| --------- | -------- | ---- |
| EC-BE-001 | High     | TODO |
| EC-BE-002 | High     | TODO |
| EC-BE-003 | High     | TODO |
| EC-BE-004 | High     | TODO |
| EC-BE-005 | High     | TODO |
| EC-BE-006 | Medium   | TODO |
| EC-BE-010 | High     | TODO |
| EC-BE-026 | High     | TODO |

### Souhrn

- Pokryté: 24
- Částečně pokryté: 1
- Chybějící: 8

Audit vychází z dříve poskytnutých testovacích souborů.
Výsledky budou ověřeny proti aktuální verzi repozitáře.

## Finální stav testování backendu

Datum: 14. 12. 2026

| Stav               | Počet edge cases |
| ------------------ | ---------------: |
| Pokryté            |               45 |
| Částečně pokryté   |                1 |
| Nepokryté          |                0 |
| Celkem evidovaných |               46 |

### Částečně pokryté edge cases

- EC-BE-025 – otestováno příliš staré časové
  razítko a časové razítko v budoucnosti.
  Zbývá ověřit přesné hranice časové tolerance.

### Implementace

- LobbyTests.cs – 26 nových testovacích případů.
- FireTests.cs – 3 nové testovací případy.

Celkem bylo přidáno 29 testovacích případů.
Všech 62 backendových testů prošlo úspěšně.

Frontendové edge cases budou ověřeny samostatně
v repozitáři app.
