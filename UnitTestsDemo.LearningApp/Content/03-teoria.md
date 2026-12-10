# Testovateľný návrh

V lekcii 2 sme pomenovali, čo bráni testovaniu: skryté vstupy, skryté výstupy a závislosti, ktoré si metóda vytvorí sama.
V tejto lekcii ukážeme tri postupy, ktoré to riešia, a aj to, čo stoja.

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

Teraz ho otestujeme presne tak, ako v lekcii 1, bez databázy, e-mailu a terajšieho dátumu:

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

## 2. Skryté vstupy pošli ako parametre

Dátum vo funkcii vyššie je parameter. Funkcia sa nestará, odkiaľ sa vezme. To rozhodne **volajúci**: v produkcii sú to systémové hodiny, v teste pevný dátum.

To isté platí pre kurz, konfiguráciu alebo čokoľvek, čo by si funkcia inak zisťovala sama. Čím viac vecí funkcia dostane, tým viac ich test vie nastaviť.

## 3. Vonkajší svet za interface + DI

Namiesto `new SmtpMailer()` vo vnútri metódy ich trieda **dostane zvonku**, cez interface (dependency injection):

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

Interfaces na hranici s reálnym svetom sú v našom projekte v súboroch `Ports.cs` a `Adapters.cs`.


## 4. Čas: `TimeProvider`

Na čas nevytváraj vlastný interface. .NET má od verzie 8 triedu `TimeProvider`:

- v produkcii `TimeProvider.System` (skutočné hodiny),
- v teste `FakeTimeProvider` z balíka `Microsoft.Extensions.TimeProvider.Testing`, ktorému nastavíme ľubovoľný čas.

## 5. Výsledný tvar

```
   databáza   e-mail   súbor   hodiny        <- adaptéry: integračné testy
        \       |        |       /
         \      |        |      /
          InvoiceReminder                     <- service vrstva - skladá kroky: pár testov s falošnými závislosťami
                |
          ReminderRules.NeedsReminder         <- biznis pravidlo: veľa rýchlych unit testov
```

Pravidlá samé o sebe nevedia nič o svete. Service vrstva nad nimi len skladá kroky: načítaj, rozhodni, pošli, zapíš. Svet je na okraji, za interfaces.

Každá vrstva sa testuje inak, a to zodpovedá pyramíde z lekcie 0.

## 6. Čo to stojí

Testovateľnosť nie je zadarmo:

- **Viac typov a súborov.** Z jednej metódy vznikla funkcia, trieda, tri interfaces a tri implementácie.
- **Interface s jedinou implementáciou** existuje hlavne kvôli testom. Na hranici so svetom (databáza, API, súbor, správy, čas) sa to oplatí. Pre čistú logiku nie: tú testujeme priamo, bez interface.
- **Refaktoring existujúceho kódu je riskantný.** Meníme štruktúru, nie správanie, a musíme si to overiť. Ideálne integračným testom pred zmenou a po nej.
- **Veľa závislostí v konštruktore je varovanie.** `InvoiceReminder` má štyri. Ak by ich mal desať, robí pravdepodobne príliš veľa vecí a mal by sa rozdeliť.
  (zároveň paradox rozdelenia - trieda závisí na 5 komponentoch, ktoré rozbijeme na 10 - trieda teraz závisí na 10 komponentoch (ale menších))

## Čo si odniesť

1. Najprv vytiahni pravidlá do čistých funkcií. Často to stačí.
2. Čo by si funkcia zisťovala sama, daj jej ako parameter.
3. Vonkajší svet patrí za interface a trieda ho dostane v konštruktore, nie cez `new`.
4. Na čas použi `TimeProvider`.
