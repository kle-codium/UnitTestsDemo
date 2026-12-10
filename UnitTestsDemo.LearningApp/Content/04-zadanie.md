# Zadanie: otestuj OrderService s testovacími náhradami

Cieľ: otestovať triedu, ktorá potrebuje závislosti, a pri každej závislosti sa rozhodnúť, aká náhrada je správna.

V kóde zadania je `OrderService` už refaktorovaný (ako po lekcii 3). Výpočet ceny je v `PricingCalculator`, vonkajší svet za interfaces v `Ports.cs` a ich implementácie v `Adapters.cs`. `OrderService` dostane v konštruktore päť závislostí:

```csharp
public class OrderService(
    IExchangeRateProvider rates,
    IOrderRepository orders,
    IOrderLog log,
    IOrderPublisher publisher,
    TimeProvider time)
```

## 1. Rozhodni sa, skôr než začneš písať

Pre každú závislosť si odpovedz: je to pre `PlaceOrder` vstup, výstup, alebo oboje? Podľa toho vyber stub, mock, alebo skutočnú implementáciu.

| Závislosť | Vstup alebo výstup? | Náhrada |
|---|---|---|
| `IExchangeRateProvider` | | |
| `IOrderRepository` | | |
| `IOrderLog` | | |
| `IOrderPublisher` | | |
| `TimeProvider` | | |

Tip: v `Adapters.cs` sa pozri, či niektorá skutočná implementácia nie je dosť jednoduchá na to, aby sa dala použiť priamo.

## 2. Napíš testy

Vytvor súbor `UnitTestsDemo/OrderServiceTests.cs`. Závislosti a `OrderService` vytvor v poliach a konštruktore testovacej triedy, ako v teórii.

Scenáre:

1. **Objednávka v EUR:** jeden riadok za 500 EUR. Cena je 475, objednávka sa dá načítať cez `Get` a kurz sa vôbec nepýta.
2. **Objednávka v USD:** jeden riadok za 500 EUR, kurz USD je 2. Cena je 950 a mena `USD`.
3. **Promo kód `SUMMER` v júli:** jeden riadok za 100 EUR. Cena je 90. Dátum nastav cez `FakeTimeProvider`.
4. **Zápis a správa:** po vytvorení objednávky sa práve táto objednávka zapíše do logu a pošle ako správa.

Hranice zliav a promo kódu tu netestuj. Tie patria testom `PricingCalculator` z lekcie 1. Tu overujeme, že `OrderService` správne zapojí kroky.

## 3. Over svoje testy

V `OrderService` postupne zámerne pokaz:

- vymaž riadok `log.Append(order)`,
- pošli do výpočtu vždy kurz 1,
- použi `DateTime.Now` namiesto času z `TimeProvider`.

Pri každej zmene by mal zlyhať aspoň jeden test. Potom kód vráť. (Tretia zmena sa prejaví, len keď práve nie je jún až august. Prečo?)

## Otázky na diskusiu

- Ktoré závislosti si overoval volaním (`Received`) a prečo práve tie?
- Použil si niekde skutočnú implementáciu namiesto mocku? Čo to testu dalo?
- Päť závislostí na jednu metódu: je to veľa? Čo by sa s triedou malo stať, keby pribudli ďalšie?
- Ktorý z tvojich testov by sa rozbil, keby sme `OrderService` vnútorne prerobili, ale správanie by zostalo rovnaké?
