# UnitTestsDemo: lekcia 01, Prvý unit test

Kód k lekcii **01 Prvý unit test** z výukovej aplikácie o unit testoch. Teória a zadanie sú v aplikácii (vetva `webapp`), nie v tejto vetve.

| Vetva | Obsah |
|---|---|
| `lesson-01-start` | refaktorovaný kód: výpočet v `PricingCalculator`, vonkajší svet za interfaces v `Ports.cs`, implementácie v `Adapters.cs`, zatiaľ bez testov |
| `lesson-01-solved` | kód zadania + testy `PricingCalculatorTests` |

Projekty:

- `UnitTestsDemo.API`: malé demo API, ktoré vypočíta cenu objednávky
- `UnitTestsDemo`: testovací projekt (xUnit v3, NSubstitute)
