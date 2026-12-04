# Testovateľný návrh

V lekcii 2 sme pomenovali, čo bráni testovaniu: skryté vstupy, skryté výstupy a závislosti, ktoré si metóda vytvorí sama. V tejto lekcii ukážeme tri postupy, ktoré to riešia, a aj to, čo stoja.

Pokračujeme na príklade s pripomienkami faktúr. Pravidlo sa nemení: **faktúra viac ako 14 dní po splatnosti dostane pripomienku.**

## 1. Vytiahni pravidlo do čistej funkcie

Najväčší zisk za najmenšiu cenu. Pravidlo dostane všetko ako vstup a vráti výsledok:

```csharp
public static class ReminderRules
{
    public static bool NeedsReminder(Invoice invoice, DateTime today) =>
        invoice.DueDate < today.AddDays(-14);
}
```

Teraz ho otestujeme presne tak, ako v lekcii 1, bez databázy, e-mailu aj čakania na správny dátum:

```csharp
[Theory]
[InlineData(14, false)]
[InlineData(15, true)]
public void NeedsReminder_DaysOverdue_RemindsOnlyAfter14Days(int daysOverdue, bool expected)
{
    var today = new DateTime(2026, 12, 1);
    var invoice = new Invoice(DueDate: today.AddDays(-daysOverdue), CustomerEmail: "a@b.sk");

    Assert.Equal(expected, ReminderRules.NeedsReminder(invoice, today));
}
```

Často stačí len tento krok. Ak je v metóde jedno dôležité pravidlo, jeho vytiahnutie pokryje to, na čom záleží najviac.

## 2. Skryté vstupy daj ako parametre

Dátum vo funkcii vyššie je parameter. Funkcia sa nestará, odkiaľ sa vezme. To rozhodne **volajúci**: v produkcii sú to hodiny, v teste pevný dátum.

To isté platí pre kurz, konfiguráciu alebo čokoľvek, čo by si funkcia inak zisťovala sama. Čím viac vecí funkcia dostane, tým viac ich test vie nastaviť.

## 3. Vonkajší svet za rozhranie, odovzdaný v konštruktore

Databáza, e-mail a súbor nezmiznú, niekto ich musí zavolať. Namiesto `new SmtpMailer()` vo vnútri metódy ich trieda **dostane zvonku**, cez rozhranie:

```csharp
public interface IInvoiceRepository { IReadOnlyList<Invoice> GetUnpaid(); }
public interface IMailer { void Send(string to, string subject); }
public interface IReminderLog { void Append(Invoice invoice); }

public class InvoiceReminder(IInvoiceRepository invoices, IMailer mailer, IReminderLog log, TimeProvider time)
{
    public void SendReminders()
    {
        var today = time.GetLocalNow().Date;

        foreach (var invoice in invoices.GetUnpaid())
        {
            if (ReminderRules.NeedsReminder(invoice, today))
            {
                mailer.Send(invoice.CustomerEmail, "Pripomienka");
                log.Append(invoice);
            }
        }
    }
}
```

Skutočné implementácie (`SqlInvoiceRepository`, `SmtpMailer`, `FileReminderLog`) sa zaregistrujú raz, v `Program.cs`, a .NET ich do konštruktora doplní sám:

```csharp
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IInvoiceRepository, SqlInvoiceRepository>();
builder.Services.AddSingleton<IMailer, SmtpMailer>();
builder.Services.AddSingleton<IReminderLog, FileReminderLog>();
```

V teste namiesto nich odovzdáme náhrady, ktoré si zapamätajú, čo sa s nimi stalo. Ako na to, je lekcia 4.

Rozhrania na hranici so svetom sa často volajú **porty** a ich implementácie **adaptéry**. V našom projekte sú preto v súboroch `Ports.cs` a `Adapters.cs`.

## 4. Čas: `TimeProvider`

Na čas nevytváraj vlastné rozhranie. .NET má od verzie 8 triedu `TimeProvider`:

- v produkcii `TimeProvider.System` (skutočné hodiny),
- v teste `FakeTimeProvider` z balíka `Microsoft.Extensions.TimeProvider.Testing`, ktorému nastavíme ľubovoľný čas.

## 5. Výsledný tvar

```
   databáza   e-mail   súbor   hodiny        <- adaptéry: integračné testy
        \       |        |       /
         \      |        |      /
          InvoiceReminder                     <- zloží kroky: pár testov s náhradami
                |
          ReminderRules.NeedsReminder         <- pravidlo: veľa rýchlych unit testov
```

Pravidlá sú v strede a nevedia nič o svete. Trieda nad nimi len skladá kroky: načítaj, rozhodni, pošli, zapíš. Svet je na okraji, za rozhraniami.

Každá vrstva sa testuje inak, a to zodpovedá pyramíde z lekcie 0.

## 6. Čo to stojí

Testovateľnosť nie je zadarmo:

- **Viac typov a súborov.** Z jednej metódy vznikla funkcia, trieda, tri rozhrania a tri implementácie.
- **Rozhranie s jedinou implementáciou** existuje hlavne kvôli testom. Na hranici so svetom (databáza, API, súbor, správy, čas) sa to oplatí. Pre čistú logiku nie: tú testujeme priamo, bez rozhrania.
- **Refaktoring existujúceho kódu je riskantný.** Meníme štruktúru, nie správanie, a musíme si to overiť. Ideálne integračným testom pred zmenou a po nej, aspoň ručne cez API.
- **Veľa závislostí v konštruktore je varovanie.** `InvoiceReminder` má štyri. Ak by ich mal desať, robí pravdepodobne príliš veľa vecí a mal by sa rozdeliť.

## Čo si odniesť

1. Najprv vytiahni pravidlá do čistých funkcií. Často to stačí.
2. Čo by si funkcia zisťovala sama, daj jej ako parameter.
3. Vonkajší svet patrí za rozhranie a trieda ho dostane v konštruktore, nie cez `new`.
4. Na čas použi `TimeProvider`.
5. Rozhrania len na hranici so svetom, nie všade.
