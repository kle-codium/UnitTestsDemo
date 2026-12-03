# Cvičenie 4: Nájdi chybu v testoch (vetva `after-refactor`)

Cieľ: vedieť posúdiť cudzí test. Súbor `UnitTestsDemo/Part4_SpotTheFlaw/ReviewTests.cs` obsahuje šesť testov. Všetky prechádzajú, ale každý má nejaký problém.

## Zadanie

1. Prečítaj testy a ku každému odpovedz na kontrolné otázky nižšie.
2. **Hra na pokazený kód.** V `PricingCalculator` zámerne zmeň niečo (napríklad `>= 500` na `> 500`, zľavu 5 % na 50 %, alebo vymaž promo) a spusti testy. Ktoré testy zostanú zelené napriek pokazenému kódu? Po každom pokuse kód vráť (`git checkout -- UnitTestsDemo.API`).

## Kontrolné otázky

- Zlyhal by test, keby bol kód nesprávny?
- Overuje správanie, alebo to, ako je kód napísaný?
- Je výsledok vždy rovnaký (dátum, poradie, prostredie)?
- Hovorí názov, čo sa overuje, a vieš z neho pri zlyhaní zistiť, čo je zle?
- Nekopíruje test logiku z produkčného kódu?
- Koľko mockov test potrebuje a prečo?

Odpovede sú vo vetve `solution`.

Pokračuj cvičením 5.
