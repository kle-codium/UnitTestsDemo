# Cvičenie 3: Napíš unit testy (vetva `after-refactor`)

Cieľ: napísať ručne unit testy pre `PricingCalculator.Calculate` podľa opisu pravidiel. Žiadna AI, vlastná hlava.

## Pravidlá výpočtu ceny

- Cena objednávky je súčet `unitPrice × quantity` za všetky riadky (v EUR).
- Pri medzisúčte od 500 EUR je zľava 5 %, od 1000 EUR zľava 10 %.
- Promo kód `SUMMER` pridáva ďalšiu zľavu 10 % v mesiacoch jún až august. Iný alebo žiadny kód nič nepridáva.
- Ak je kurz iný ako 1, výsledná cena po zľave sa vynásobí kurzom.
- Výsledok je zaokrúhlený na 2 desatinné miesta.

## Zadanie

Vytvor súbor `UnitTestsDemo/PricingCalculatorTests.cs` a napíš testy, ktoré tieto pravidlá overia.

Konvencie:

- názov `Metóda_Scenár_Očakávanie`, napríklad `Calculate_Subtotal500_Applies5PercentDiscount`
- tri časti testu: Arrange, Act, Assert
- `[Fact]` pre jeden prípad, `[Theory]` s `[InlineData]` pre viac vstupov
- test je nezávislý od aktuálneho dátumu: dátum posielaš ako parameter

## Rady

- Hranice sú tam, kde sa pravidlo mení: 499,99 / 500 / 1000 a 31. máj / 1. jún / 31. august / 1. september.
- Jeden test, jedno správanie. Keď zlyhá, má názov hneď povedať, čo je zle.

## Overenie vlastných testov

Test, ktorý nikdy nezlyhá, nie je užitočný. Skús v `PricingCalculator` zámerne pokaziť kód (napríklad `>= 500` zmeň na `> 500`) a spusti testy. Mal by zlyhať aspoň jeden. Potom kód vráť späť (`git checkout -- UnitTestsDemo.API`).

Pokračuj cvičením 4.
