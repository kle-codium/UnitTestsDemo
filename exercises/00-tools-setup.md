# Nástroje: čo si nainštalovať a načo slúžia balíky

Prehľad nástrojov, s ktorými v cvičeniach pracujeme: čo treba mať v počítači, aké NuGet balíky sú v projekte a na čo sú, a ako sa testy spúšťajú.

## 1. Čo si nainštalovať

| Nástroj | Poznámka |
|---|---|
| **.NET SDK 10 alebo novší** | Projekty cielia na `net10.0`. Na zostavenie stačí SDK 10 a novší, na spustenie treba .NET 10 runtime. Overenie: `dotnet --list-sdks` a `dotnet --list-runtimes`. |
| **Visual Studio** | Riešenie je vo formáte `.slnx`. Visual Studio ho podporuje od verzie 17.14 (vo verzii 17.13 len po zapnutí funkcie v náhľadových nastaveniach). |
| **Git** | Na stiahnutie repozitára a prepínanie vetiev. |
| **Internet** | Pri prvom zostavení sa sťahujú NuGet balíky. Pri objednávkach v inej mene ako EUR volá aplikácia externé API s kurzami. |

Z príkazového riadku sa dá pracovať aj bez Visual Studia: `.slnx` podporuje `dotnet` CLI od SDK 9.0.200.

Netreba nič ďalšie: žiadnu databázu, žiadnu Kafku ani Postman. Databáza je v demo len slovník v pamäti a Kafka je výpis do konzoly. Požiadavky na API sa dajú poslať Postmanom, alebo zo súboru `UnitTestsDemo.API/UnitTestsDemo.API.http`.

### Overenie, že všetko funguje

```powershell
git clone <adresa-repozitára>
```

```powershell
dotnet build UnitTestsDemo.slnx
```

```powershell
dotnet run --project UnitTestsDemo/UnitTestsDemo.Tests.csproj
```

Posledný príkaz spustí testy. Pozri aj časť 5 o spúšťaní testov.

## 2. Balíky v projektoch

### Testovací projekt `UnitTestsDemo.Tests`

| Balík | Verzia | Čo robí | Vetvy |
|---|---|---|---|
| `xunit.v3` | 4.0.3 | testovací framework: `[Fact]`, `[Theory]`, `Assert` | všetky |
| `xunit.analyzers` | 2.3.0 | upozorní pri typických chybách v xUnit testoch (napríklad chýbajúci `CancellationToken`) | všetky |
| `xunit.runner.visualstudio` | 4.0.1 | adaptér, vďaka ktorému testy nájde a spustí Test Explorer vo Visual Studiu | všetky |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | testovací hostiteľ pre Visual Studio a VSTest | všetky |
| `NSubstitute` | 6.2.0 | knižnica na náhrady závislostí (mocky a stuby) | všetky |
| `NSubstitute.Analyzers.CSharp` | 1.0.17 | upozorní, keď sa NSubstitute použije nesprávne | všetky |
| `coverlet.collector` | 6.0.4 | zbieranie pokrytia kódu testami (v cvičeniach ho nepoužívame) | všetky |
| `Microsoft.Extensions.TimeProvider.Testing` | 10.11.1 | `FakeTimeProvider`: hodiny, ktoré v teste nastavíme | len `solution` |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.15 | `WebApplicationFactory`: spustenie celého API v teste | len `solution` |

Testovací projekt odkazuje na projekt `UnitTestsDemo.API`.

### Projekt `UnitTestsDemo.API`

| Balík | Verzia | Čo robí |
|---|---|---|
| `Microsoft.AspNetCore.OpenApi` | 10.0.15 | popis API (OpenAPI), súčasť šablóny minimal API |

Balíky `Microsoft.Extensions.TimeProvider.Testing` a `Microsoft.AspNetCore.Mvc.Testing` sú len vo vetve `solution`, lebo sa používajú až v hotových testoch. Zvyšok je vo všetkých vetvách rovnaký.

## 3. xUnit v3

xUnit je framework, v ktorom testy píšeme. Verzia 3 prináša jednu zmenu, ktorú je dobré poznať: **testovací projekt je samostatná spustiteľná aplikácia**, preto ho vieme spustiť aj cez `dotnet run`.

Základné stavebné bloky (príklady sú z vetvy `solution`):

```csharp
// jeden prípad
[Fact]
public void Calculate_MultipleLines_SumsPriceTimesQuantity()
{
    ...
}

// viac vstupov, jeden test (skrátené)
[Theory]
[InlineData(100, 100)]
[InlineData(500, 475)]
public void Calculate_Subtotal_AppliesVolumeDiscount(decimal subtotal, decimal expectedTotal)
{
    ...
}
```

- **`[Fact]`** je test bez parametrov, **`[Theory]`** s **`[InlineData]`** je ten istý test pre viac vstupov. Desatinné čísla sa v atribúte píšu ako bežné čísla a xUnit ich prevedie na `decimal`.
- **Nová inštancia triedy pre každý test.** Konštruktor triedy sa preto dá použiť na spoločné nastavenie (pozri `OrderServiceTests`) a testy sa navzájom neovplyvňujú.
- **Overenia:** `Assert.Equal`, `Assert.True`, `Assert.Null`, `Assert.Throws<T>`, `Record.Exception` a ďalšie.
- **`IClassFixture<T>`** zdieľa jednu inštanciu pomocného objektu medzi testami triedy. Používame ho na `WebApplicationFactory` v `OrdersApiTests`.
- **`TestContext.Current.CancellationToken`:** metódy, ktoré prijímajú `CancellationToken`, dostanú v testoch tento token. Analyzátor `xunit.analyzers` na to upozorní varovaním.

## 4. NSubstitute

NSubstitute vytvorí náhradu za rozhranie, aby sme v teste neboli závislí na skutočnej databáze, API alebo súbore. Príklady sú z `OrderServiceTests`:

```csharp
// vytvorenie náhrady
var log = Substitute.For<IOrderLog>();

// čo má náhrada vrátiť
rates.GetRate("USD").Returns(2m);

// overenie, že sa metóda zavolala
log.Received(1).Append(order);

// overenie, že sa nezavolala
await rates.DidNotReceive().GetRate(Arg.Any<string>());
```

Pravidlá, ktoré z cvičení vyplývajú:

- Náhradu možno vytvoriť len pre **rozhrania a virtuálne členy**. Preto máme závislosti za rozhraniami.
- Ak existuje jednoduchá skutočná implementácia (napríklad `InMemoryOrderRepository`), je často lepšia ako mock.
- Veľa mockov v jednom teste je znamenie, že trieda robí príliš veľa vecí. `OrderServiceTests` potrebuje päť závislostí a upozorňuje na to komentárom.
- Test, ktorý overuje len volania metód a nie výsledok, testuje implementáciu, nie správanie (cvičenie 4).

## 5. Ako spúšťať testy

**Visual Studio:** Test Explorer (menu Test → Test Explorer). Testy nájde adaptér `xunit.runner.visualstudio`.

**Z príkazového riadku:**

```powershell
dotnet run --project UnitTestsDemo/UnitTestsDemo.Tests.csproj
```

Výber testov podľa triedy alebo menného priestoru:

```powershell
dotnet run --project UnitTestsDemo/UnitTestsDemo.Tests.csproj -- -class UnitTestsDemo.Tests.PricingCalculatorTests
```

```powershell
dotnet run --project UnitTestsDemo/UnitTestsDemo.Tests.csproj -- -namespace UnitTestsDemo.Tests.Part4
```

### Prečo nejde `dotnet test`

Na .NET 10 SDK a novšom skončí `dotnet test` v tomto projekte chybou:

```
Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later.
If you use dotnet test, you should opt-in to the new dotnet test experience.
```

xUnit v3 používa nový testovací runner, Microsoft Testing Platform, a `dotnet test` ho na .NET 10 SDK vyžaduje zapnúť v súbore `global.json`. Podľa dokumentácie Microsoftu je to nastavenie `"test": { "runner": "Microsoft.Testing.Platform" }` a platí pre celé riešenie. V tomto repozitári nie je urobené (a nevyskúšané), preto testy spúšťame cez `dotnet run` alebo Test Explorer.

## Zdroje

- [Začíname s xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started)
- [Microsoft Testing Platform v xUnit v3](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform)
- [Podpora `.slnx` v `dotnet` CLI](https://devblogs.microsoft.com/dotnet/introducing-slnx-support-dotnet-cli)
- [Testovanie cez `dotnet test`](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test)
