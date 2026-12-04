# Prečo sa to nedá testovať

V lekcii 1 sme testovali čistú funkciu: všetko dostala ako parameter a všetko vrátila. Väčšina skutočného kódu taká nie je. Číta čas, volá API, zapisuje do databázy a posiela správy, a to všetko v jednej metóde.

V tejto lekcii sa naučíme takýto kód **rozpoznať** a pomenovať, čo presne bráni jeho testovaniu. Ako ho opraviť, ukážeme v lekcii 3.

## 1. Čo test potrebuje

Aby bol test spoľahlivý, musí:

- **ovládať všetko, čo ovplyvňuje výsledok** (vstupy),
- **vidieť všetko, čo kód urobí** (výstupy).

Pri čistej funkcii je to jednoduché: vstupy sú parametre, výstup je návratová hodnota. Problém nastane, keď kód niečo berie alebo robí mimo parametrov a návratovej hodnoty.

## 2. Príklad: pripomienky nezaplatených faktúr

Pravidlo je jednoduché: **zákazník, ktorého faktúra je viac ako 14 dní po splatnosti, dostane pripomienku e-mailom.**

```csharp
public class InvoiceReminder
{
    public void SendReminders()
    {
        // databáza
        var invoices = new InvoiceRepository().GetUnpaid();

        foreach (var invoice in invoices)
        {
            // aktuálny dátum
            if (invoice.DueDate < DateTime.Today.AddDays(-14))
            {
                // e-mail
                new SmtpMailer().Send(invoice.CustomerEmail, "Pripomienka");
                // súbor
                File.AppendAllText("reminders.log", $"{invoice.Id}\n");
            }
        }
    }
}
```

Biznis logika je jediný riadok: podmienka s 14 dňami. Všetko ostatné je prepojenie na vonkajší svet.

Skús si predstaviť test „faktúra 15 dní po splatnosti dostane pripomienku“. Potreboval by:

- databázu s presne takou faktúrou,
- dnešný dátum, ktorý nevieme nastaviť,
- SMTP server, a po teste zistiť, či e-mail naozaj odišiel (a komu),
- zapisovateľný disk, a po teste upratať súbor.

To už nie je unit test. A pravidlo s 14 dňami, ktoré nás zaujíma najviac, sa v ňom stráca.

## 3. Skryté vstupy

Hodnoty, ktoré metóda použije, ale nedostane ako parameter. Test ich nevie nastaviť, a preto nevie zaručiť výsledok.

| Skrytý vstup | Príklad | Čo spôsobí v teste |
|---|---|---|
| aktuálny čas | `DateTime.Now`, `DateTime.Today` | výsledok závisí od dňa, keď test beží |
| externé API | `HttpClient` | test potrebuje internet a výsledok závisí od cudzej služby |
| databáza | `new InvoiceRepository()` | test potrebuje databázu s konkrétnymi dátami |
| súbory, konfigurácia | `File.ReadAllText`, nastavenia | test závisí od prostredia, kde beží |
| náhoda | `Random`, `Guid.NewGuid()` | výsledok sa pri každom spustení líši |

## 4. Skryté výstupy (vedľajšie účinky)

Veci, ktoré metóda urobí, ale nevráti. Test ich nevidí, takže ich nevie overiť. A navyše sa **naozaj stanú**: pri každom spustení testu vznikne súbor, odíde e-mail alebo správa do Kafky.

- zápis do súboru,
- uloženie do databázy,
- poslanie e-mailu alebo správy,
- výpis do konzoly.

## 5. Čo si metóda vytvorí sama, to test nevymení

`new SmtpMailer()`, `new InvoiceRepository()` aj statické volania ako `File.AppendAllText` sú priamo v kóde metódy. Test nemá ako povedať „namiesto skutočného e-mailu použi niečo, čo len zaznamená, že sa mal poslať“. Závislosť je napevno zapojená.

Toto je spoločná príčina skrytých vstupov aj výstupov: metóda si svet okolo seba **berie sama**, namiesto toho, aby ho dostala zvonku.

## 6. Nie je to len problém testov

Rovnaké vlastnosti robia kód ťažko pochopiteľným a meniteľným:

- pravidlo s 14 dňami nevidno na prvý pohľad, je ukryté medzi databázou a e-mailom,
- nedá sa použiť inde (napríklad zobraziť v aplikácii, ktoré faktúry sú po termíne) bez toho, aby sa poslali e-maily,
- každá zmena pravidla znamená zasahovať do metódy, ktorá posiela e-maily.

Preto platí: **kód, ktorý sa ťažko testuje, je zvyčajne aj zle navrhnutý.** Test je len prvý, kto si to všimne.

## 7. Kam smerujeme

Ak by pravidlo dostalo všetko ako vstup, bola by z neho čistá funkcia ako v lekcii 1:

```csharp
public static bool NeedsReminder(Invoice invoice, DateTime today) =>
    invoice.DueDate < today.AddDays(-14);
```

Takú funkciu otestujeme jedným riadkom, bez databázy, servera aj čakania na správny dátum. Ako sa k takému tvaru dostať pri `OrderService`, je náplň lekcie 3.

## Čo si odniesť

1. Test musí ovládať všetko, čo ovplyvňuje výsledok, a vidieť všetko, čo kód urobí.
2. **Skryté vstupy:** čas, API, databáza, súbory, náhoda.
3. **Skryté výstupy:** súbor, databáza, e-mail, správa. Pri teste sa naozaj stanú.
4. Čo si metóda vytvorí sama (`new`, statické volania), test nevymení.
5. Ťažko testovateľný kód je zvyčajne aj ťažko pochopiteľný.
