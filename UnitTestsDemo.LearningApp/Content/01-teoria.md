# Prvý unit test

Začíname najjednoduchším prípadom: **čistou funkciou**. Je to kód, ktorý dostane vstup a vráti výstup.
Nečíta čas, nevolá API, nezapisuje do databázy ani do súboru. Pri rovnakom vstupe vráti vždy rovnaký výsledok, a preto sa testuje najľahšie.

V našom projekte je taká funkcia `PricingCalculator.Calculate`. Dostane riadky objednávky, promo kód, dnešný dátum, kurz a vráti cenu:

```csharp
public static decimal Calculate(
    IReadOnlyCollection<OrderLine> lines, string? promoCode, DateOnly today, decimal exchangeRate = 1m)
```

Všimni si, že dátum aj kurz sú parametre. Funkcia si ich nezisťuje sama, a preto ich test vie nastaviť. Ako sa kód do takého tvaru dostane, ukážeme v lekciách 2 a 3.

## 1. Z čoho sa test skladá: Arrange, Act, Assert

Každý test má tri časti:

```csharp
[Fact]
public void Calculate_Subtotal500_Applies5PercentDiscount()
{
    // Arrange: priprav vstup
    OrderLine[] lines = [new("A-1", 500m, 1)];

    // Act: zavolaj testovanú metódu, raz
    var total = PricingCalculator.Calculate(lines, null, new DateOnly(2026, 12, 1));

    // Assert: over výsledok
    Assert.Equal(475m, total);
}
```

- **Arrange** pripraví všetko, čo test potrebuje: vstupné dáta, prípadne náhrady závislostí (tie prídu v lekcii 4).
- **Act** je jedno volanie testovanej metódy. Ak ich je viac, test pravdepodobne overuje viac vecí naraz.
- **Assert** overí výsledok. Očakávaná hodnota je **konkrétne číslo**, nie vzorec.
(Odkiaľ by sme získali očakavaný výsledok dynamicky? Z našej testovanej metódy nemôžme, lebo ju testujeme :))

Komentáre `// Arrange` a podobne nie sú povinné. Pri väčších testoch zlepšujú prehľadnosť.

## 2. Názov testu

Používame tvar `Metóda_Scenár_Očakávanie`:

```
Calculate_Subtotal500_Applies5PercentDiscount
Calculate_SummerPromoInDecember_GivesNoPromoDiscount
Calculate_UnknownPromoCode_GivesNoPromoDiscount
```

Keď test zlyhá, prvé, čo uvidíš, je jeho názov. Mal by povedať, čo je zle, bez čítania kódu testu.

## 3. `[Fact]` a `[Theory]`

**`[Fact]`** je test bez parametrov, jeden prípad.

**`[Theory]`** s **`[InlineData]`** je ten istý test pre viac vstupov. Hodí sa na test hraničných hodnôt:

```csharp
[Theory]
[InlineData(499.99, 499.99)]
[InlineData(500, 475)]
[InlineData(1000, 900)]
public void Calculate_Subtotal_AppliesVolumeDiscount(decimal subtotal, decimal expectedTotal)
{
    OrderLine[] lines = [new("A-1", subtotal, 1)];

    var total = PricingCalculator.Calculate(lines, null, new DateOnly(2026, 12, 1));

    Assert.Equal(expectedTotal, total);
}
```

Každý riadok `[InlineData]` sa v Test Exploreri zobrazí ako samostatný test, takže pri zlyhaní hneď vidíš, ktorý vstup to bol.

xUnit vytvorí **novú inštanciu testovacej triedy pre každý test**. Testy sa preto navzájom neovplyvňujú a nezáleží na poradí, v akom bežia.

## 4. Overenia

Najčastejšie:

| Overenie | Kedy |
|---|---|
| `Assert.Equal(expected, actual)` | výsledok má presnú hodnotu |
| `Assert.True(condition)` / `Assert.False` | výsledok je áno/nie |
| `Assert.Null(value)` / `Assert.NotNull` | hodnota chýba alebo existuje |
| `Assert.Throws<T>(() => ...)` | metóda má vyhodiť výnimku |

Pri `Assert.Equal` je poradie dôležité: najprv očakávaná hodnota, potom skutočná. Inak bude hlásenie o chybe zavádzajúce.

Jeden test overuje **jedno správanie**. Môže mať viac `Assert` riadkov, ak spolu opisujú ten istý výsledok, ale nie dve rôzne pravidlá.

## 5. Spúšťanie testov

Vo Visual Studiu otvor **Test Explorer** (menu Test > Test Explorer) a spusti všetky testy alebo len vybrané. Zelená znamená, že test prešiel, červená, že zlyhal. Pri zlyhaní ukáže očakávanú a skutočnú hodnotu.

Spúšťaj ich často. Kompulzívne. A hlavne pred commitom. Celá sada unit testov má zbehnúť za pár sekúnd.

## 6. Balíky

Testovací projekt používa tieto NuGet balíky:

| Balík | Čo robí |
|---|---|
| `xunit.v3` | testovací framework: `[Fact]`, `[Theory]`, `Assert` |
| `xunit.analyzers` | upozorní pri typických chybách v xUnit testoch |
| `xunit.runner.visualstudio` | adaptér, vďaka ktorému testy nájde a spustí Test Explorer |
| `Microsoft.NET.Test.Sdk` | testovací hostiteľ pre Visual Studio |
| `coverlet.collector` | zbieranie pokrytia kódu testami |

Viac v dokumentácii: [Začíname s xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started).

## Čo si odniesť

1. Test má tri časti: priprav, zavolaj, over.
2. Očakávaná hodnota je konkrétne číslo, nie vzorec.
3. Názov testu hovorí, čo sa pokazilo.
4. `[Theory]` je na viac vstupov toho istého pravidla, najmä na test hraničných hodnôt.
