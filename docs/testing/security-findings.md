# Bezpečnostní nálezy – Game of Tag

## Metodika

Kontrola přímých a tranzitivních NuGet závislostí backendu
proti databázi známých zranitelností.

Použitý příkaz:

`dotnet package list --vulnerable --include-transitive`

Kontrola je automatizována pomocí GitHub Actions
v souboru `.github/workflows/security-scan.yml`.

## Přehled nálezů

| ID      | Balíček                    | Verze  | Závažnost | Stav |
| ------- | -------------------------- | ------ | --------- | ---- |
| SEC-001 | Microsoft.Bcl.Cryptography | 10.0.2 | High      | Open |

## SEC-001 – Zranitelná tranzitivní závislost

- Datum zjištění: 14. 12. 2026
- Balíček: Microsoft.Bcl.Cryptography
- Verze: 10.0.2
- Závažnost: High
- Typ závislosti: tranzitivní
- Dotčené projekty: Be, Be.Tests
- Identifikátor: GHSA-jhxf-6qff-p2jg
- Stav: Open

### Popis

Při kontrole NuGet závislostí byla nalezena známá
zranitelnost v balíčku Microsoft.Bcl.Cryptography.

Nález byl potvrzen lokálním i automatizovaným
bezpečnostním scanem.

Konkrétní dopad na aplikaci zatím nebyl ověřen.

### Doporučené řešení

- Prověřit dostupnost opravené verze závislosti.
- Konzultovat aktualizaci s vývojáři.
- Po aktualizaci znovu spustit testy a security scan.

### Zdroj

https://github.com/advisories/GHSA-jhxf-6qff-p2jg
