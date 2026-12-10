# UnitTestsDemo: lekcia 02, Prečo sa to nedá testovať

Kód k lekcii **02 Prečo sa to nedá testovať** z výukovej aplikácie o unit testoch. Teória, zadanie a odpovede sú v aplikácii (vetva `webapp`), nie v tejto vetve.

| Vetva | Obsah |
|---|---|
| `lesson-02-start` | pôvodný, úmyselne netestovateľný `OrderService`: výpočet, kurz z API, čas, súbor aj Kafka v jednej metóde |
| `lesson-02-solved` | kód zadania + tri testy v `OrderServiceTests`, ktoré ukazujú, prečo to nejde: test v USD potrebuje internet, test so `SUMMER` zámerne zlyhá mimo júna až augusta |

Projekty:

- `UnitTestsDemo.API`: malé demo API, ktoré vypočíta cenu objednávky
- `UnitTestsDemo`: testovací projekt (xUnit v3, NSubstitute)
