# Odpovede

Testy sú v `UnitTestsDemo/OrderServiceTests.cs` v riešení na stiahnutie.

## 1. Výber náhrad

| Závislosť | Vstup alebo výstup? | Náhrada |
|---|---|---|
| `IExchangeRateProvider` | vstup | **stub**: `GetRate("USD").Returns(2m)` |
| `IOrderRepository` | oboje: `Add` je výstup, `Get` vstup | **skutočná implementácia** `InMemoryOrderRepository` |
| `IOrderLog` | výstup | **mock**: `Received(1).Append(order)` |
| `IOrderPublisher` | výstup | **mock**: `Received(1).Publish(order)` |
| `TimeProvider` | vstup | **stub**: `FakeTimeProvider` s pevným dátumom |

Repozitár v pamäti je taký jednoduchý, že ho netreba nahrádzať. Test potom overí to, na čom naozaj záleží: objednávku, ktorú `OrderService` uloží, vieme cez `Get` aj načítať. Mock by vrátil len to, čo by sme mu povedali.

## 3. Pokazený kód

| Zmena | Ktorý test zlyhá |
|---|---|
| vymazaný `log.Append(order)` | test zápisu a správy |
| vždy kurz 1 | test v USD: cena je 475 namiesto 950 |
| `DateTime.Now` namiesto `TimeProvider` | test so `SUMMER`, ale len mimo leta |

**Prečo sa tretia zmena prejaví len mimo leta?** Test nastaví v `FakeTimeProvider` júl. Po zmene kód ten dátum ignoruje a použije skutočný. V decembri promo neplatí, cena je 100 a test zlyhá. V júni až auguste promo platí aj podľa skutočného dátumu, cena je náhodou správna 90 a test prejde. Chyba sa teda skryje presne vtedy, keď sa skutočný dátum zhoduje s nastaveným.

## Otázky na diskusiu

**Ktoré závislosti si overoval volaním a prečo?** Log a publisher. Zápis a správa sú výstupy, ktoré zvonku inak nevidno, takže volanie je samo výsledkom.

Hraničný prípad je kurz v EUR teste: overujeme, že sa **nezavolal** (`DidNotReceive`). Kurz je vstup a vstupy bežne neoverujeme. Tu to má zmysel, lebo volanie externého API niečo stojí (sieť, výpadky, prípadne poplatky) a to, že sa pri EUR vôbec nevolá, je požadované správanie. Keby na tom nezáležalo, toto overenie by sme vynechali.

**Použil si skutočnú implementáciu?** Repozitár v pamäti. Test vďaka nemu overí výsledok (objednávka sa dá načítať), nie postup (že sa zavolalo `Add`). Pri refaktoringu repozitára sa test nerozbije, kým sa repozitár správa rovnako.

**Päť závislostí na jednu metódu: je to veľa?** Na hranici. `OrderService` len skladá kroky, takže to ešte ide. Keby pribudli ďalšie (napríklad notifikácia zákazníkovi, sklad), treba triedu rozdeliť. Kroky „po vytvorení objednávky“ (log, správa, notifikácia) sa dajú presunúť do samostatnej triedy alebo spojiť pod jeden interface, ktorý dá ostatným vedieť, že objednávka vznikla.

**Ktorý test by sa rozbil pri vnútornom prerobení?**

- Testy, ktoré overujú cenu a načítanie objednávky, prežijú, kým sa správanie nezmení.
- Test zápisu a správy prežije tiež. Overuje volania, ale tie sú samy výsledkom: ak by zmizli, správanie sa zmenilo.
- Najbližšie k implementácii je `DidNotReceive` pri kurze. Keby sme kód prerobili tak, že sa kurz pýta vždy a pri EUR ho len ignoruje, cena by bola rovnaká, ale test by zlyhal.
- Zmena konštruktora (iné závislosti) rozbije všetky testy. Preto sa `OrderService` vytvára na jednom mieste, v konštruktore testovacej triedy, a oprava je tiež na jednom mieste.
