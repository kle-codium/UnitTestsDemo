# UnitTestsDemo

Výuková aplikácia o unit testoch. Lekcie sa čítajú v aplikácii, kód k zadaniam je v samostatných vetvách a stiahne sa z aplikácie ako zip.

## Projekty

| Projekt | Obsah |
|---|---|
| `UnitTestsDemo.LearningApp` | výuková aplikácia (Blazor WebAssembly): lekcie s teóriou, zadaním a odpoveďami |
| `UnitTestsDemo.API` | malé demo API, ktoré vypočíta cenu objednávky, na ňom sú postavené zadania |
| `UnitTestsDemo` | testovací projekt (xUnit v3, NSubstitute) |

## Lekcie

Každá lekcia má teóriu a zadanie. Kód zadania je vo vetve `lesson-NN-start`, riešenie vo vetve `lesson-NN-solved`. Vetvy sú nezávislé, každú lekciu možno robiť samostatne.

| # | Lekcia | Vetvy | Odpovede |
|---|---|---|---|
| 00 | Druhy testov | len teória | |
| 01 | Prvý unit test | `lesson-01-start`, `lesson-01-solved` | |
| 02 | Prečo sa to nedá testovať | `lesson-02-start`, `lesson-02-solved` | áno |
| 03 | Testovateľný návrh | `lesson-03-start`, `lesson-03-solved` | áno |
| 04 | Testovacie náhrady | `lesson-04-start`, `lesson-04-solved` | áno |
| 05 | Dobrý a zlý test | `lesson-05-start`, `lesson-05-solved` | áno |
| 06 | Oprava chyby test-first | `lesson-06-start`, `lesson-06-solved` | |

Tlačidlá „Stiahnuť zadanie“ a „Stiahnuť riešenie“ vedú na zip vetvy z GitHubu. Kým je repozitár súkromný, fungujú len pre prihlásených používateľov s prístupom.

## Ako je aplikácia postavená

- Texty lekcií sú v `UnitTestsDemo.LearningApp/Content` ako Markdown: `NN-teoria.md`, `NN-zadanie.md` a `NN-odpovede.md`. Do aplikácie sú vložené ako embedded resources a zobrazené cez Markdig.
- Zoznam lekcií (číslo, adresa, názov, či má zadanie a odpovede) je v `Lessons.cs`. Novú lekciu pridáš riadkom v `Lessons.All` a súbormi v `Content`.

## Doména: cena objednávky

API prijme objednávku, vypočíta jej cenu, uloží ju a pošle správu o novej objednávke.

- cena = súčet `unitPrice × quantity` za všetky riadky (v EUR)
- zľava 5 % pri medzisúčte od 500 EUR, zľava 10 % od 1000 EUR
- promo kód `SUMMER` pridáva ďalšiu zľavu 10 % v mesiacoch jún až august
- ak je objednávka v inej mene ako EUR, cena sa prepočíta aktuálnym kurzom z externého API ([frankfurter.dev](https://frankfurter.dev))
- výsledok sa zaokrúhli na 2 desatinné miesta

## Pôvodné vetvy

Vetvy `start`, `after-refactor` a `solution` sú pôvodná verzia workshopu so zadaniami v priečinku `exercises`. Ich obsah prešiel do aplikácie a lekcií.
