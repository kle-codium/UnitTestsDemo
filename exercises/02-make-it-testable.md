# Cvičenie 2: Sprav kód testovateľným (vetva `start`)

Cieľ: oddeliť biznis logiku od vonkajšieho sveta tak, aby sa dala testovať rýchlo a bez infraštruktúry. Správanie API sa nemá zmeniť.

Hotové riešenie je vo vetve `after-refactor`. Najprv sa pokús sám, potom porovnaj.

## Kroky

1. **Vytiahni čistú logiku.** Vytvor metódu (napríklad `PricingCalculator.Calculate`), ktorá dostane riadky objednávky, promo kód, dnešný dátum a kurz a vráti cenu. Nesmie volať `DateTime.Now`, `HttpClient`, súbor ani Kafku.
2. **Dátum a kurz daj ako parametre.** Kto ich zistí (hodiny, externé API), rozhoduje volajúci, nie výpočet.
3. **Skry vonkajší svet za rozhrania.** Pre kurz, uloženie objednávky, log do súboru a správu do Kafky vytvor malé rozhrania a ich implementácie. `OrderService` ich dostane v konštruktore.
4. **Čas.** Použi `TimeProvider` (je súčasťou .NET), nevymýšľaj vlastné rozhranie.
5. **Zaregistruj závislosti** v `Program.cs`.
6. **Over, že sa správanie nezmenilo.** Spusti API a pošli požiadavky zo súboru `UnitTestsDemo.API.http`. Výsledky majú byť rovnaké ako pred refaktoringom.

## Otázky na diskusiu

- Koľko rozhraní vzniklo a sú všetky potrebné? Testovateľnosť má cenu: viac tried a rozhraní.
- Ktorú časť teraz vieme otestovať jedným volaním bez mockov?
- Koľko závislostí má `OrderService` a čo to hovorí o jeho zodpovednostiach?

Pokračuj vo vetve `after-refactor` cvičením 3.
