# Cvičenie 4: odpovede (vetva `solution`)

Testy sú v `UnitTestsDemo/Part4_SpotTheFlaw/ReviewTests.cs`.

## Čo je na ktorom teste zlé

| Test | Problém | Ako to opraviť |
|---|---|---|
| `Calculate_LargeOrder_GetsDiscount` | **Slabé overenie.** `total < 600` prejde pri akejkoľvek zľave, aj pri 50 % alebo 100 %. Neoveruje, aká zľava sa dala. | Konkrétna hodnota: `Assert.Equal(570m, total)`. |
| `Calculate_SummerPromo_AppliesPromoDiscount` | **Závisí od dátumu a má logiku.** Berie `DateTime.Now` a podľa mesiaca vyberie, čo očakáva. Každý deň beží len jedna vetva a test nikdy neoverí, že promo funguje aj nefunguje. | Dva testy (alebo `[Theory]`) s pevnými dátumami: júl dá 90, december dá 100. |
| `Calculate_Subtotal_MatchesExpectedFormula` | **Kopíruje produkčnú logiku.** Očakávaná hodnota sa počíta tým istým vzorcom ako v kóde. Ak je pravidlo v kóde nesprávne, test je nesprávny rovnako. Pri zmene pravidla sa musia zmeniť obe miesta. | Pevné očakávané hodnoty: 100 → 100, 600 → 570, 1200 → 1080. |
| `Calculate_ValidOrder_DoesNotThrow` | **Prázdne tvrdenie.** Overuje len to, že nevznikla výnimka. Akýkoľvek nesprávny výsledok prejde. | Over výsledok: v júli s `SUMMER` je to 90. |
| `Calculate_Order_ReturnsDecimal` | **Nemôže zlyhať.** Návratový typ je `decimal` už podľa kompilátora. | Zmazať. |
| `PlaceOrder_EurOrder_CallsAllCollaborators` | **Testuje implementáciu, nie správanie.** Overuje, že sa zavolali metódy, ale cez `Arg.Any` nie s čím, a cenu vôbec nekontroluje. Štyri mocky. Pri vnútornom refaktoringu sa rozbije, hoci sa správanie nezmenilo. | Over výsledok: cena vrátenej objednávky a že sa dá načítať z repozitára. Pozri `OrderServiceTests` (skutočný repozitár v pamäti, mock len tam, kde treba). |

## Hra na pokazený kód: čo sa stalo

Namerané na kóde z vetvy `solution`, dnes mimo mesiacov jún až august. Každá zmena v `PricingCalculator` a spustenie len testov zo cvičenia 4:

| Zmena kódu | Ktoré testy zlyhali |
|---|---|
| `>= 500` na `> 500` (hranica zľavy) | **žiadny** |
| zľava 5 % na 50 % | len `MatchesExpectedFormula` (pri 600) |
| promo kód vymazaný | **žiadny** (zlyhal by len v lete) |
| výsledok vždy 0 | `SummerPromo` a `MatchesExpectedFormula` (3 prípady) |

Postrehy:

- Pokazená hranica prešla úplne nepozorovane: žiadny z testov nepoužíva presne 500.
- Test, ktorý kopíruje vzorec, **zachytil** dve zmeny, takže nie je zbytočný. Jeho problém je inde: neoveruje pravidlo nezávisle. Keby autor vzorec skopíroval s chybou, prejde aj nesprávny kód.
- Test s promo kódom by zlyhal pri vymazanom promo len v lete. To je presne dôsledok závislosti od dátumu.
- Testy `LargeOrder`, `DoesNotThrow`, `ReturnsDecimal` a `CallsAllCollaborators` prešli pri všetkých zmenách, vrátane výsledku vždy 0.
