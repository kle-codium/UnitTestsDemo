# UnitTestsDemo

Malé demo API na precvičenie unit testovania. Slúži ako podklad pre workshop o unit testoch: najprv si povieme, aké druhy testov existujú a prečo samotné unit testy nestačia, a potom si na tomto projekte ukážeme, ako sa píšu a čo robia s návrhom kódu.

## Doména: cena objednávky

API prijme objednávku, vypočíta jej cenu, uloží ju a pošle správu o novej objednávke.

Pravidlá výpočtu ceny:

- cena = súčet `unitPrice × quantity` za všetky riadky (v EUR)
- zľava 5 % pri medzisúčte od 500 EUR, zľava 10 % od 1000 EUR
- promo kód `SUMMER` pridáva ďalšiu zľavu 10 % v mesiacoch jún až august
- ak je objednávka v inej mene ako EUR, cena sa prepočíta aktuálnym kurzom z externého API ([frankfurter.dev](https://frankfurter.dev))
- výsledok sa zaokrúhli na 2 desatinné miesta

## Endpointy

| Metóda | Cesta | Popis |
|---|---|---|
| `POST` | `/orders` | vytvorí objednávku a vráti ju s vypočítanou cenou |
| `GET` | `/orders/{id}` | vráti uloženú objednávku, alebo 404 |

Ukážkové požiadavky sú v [UnitTestsDemo.API.http](UnitTestsDemo.API/UnitTestsDemo.API.http).

## Štruktúra

```
UnitTestsDemo.API/
  Program.cs                 endpointy a registrácia služieb
  Orders/
    PricingCalculator.cs     čistá biznis logika (cena, zľavy, promo, kurz)
    OrderService.cs          zloženie krokov: kurz, výpočet, uloženie, log, správa
    Ports.cs                 rozhrania na vonkajší svet
    Adapters.cs              ich implementácie
    Models.cs                požiadavka, objednávka, riadok
UnitTestsDemo/
  UnitTestsDemo.Tests.csproj testovací projekt (xUnit v3, NSubstitute)
```

Vonkajší svet je za rozhraniami v `Ports.cs`:

| Rozhranie | Čo zastupuje |
|---|---|
| `IExchangeRateProvider` | externé API s kurzami |
| `IOrderRepository` | databáza (v demo iba slovník v pamäti) |
| `IOrderLog` | zápis do súboru `orders.log` |
| `IOrderPublisher` | správa do Kafky (v demo iba výpis do konzoly) |

Čas sa berie z `TimeProvider`.

## Vetvy

| Vetva | Obsah |
|---|---|
| `start` | pôvodný, úmyselne netestovateľný kód: všetko v jednej metóde `OrderService.PlaceOrder` |
| `after-refactor` | biznis logika vytiahnutá do `PricingCalculator`, závislosti za rozhraniami, správanie rovnaké |
| `solution` | hotové testy a opravy chýb po jednotlivých krokoch (história commitov je súčasť riešenia) |

## Cvičenia

Zadania sú v priečinku [exercises](exercises). Robia sa postupne, každé na vetve, kde je potrebný kód.

| # | Cvičenie | Vetva |
|---|---|---|
| 1 | [Skús to otestovať](exercises/01-feel-the-pain.md) | `start` |
| 2 | [Sprav kód testovateľným](exercises/02-make-it-testable.md) | `start` |
| 3 | [Napíš unit testy](exercises/03-write-tests.md) | `after-refactor` |
| 4 | [Nájdi chybu v testoch](exercises/04-spot-the-flaw.md) | `after-refactor` |
| 5 | [Oprava chyby test-first](exercises/05-test-first-bug-fix.md) | `after-refactor` |

Vetva `solution` ukazuje riešenia a obsahuje odpovede ku cvičeniu 4.

## Spustenie

API:

```powershell
dotnet run --project UnitTestsDemo.API
```

Testy: cez Test Explorer vo Visual Studiu. Z terminálu ide spustiť testovací projekt priamo:

```powershell
dotnet run --project UnitTestsDemo/UnitTestsDemo.Tests.csproj
```

(`dotnet test` na .NET 10 SDK s xUnit v3 vyžaduje samostatné nastavenie testovacieho runnera.)

Aplikácia zapisuje do súboru `orders.log` v pracovnom adresári a volá externé API s kurzami, takže pre objednávky v inej mene ako EUR potrebuje internet.
