# UnitTestsDemo: lekcia 03, Testovateľný návrh

Kód k lekcii **03 Testovateľný návrh** z výukovej aplikácie o unit testoch. Teória, zadanie a odpovede sú v aplikácii (vetva `webapp`), nie v tejto vetve.

| Vetva | Obsah |
|---|---|
| `lesson-03-start` | pôvodný, úmyselne netestovateľný `OrderService`: výpočet, kurz z API, čas, súbor aj Kafka v jednej metóde |
| `lesson-03-solved` | refaktorovaný kód: výpočet v `PricingCalculator`, vonkajší svet za interfaces v `Ports.cs`, implementácie v `Adapters.cs`, čas cez `TimeProvider`, registrácia v `Program.cs` |

Projekty:

- `UnitTestsDemo.API`: malé demo API, ktoré vypočíta cenu objednávky
- `UnitTestsDemo`: testovací projekt (xUnit v3, NSubstitute)
