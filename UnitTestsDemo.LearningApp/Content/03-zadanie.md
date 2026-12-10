# Zadanie: sprav kód testovateľným

Cieľ: oddeliť biznis logiku od vonkajšieho sveta tak, aby sa dala testovať rýchlo a bez infraštruktúry. Správanie API sa nemá zmeniť.

Najprv sa pokús sám, potom porovnaj s riešením na stiahnutie.

## Kroky

1. **Vytiahni čistú logiku.** Vytvor metódu (napríklad `PricingCalculator.Calculate`), ktorá dostane riadky objednávky, promo kód, dnešný dátum a kurz a vráti cenu. Nesmie volať `DateTime.Now`, `HttpClient`, súbor ani Kafku.
2. **Dátum a kurz daj ako parametre.** Kto ich zistí (hodiny, externé API), rozhoduje volajúci, nie výpočet.
3. **Skry vonkajší svet za interfaces.** Pre kurz, uloženie objednávky, log do súboru a správu do Kafky vytvor malé interfaces a ich implementácie. `OrderService` ich dostane v konštruktore.
4. **Čas.** Použi `TimeProvider` (je súčasťou .NET), nevymýšľaj vlastný interface.
5. **Zaregistruj závislosti** v `Program.cs`.
6. **Over, že sa správanie nezmenilo.** Spusti API a pošli požiadavky zo súboru `UnitTestsDemo.API.http`. Výsledky majú byť rovnaké ako pred refaktoringom.

## Otázky na diskusiu

- Koľko interfaces vzniklo a sú všetky potrebné? Testovateľnosť má cenu: viac tried a interfaces.
- Ktorú časť teraz vieme otestovať jedným volaním bez mockov?
- Koľko závislostí má `OrderService` a čo to hovorí o jeho zodpovednostiach?

