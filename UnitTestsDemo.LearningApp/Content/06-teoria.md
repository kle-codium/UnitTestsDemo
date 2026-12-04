# Oprava chyby test-first

Doteraz sme písali testy ku kódu, ktorý už existoval. V tejto lekcii otočíme poradie: **najprv test, potom kód.** Začneme tam, kde je to najjednoduchšie a najviac sa to oplatí: pri oprave chyby.

## 1. Prečo najprv test

Bežná oprava chyby vyzerá tak, že nájdeme podozrivý riadok, zmeníme ho a ručne vyskúšame, či to už funguje. Má to tri slabiny:

- **Nevieme, či sme opravili práve tú chybu.** Možno sme zmenili niečo iné a chyba sa len neprejavila.
- **Overenie je jednorazové.** O pol roka niekto riadok vráti späť a nikto si to nevšimne.
- **Chyba ukazuje na chýbajúci test.** Keby test existoval, chyba by sa do produkcie nedostala.

Test napísaný pred opravou rieši všetky tri: dokáže, že chybu reprodukujeme, overí opravu a zostane v projekte ako ochrana, aby sa chyba nevrátila.

## 2. Postup

1. **Nájdi relevantný kód.**
2. **Napíš test, ktorý chybu reprodukuje.** Opisuje správne správanie, teda to, čo má kód robiť, nie to, čo robí teraz.
3. **Spusti ho. Musí zlyhať, a z očakávaného dôvodu.** Prečítaj si hlásenie.
4. **Oprav kód** čo najmenšou zmenou.
5. **Spusti nový test**, musí prejsť. Potom spusti všetky ostatné.

Kroky 3 a 5 sa volajú **red** a **green**, podľa farby v Test Exploreri.

## 3. Príklad

Pravidlo z lekcií 2 až 5: pripomienka odchádza, keď je faktúra **viac ako** 14 dní po splatnosti. Prichádza tiket:

> Zákazník dostal pripomienku presne 14 dní po splatnosti. Má ju dostať až 15. deň.

V kóde je chyba v jednom znaku:

```csharp
public static bool NeedsReminder(Invoice invoice, DateTime today) =>
    invoice.DueDate <= today.AddDays(-14);   // má byť <
```

**Red.** Test opisuje situáciu z tiketu a správne správanie:

```csharp
[Fact]
public void NeedsReminder_Exactly14DaysOverdue_ReturnsFalse()
{
    var today = new DateTime(2026, 11, 15);
    var invoice = new Invoice(DueDate: new DateTime(2026, 11, 1), CustomerEmail: "a@b.sk");

    var result = ReminderRules.NeedsReminder(invoice, today);

    Assert.False(result);
}
```

Spustíme ho a test zlyhá:

```
NeedsReminder_Exactly14DaysOverdue_ReturnsFalse [FAIL]
  Assert.False() Failure
  Expected: False
  Actual:   True
```

Hlásenie sedí s tiketom: kód tvrdí, že pripomienka má odísť (`True`), hoci nemá. Reprodukovali sme presne tú chybu.

**Green.** Zmeníme `<=` na `<`. Test prejde. Spustíme všetky ostatné testy, aby sme overili, že oprava nič nerozbila.

## 4. Keď test prejde ešte pred opravou

Je to dôležitá informácia, nie chyba postupu. Znamená jedno z dvoch:

- **Test nereprodukuje skutočnú chybu.** Situácia v teste nie je tá z tiketu. Vráť sa k tiketu a zisti, čo je inak (iný dátum, iná mena, iné dáta).
- **Chyba nie je v našej logike.** Napríklad tiket „v pondelok neodišli žiadne pripomienky“ a pravidlo funguje správne. Príčina môže byť v SMTP serveri, v databáze alebo v nastavení. Taký problém unit test nezachytí, patrí integračnému testu alebo do logov (lekcia 0).

V oboch prípadoch je dobré, že sme to zistili **pred** zmenou kódu, a nie po nej.

## 5. Commity red a green

Ak test a opravu commitneš zvlášť, história ukazuje celý postup: najprv commit s testom, ktorý zlyhá (red), potom commit s opravou (green). Kto si zmenu prezerá, vidí, že test chybu naozaj zachytil.

Takto je spravené aj riešenie k zadaniu tejto lekcie.

## 6. Ďalší krok: TDD

Rovnaký postup sa dá použiť aj pri **novej funkcionalite**. Volá sa **test-driven development (TDD)** a opakuje sa v krátkom cykle:

1. **Red:** napíš test na jeden malý kúsok nového správania. Zlyhá (alebo sa ani neskompiluje, aj to je red).
2. **Green:** napíš najjednoduchší kód, pri ktorom test prejde.
3. **Refactor:** uprac kód aj test, testy musia zostať zelené.
4. Opakuj pre ďalší kúsok.

Napríklad nové pravidlo „faktúry do 10 EUR nepripomíname“: najprv test pre faktúru za 5 EUR po splatnosti, ktorá pripomienku nedostane, potom úprava `NeedsReminder`, potom test pre hranicu 10 EUR.

TDD robí zo skúsenosti lekcií 2 a 3 návyk: kód, ku ktorému test vzniká skôr, je testovateľný od začiatku. Na začiatok však stačí test-first pri chybách. Je to najmenšia zmena oproti tomu, ako pracujeme dnes, a prínos vidno hneď.

## Čo si odniesť

1. Pri chybe najprv test, potom oprava.
2. Test musí najprv zlyhať, a z dôvodu, ktorý opisuje tiket.
3. Ak test prejde pred opravou, chyba je inde, než si myslíme.
4. Oprava má byť čo najmenšia a na konci beží celá sada testov.
5. TDD je ten istý cyklus pri novom kóde: red, green, refactor.
