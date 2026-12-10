# Odpovede

Testy sú v `UnitTestsDemo/OrderServiceTests.cs` v riešení na stiahnutie.

## Čo si všimni

- **Ktoré testy prejdú?** Test v EUR prejde vždy. Test v USD prejde, len ak je dostupný internet a kurz sa nezmení medzi volaním z testu a z kódu. Test so `SUMMER` prejde len v júni až auguste. O pol roka zlyhá, hoci sa v kóde nič nezmenilo.
- **`orders.log`:** po každom spustení pribudne v pracovnom adresári testov (vo Visual Studiu `UnitTestsDemo/bin/Debug/net10.0/`) nový riadok. Testy menia svet okolo seba a súbor rastie donekonečna.
- **Konzola:** pri každej objednávke sa vypíše `[Kafka:order-placed] {...}` s objednávkou v JSON. V skutočnom systéme by test poslal správu do skutočnej Kafky a iné systémy by ju spracovali.
- **Bez internetu:** test v USD zlyhá s `HttpRequestException`. Zlyhá kvôli sieti, nie kvôli chybe v kóde.
- **Vieš ovplyvniť kurz a dátum?** Nie. `OrderService` si kurz stiahne sám cez `new HttpClient()` a dátum si zoberie z `DateTime.Now`. Test ich nijako nezmení, nanajvýš by sme museli prestaviť hodiny počítača alebo vypnúť sieť.

Kurz v teste nevieme nastaviť, preto si ho test v USD musí stiahnuť z toho istého API a očakávanú cenu vypočítať sám. Test tak kopíruje kód, ktorý má overovať.

## Otázky na diskusiu

**Sú to unit testy?** Nie. Unit test je rýchly, izolovaný a pri každom spustení dá rovnaký výsledok. Tieto testy:

- idú cez sieť na externé API,
- zapisujú do súboru,
- posielajú správu (tu do konzoly, v skutočnosti do Kafky),
- závisia od aktuálneho dátumu.

Výsledok teda závisí od dňa, siete a stavu disku, nie len od kódu.

**Čo by sme museli vedieť ovládať zvonku?** Dva vstupy: **dnešný dátum** a **kurz**. Okrem toho by sme chceli, aby test nezapisoval do súboru a neposielal správy, alebo aby sme vedeli overiť, že sa zapísalo a poslalo to správne. Presne to rieši lekcia 3.

**Čo je biznis logika a čo prepojenie na svet?**

| Biznis logika | Prepojenie na vonkajší svet |
|---|---|
| súčet riadkov | `DateTime.Now` |
| zľava 5 % a 10 % podľa sumy | stiahnutie kurzu cez `HttpClient` |
| promo kód `SUMMER` v lete | uloženie objednávky do slovníka |
| prepočet kurzom | zápis do `orders.log` |
| zaokrúhlenie | správa do Kafky |

Logika zaberá pár riadkov uprostred metódy. Zvyšok je infraštruktúra, ktorá logiku obaľuje a robí ju netestovateľnou.
