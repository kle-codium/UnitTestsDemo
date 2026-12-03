# Cvičenie 1: Skús to otestovať (vetva `start`)

Cieľ: na vlastnej koži zistiť, prečo sa súčasný kód nedá spoľahlivo unit testovať. Nič zatiaľ nemeníme.

## Zadanie

V testovacom projekte `UnitTestsDemo` napíš testy pre `OrderService.PlaceOrder`
(`UnitTestsDemo.API/Orders/OrderService.cs`). Stačia tri:

1. **Objednávka v EUR:** jeden riadok za 500 EUR. Očakávaná cena je 475 (zľava 5 %).
2. **Objednávka v USD:** jeden riadok za 500 EUR. Očakávaná cena je 475 × aktuálny kurz.
3. **Promo kód `SUMMER`:** jeden riadok za 100 EUR. Očakávaná cena je 90.

Použi `new OrderService()` a zavolaj `PlaceOrder`. Spusti testy.

## Čo si všimni

- Ktoré testy prejdú? Prejde tretí aj v inom mesiaci ako jún až august? Čo by sa stalo, keby si ho spustil o pol roka?
- Čo sa objavilo v pracovnom adresári po spustení testov? (Hľadaj `orders.log`.)
- Čo sa vypísalo do konzoly?
- Čo by sa stalo, keby si testy spustil bez internetu?
- Vieš v teste ovplyvniť, aký kurz použije druhý test a aký dátum tretí?

## Otázky na diskusiu

- Sú to unit testy? Podľa čoho to poznáš?
- Čo by sme museli vedieť ovládať zvonku, aby sa testy dali napísať spoľahlivo?
- Ktorá časť metódy je skutočná biznis logika a ktorá je len prepojenie na vonkajší svet?

Pokračuj cvičením 2.
