# Úvod: druhy testov a prečo samotné unit testy nestačia

1. **Unit testy samy o sebe toho veľa nepovedia.** Sú jedna vrstva dôvery z viacerých, nie riešenie všetkého.
2. **Unit test je iný ako integračný test.** Nezávisí od vonkajšieho sveta, a preto dá pri rovnakom vstupe vždy rovnaký výsledok.

Všetko nižšie ukazujeme na rovnakej funkcii: vytvorenie objednávky (`POST /orders`).

## 1. Aké druhy testov existujú

| Druh | Čo overuje | Čo je v ňom skutočné | Rýchlosť |
|---|---|---|---|
| **Unit test** | malý celok našej logiky (trieda, metóda) | nič z vonkajšieho sveta | milisekundy |
| **Integračný test** | že časti fungujú spolu: naša logika so skutočným API, databázou, súbormi, nastavením | skutočné závislosti | sekundy, závisí od okolia |
| **End-to-end test** | celý systém tak, ako ho používa používateľ (UI alebo verejné API v nasadenom prostredí) | všetko | pomalé |
| **Manuálne testovanie** | človek aplikáciu vyskúša | všetko | pomalé, ťažko opakovateľné |

(Existujú aj ďalšie druhy, napríklad záťažové alebo bezpečnostné testy. Tu nás zaujímajú tieto.)

Vrstvy sa často kreslia ako pyramída. Hovorí, koľko ktorých testov typicky chceme, nie že spodná vrstva stačí:

```
          /\
         /  \      end-to-end: celý systém, málo testov
        /----\
       /      \    integračné: časti spolu so skutočnými závislosťami
      /--------\
     /          \  unit: naša logika izolovane, veľa rýchlych testov
    /------------\
```

### Čo unit testy nepovedia

Unit testy hovoria len to, že **naša logika** pri danom vstupe vráti správny výsledok. Nepovedia:

- že API vráti správny stavový kód a tvar JSON,
- že všetko je správne zaregistrované a zapojené,
- že externé API s kurzami stále vracia dáta v tvare, aký čakáme,
- že databáza, procedúra alebo súbor fungujú tak, ako predpokladáme,
- že všetky časti spolu naozaj fungujú.

Príklad z nášho projektu: ak by externé API premenovalo pole `rates`, všetky unit testy `PricingCalculator` by naďalej prechádzali, ale `POST /orders` v mene USD by vracal chybu 500.

**Preto sú unit testy len jedna vrstva. Nenahrádzajú ostatné.**

## 2. Čo je unit test

Unit test overuje správanie malého celku kódu (metódy alebo triedy) bez vonkajších závislostí: databázy, API, času, súborov či Kafky. Ak test takú závislosť používa, je to už integračný test.

Dobrý unit test má tieto vlastnosti:

- je to automatizovaný kus kódu, ktorý zavolá testovanú metódu a potom overí predpoklady o logickom správaní tej metódy alebo triedy,
- je napísaný pomocou frameworku na unit testy (u nás xUnit),
- dá sa ľahko napísať,
- beží rýchlo,
- môže ho opakovane spúšťať ktokoľvek z vývojového tímu.

Posledná vlastnosť je dôvod, prečo musí byť unit test izolovaný od vonkajšieho sveta. Test, ktorý potrebuje internet, konkrétnu databázu alebo je závislý od času, nemôže ktokoľvek spustiť kedykoľvek s rovnakým výsledkom. K tomu sa vrátime nižšie, pri porovnaní s integračným testom.

## 3. Integračný test cez API: volanie z Postmana

Takto by sme to vyskúšali ručne. Pošleme požiadavku na bežiace API a pozrieme sa na odpoveď.

```
 Postman --POST /orders--> API --> OrderService --+--> externé API s kurzami
    ^                                  |          +--> databáza
    |                                  |          +--> súbor orders.log
    +------ 201 Created <--------------+          +--> Kafka
```

Požiadavka a odpoveď:

```
POST /orders
{ "lines": [ { "sku": "A-1", "unitPrice": 120, "quantity": 5 } ] }

201 Created
{ "id": "...", "currency": "EUR", "total": 570.00, "createdAt": "..." }
```

Overili sme, že spolu funguje všetko: smerovanie, JSON, zapojenie závislostí, výpočet, uloženie aj správa. To je sila integračného testu.

Slabina: urobil to človek, raz, a nezopakuje sa to samo.

## 4. Ten istý test napísaný v C#

Vytvoríme inštanciu služby, ktorú volá endpoint, zavoláme ju **so všetkými skutočnými závislosťami** a skontrolujeme výstup. Teraz je test automatický:

```csharp
[Fact]
public async Task PlaceOrder_EurOrder_ReturnsDiscountedTotal()
{
    var service = new OrderService();   // skutočné závislosti

    var order = await service.PlaceOrder(
        new PlaceOrderRequest([new OrderLine("A-1", 120, 5)]));

    Assert.Equal(570m, order.Total);
}
```

Je to integračný test. Pri každom spustení sa deje toto:

- číta sa skutočný čas (`DateTime.Now`),
- zapisuje sa skutočný súbor `orders.log`,
- vypíše sa správa, ktorá by išla do Kafky,
- pri inej mene ako EUR sa volá skutočné externé API s kurzami.

Test funguje a prejde, ale nie je izolovaný. Presne tento test si vyskúšaš v cvičení 1 vo vetve `start`. (Vo vetvách `after-refactor` a `solution` už `OrderService` vyžaduje závislosti v konštruktore, takže tam `new OrderService()` nejde.)

## 5. Integračný test vs. unit test

### Prečo môže integračný test zlyhať

Nielen preto, že sa zmenila naša logika:

| Príčina | Príklad | Chyba v našom kóde? |
|---|---|---|
| Tretia strana je pomalá alebo nedostupná | externé API s kurzami neodpovie včas (timeout) | nie |
| Tretia strana zmení odpoveď | zmení sa tvar JSON | nie |
| Databáza je pomalá alebo má iné dáta | čítanie trvá dlho, v tabuľke je iný záznam | nie |
| Zmení sa čas | promo `SUMMER` dá v júli iný výsledok ako v decembri | nie |
| Prostredie | nedá sa zapísať súbor, nie je internet | nie |
| Zmení sa naša logika | niekto prepíše pravidlo zľavy | **áno** |

Keď taký test zlyhá, nevieme hneď, kto je na vine. Test, ktorý občas zlyhá bez zmeny kódu, prestaneme brať vážne.

### Unit test: izolovaný od skutočného sveta

Unit test zavolá len našu logiku a **všetko, čo by prišlo zvonku, dostane ako vstup**. Dátum aj kurz posielame ako parametre:

```csharp
[Fact]
public void Calculate_SummerPromoInJuly_AppliesExtraDiscount()
{
    var lines = new[] { new OrderLine("A-1", 100, 1) };

    var total = PricingCalculator.Calculate(lines, "SUMMER", new DateOnly(2026, 7, 15));

    Assert.Equal(90m, total);
}
```

```
 test --> PricingCalculator.Calculate( riadky, promo, DÁTUM, KURZ ) --> cena

          žiadne API, databáza, súbor ani hodiny
```

Pri **rovnakom vstupe vráti vždy rovnaký výsledok**, bez ohľadu na to, kedy, kde a koľkokrát sa spustí. Beží bez internetu a za milisekundy. Keď zlyhá, zmenila sa naša logika (alebo test), takže vieme hneď, kde hľadať.

To platí vďaka izolácii. Test, ktorý číta `DateTime.Now`, už unit test nie je: je to integračný test, ktorý sa tak len tvári.

### Porovnanie

| | Unit test | Integračný test |
|---|---|---|
| Vonkajší svet | izolovaný, nič skutočné | skutočné závislosti |
| Rovnaký vstup | vždy rovnaký výsledok | výsledok môže závisieť od okolia |
| Rýchlosť | milisekundy | sekundy a viac |
| Zlyhá, keď | zmenila sa naša logika | zmenila sa logika **alebo** okolie |
| Povie nám | naša logika je správna | časti spolu fungujú |

Jeden druhý nenahrádza. Unit test nehovorí nič o zapojení, integračný test nehovorí presne, kde je chyba.

## Čo si z úvodu odniesť

1. **Unit testy samy o sebe veľa nepovedia.** Sú jedna vrstva dôvery, nie záruka, že všetko funguje.
2. **Unit test je iný ako integračný test.** Izolácia od vonkajšieho sveta mu dáva rovnaký výsledok pri rovnakom vstupe, rýchlosť a presnú lokalizáciu chyby. Za to platíme tým, že o zapojení nevie nič.
