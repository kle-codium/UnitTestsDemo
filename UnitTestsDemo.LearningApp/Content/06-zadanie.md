# Zadanie: oprava chyby test-first

Cieľ: opraviť chybu tak, aby regresný test najprv zlyhal a po oprave prešiel.

## Postup pre každý tiket

1. Prečítaj tiket a nájdi relevantný kód.
2. Napíš test, ktorý chybu reprodukuje.
3. Spusti ho. **Musí zlyhať, a z očakávaného dôvodu.** Prečítaj si hlásenie: sedí s tým, čo tiket opisuje?
4. Oprav produkčný kód, čo najmenšou zmenou.
5. Spusti nový test a potom všetky ostatné.

Ak test prejde ešte pred opravou, nereprodukuje skutočnú chybu (alebo ide o integračný problém, ktorý unit test nezachytí).

## Tikety

**Tiket 1.** Zákazník s objednávkou za 1000 EUR a promo kódom `SUMMER` v júli dostal zľavu 20 %. Obchodníci hovoria, že celková zľava nemá presiahnuť 15 %.

**Tiket 2.** Objednávka s cenou 10,005 EUR sa zobrazila ako 10,00 EUR. Má sa zaokrúhľovať matematicky, teda na 10,01 EUR.

**Tiket 3.** Objednávka s množstvom -1 znížila celkovú cenu. Množstvo musí byť kladné. Pri nulovom alebo zápornom množstve má výpočet vyhodiť `ArgumentException`.

## Porovnanie

Riešenie na stiahnutie obsahuje opravy všetkých troch tiketov. Postup krok za krokom je v [histórii vetvy `lesson-06-solved`](https://github.com/kle-codium/UnitTestsDemo/commits/lesson-06-solved): každý tiket má dva commity, `red` (test zlyhá) a `green` (oprava).
