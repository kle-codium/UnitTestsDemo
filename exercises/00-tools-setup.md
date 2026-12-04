# Nástroje

## 1. NuGet balíky pre testovanie

| Balík | Čo robí |
|---|---|
| `xunit.v3` | testovací framework: `[Fact]`, `[Theory]`, `Assert` |
| `xunit.analyzers` | upozorní pri typických chybách v xUnit testoch (napríklad chýbajúci `CancellationToken`) |
| `xunit.runner.visualstudio` | adaptér, vďaka ktorému testy nájde a spustí Test Explorer vo Visual Studiu |
| `Microsoft.NET.Test.Sdk` | testovací hostiteľ pre Visual Studio a VSTest |
| `NSubstitute` | knižnica na náhrady závislostí (mocky a stuby) |
| `NSubstitute.Analyzers.CSharp` | upozorní, keď sa NSubstitute použije nesprávne |
| `coverlet.collector` | zbieranie pokrytia kódu testami |
| `Microsoft.Extensions.TimeProvider.Testing` | `FakeTimeProvider`: hodiny, ktoré v teste nastavíme |

## 2. xUnit v3

xUnit je framework, v ktorom testy píšeme.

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

- **`[Fact]`** je test bez parametrov, **`[Theory]`** s **`[InlineData]`** je ten istý test pre viac vstupov.
- **Nová inštancia triedy pre každý test.** Konštruktor triedy sa preto dá použiť na spoločné nastavenie (pozri `OrderServiceTests`) a testy sa navzájom neovplyvňujú.
- **Overenia:** `Assert.Equal`, `Assert.True`, `Assert.Null`, `Assert.Throws<T>`, `Record.Exception` a ďalšie.

## 3. NSubstitute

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


[Začíname s xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started)
