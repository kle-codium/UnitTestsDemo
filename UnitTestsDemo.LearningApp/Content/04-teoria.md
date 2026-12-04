# Testovacie dvojníky

> Teória k tejto lekcii sa pripravuje. Zatiaľ tu je prehľad NSubstitute.

## Balíky

| Balík | Čo robí |
|---|---|
| `NSubstitute` | knižnica na náhrady závislostí (mocky a stuby) |
| `NSubstitute.Analyzers.CSharp` | upozorní, keď sa NSubstitute použije nesprávne |
| `Microsoft.Extensions.TimeProvider.Testing` | `FakeTimeProvider`: hodiny, ktoré v teste nastavíme |

## NSubstitute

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

Pravidlá:

- Náhradu možno vytvoriť len pre **rozhrania a virtuálne členy**. Preto máme závislosti za rozhraniami.
- Ak existuje jednoduchá skutočná implementácia (napríklad `InMemoryOrderRepository`), je často lepšia ako mock.
- Veľa mockov v jednom teste je znamenie, že trieda robí príliš veľa vecí. `OrderServiceTests` potrebuje päť závislostí a upozorňuje na to komentárom.
- Test, ktorý overuje len volania metód a nie výsledok, testuje implementáciu, nie správanie (lekcia 5).
