# Dobrý a zlý test

Test, ktorý prechádza, ešte nemusí byť užitočný. Môže prechádzať aj vtedy, keď je kód zlý, a vtedy dáva len falošný pocit istoty. Alebo môže zlyhávať pri každej neškodnej zmene, a vtedy ho prestaneme brať vážne.

V tejto lekcii sa naučíme test posúdiť. Príklady sú opäť na pripomienkach faktúr z lekcií 2 až 4.

## 1. Čo má dobrý test vedieť

1. **Zlyhať, keď je kód zlý.** Inak nás pred chybou nechráni.
2. **Nezlyhať, keď je kód dobrý.** Ani vtedy, keď kód vnútorne prerobíme, ale správanie zostane rovnaké. Inak je každý refaktoring boj s testami.
3. **Byť rýchly a dávať vždy rovnaký výsledok.** Test, ktorý občas zlyhá bez zmeny kódu, prestaneme púšťať.
4. **Dať sa ľahko prečítať.** Keď zlyhá, musíme rýchlo pochopiť, čo overuje.

(Podrobne to rozoberá Vladimir Khorikov v knihe *Unit Testing Principles, Practices, and Patterns*.)

Väčšina zlých testov porušuje prvý alebo druhý bod.

## 2. Test, ktorý nezlyhá, keď by mal

**Slabé overenie.** Test overí niečo, ale nie to podstatné:

```csharp
// Overí, že odišiel nejaký e-mail. Nie komu ani aký.
_mailer.ReceivedWithAnyArgs().Send(default!, default!);
```

Prejde, aj keby pripomienka odišla nesprávnemu zákazníkovi.

**Žiadne overenie.** Test zavolá metódu a skončí. Overuje len to, že nevznikla výnimka. Prejde pri akomkoľvek výsledku.

**Test, ktorý nemôže zlyhať.** Overuje niečo, čo platí vždy, napríklad typ výsledku, ktorý zaručuje už kompilátor:

```csharp
Assert.IsType<bool>(ReminderRules.NeedsReminder(invoice, today));
```

**Test kopíruje logiku z produkčného kódu.** Očakávanú hodnotu počíta tým istým vzorcom:

```csharp
var expected = invoice.DueDate < today.AddDays(-14);

Assert.Equal(expected, ReminderRules.NeedsReminder(invoice, today));
```

Ak je vzorec v kóde zlý (napríklad má byť 30 dní), test je zlý rovnako a prejde. Očakávaná hodnota má byť **konkrétna**: pre faktúru 15 dní po splatnosti `true`, pre 14 dní `false`.

## 3. Test, ktorý zlyhá, keď nemá

**Test overuje postup, nie výsledok.** Kontroluje, ktoré metódy sa zavolali, hoci to nie je to, čo kód má urobiť:

```csharp
_invoices.Received(1).GetUnpaid();
```

`_invoices` je stub, len vracia dáta (lekcia 4). Keď kód prerobíme, napríklad bude načítavať faktúry po dávkach, test zlyhá, hoci pripomienky odchádzajú správne.

**Test závisí od dátumu alebo prostredia.** Číta `DateTime.Now`, súbor, internet. Výsledok sa mení podľa toho, kedy a kde beží.

**Test obsahuje logiku.** `if`, `for` alebo výpočty v teste:

```csharp
if (DateTime.Today.Month == 12)
    Assert.True(result);
else
    Assert.False(result);
```

Pri každom spustení beží len jedna vetva, takže druhá sa nikdy neoverí. A logiku v teste už nič netestuje.

## 4. Čitateľnosť

- **Názov hovorí, čo sa overuje**, podľa vzoru `Metóda_Scenár_Očakávanie` (lekcia 1).
- **Jeden test, jedno správanie.** Keď zlyhá, vieme, ktoré pravidlo je porušené.
- **Konkrétne hodnoty**, nie vzorce ani náhodné dáta.
- **Krátky Arrange.** Opakované vytváranie dát patrí do pomocnej metódy, aby v teste zostalo len to, na čom pri ňom záleží.

## 5. Ako test overiť: pokaz kód

Najspoľahlivejší spôsob, ako zistiť, či test chráni, je **zámerne pokaziť kód** a pozrieť sa, či test zlyhá:

- zmeň hranicu (`<` na `<=`, 14 na 15),
- zmeň konštantu,
- vymaž riadok (napríklad poslanie e-mailu),
- vráť vždy rovnakú hodnotu.

Ak všetky testy zostanú zelené, chyba by prešla aj do produkcie. Po každom pokuse kód vráť.

Tento postup sa volá **mutačné testovanie** a existujú nástroje, ktoré ho robia automaticky (pre .NET napríklad Stryker.NET). Ručne nám zatiaľ stačí.

## 6. Pokrytie kódu nie je kvalita

Pokrytie (coverage) hovorí, ktoré riadky sa počas testov **vykonali**, nie či sa ich výsledok **overil**. Test bez jediného `Assert` môže mať 100 % pokrytie.

Pokrytie je užitočné na nájdenie kódu, ktorý žiadny test ani nespustí. Ako cieľ („musíme mať 80 %“) vedie k testom písaným kvôli číslu, nie kvôli ochrane.

## Čo si odniesť

1. Dobrý test zlyhá, keď je kód zlý, a nezlyhá, keď je dobrý.
2. Očakávaná hodnota je konkrétna, nie vypočítaná rovnako ako v kóde.
3. Overuj výsledok, nie postup. Stub neoverujeme volaním.
4. Žiadna logika, dátum ani prostredie v teste.
5. Či test chráni, zistíš tak, že pokazíš kód.
6. Pokrytie hovorí, čo sa spustilo, nie čo sa overilo.
