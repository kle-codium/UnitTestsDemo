# Odpovede

Riešenie zodpovedá kódu vo vetve `lesson-03-solved`: výpočet v `Orders/PricingCalculator.cs`, interfaces v `Orders/Ports.cs`, ich implementácie v `Orders/Adapters.cs` a registrácia v `Program.cs`.

## Otázky na diskusiu

**Koľko interfaces vzniklo a sú všetky potrebné?** Štyri, plus `TimeProvider` z .NET:

| Interface | Čo skrýva | Prečo |
|---|---|---|
| `IExchangeRateProvider` | externé API s kurzami | sieť, kurz sa mení každý deň |
| `IOrderRepository` | úložisko objednávok | dnes slovník v pamäti, neskôr databáza |
| `IOrderLog` | zápis do `orders.log` | súbor na disku |
| `IOrderPublisher` | správa do Kafky | vedľajší účinok mimo aplikácie |

Každý z nich stojí na hranici so svetom, takže svoje miesto má. Dá sa však diskutovať:

- `IOrderRepository` má zatiaľ jedinú, veľmi jednoduchú implementáciu. Kvôli testom by nebol potrebný, význam dostane až s databázou.
- `IOrderLog` a `IOrderPublisher` robia podobnú vec (po vytvorení objednávky o nej dajú vedieť), dali by sa zlúčiť do jedného.

Cena: z jednej triedy vznikli štyri interfaces, štyri implementácie, statická trieda na výpočet a registrácie v `Program.cs`.

**Čo vieme otestovať jedným volaním bez mockov?** Celý výpočet ceny: `PricingCalculator.Calculate`. Dostane riadky, promo kód, dátum a kurz a vráti cenu. Všetky pravidlá (zľavy, promo, prepočet, zaokrúhlenie) overíme obyčajnými testami ako v lekcii 1, bez náhrad a bez infraštruktúry.

**Koľko závislostí má `OrderService` a čo to hovorí?** Päť. Biznis logiku v sebe už nemá, len skladá kroky: zisti čas a kurz, vypočítaj cenu, ulož, zapíš, pošli. Pre takúto „riadiacu“ triedu je to ešte prijateľné. Každá ďalšia závislosť je však signál, že trieda preberá ďalšiu zodpovednosť a treba ju rozdeliť. K tomu sa vrátime v lekcii 4.
