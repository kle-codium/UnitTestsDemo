# UnitTestsDemo: lekcia 04, Testovacie náhrady

Kód k lekcii **04 Testovacie náhrady** z výukovej aplikácie o unit testoch. Teória, zadanie a odpovede sú v aplikácii (vetva `webapp`), nie v tejto vetve.

| Vetva | Obsah |
|---|---|
| `lesson-04-start` | refaktorovaný kód: výpočet v `PricingCalculator`, vonkajší svet za interfaces v `Ports.cs`, implementácie v `Adapters.cs`, s testami `PricingCalculatorTests` |
| `lesson-04-solved` | kód zadania + testy `OrderServiceTests` s NSubstitute a `FakeTimeProvider` |

Projekty:

- `UnitTestsDemo.API`: malé demo API, ktoré vypočíta cenu objednávky
- `UnitTestsDemo`: testovací projekt (xUnit v3, NSubstitute, `FakeTimeProvider`)
