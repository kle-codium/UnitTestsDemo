# Testovacie dvojníky

V lekcii 3 sme z `InvoiceReminder` urobili triedu, ktorá dostane databázu, e-mail, log a čas v konštruktore. Pravidlo s 14 dňami vieme testovať priamo. Ako ale otestovať samotnú triedu, keď potrebuje štyri závislosti?

V teste jej namiesto skutočných závislostí odovzdáme **dvojníkov**: objekty, ktoré sa tvária ako databáza alebo e-mail, ale sú pod úplnou kontrolou testu. Názov je z filmu, kde kaskadér zastúpi herca v nebezpečnej scéne.

## 1. Druhy dvojníkov

| Druh | Čo robí | Kedy | Príklad |
|---|---|---|---|
| **Stub** | vráti pripravené dáta | závislosť je **vstup** pre kód | repozitár vráti zoznam faktúr |
| **Mock** | zaznamená volania, test ich potom overí | závislosť je **výstup** kódu | overíme, že sa poslal e-mail |
| **Fake** | jednoduchá, ale funkčná implementácia | skutočná je pomalá alebo vonkajšia | repozitár v pamäti, `FakeTimeProvider` |

Najdôležitejšie pravidlo z tabuľky: **stub vracia, mock overujeme.** Stub nikdy neoverujeme volaním. Ak repozitár vráti faktúry a test overí, že sa zavolalo `GetUnpaid()`, testuje to, ako je kód napísaný, nie čo robí. Že sa faktúry načítali, dokazuje výsledok: odišiel e-mail.

## 2. NSubstitute

NSubstitute vytvorí dvojníka pre rozhranie. Ten istý objekt môže slúžiť ako stub aj ako mock, rozhoduje to, ako ho v teste použijeme:

```csharp
// vytvorenie dvojníka
var mailer = Substitute.For<IMailer>();

// stub: čo má vrátiť
invoices.GetUnpaid().Returns(new[] { invoice });

// mock: overenie, že sa metóda zavolala, a s čím
mailer.Received(1).Send("zakaznik@firma.sk", "Pripomienka");

// mock: overenie, že sa nezavolala, s akýmikoľvek argumentmi
mailer.DidNotReceive().Send(Arg.Any<string>(), Arg.Any<string>());
```

Dvojníka možno vytvoriť len pre **rozhrania a virtuálne členy**. Aj preto sme v lekcii 3 schovali vonkajší svet za rozhrania.

## 3. Čas: `FakeTimeProvider`

Na čas netreba NSubstitute. Balík `Microsoft.Extensions.TimeProvider.Testing` má hotový fake:

```csharp
var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero));

time.SetUtcNow(new DateTimeOffset(2027, 7, 15, 8, 0, 0, TimeSpan.Zero)); // presun na iný dátum
time.Advance(TimeSpan.FromDays(1));                                     // posun o deň
```

## 4. Celý test

```csharp
public class InvoiceReminderTests
{
    private readonly IInvoiceRepository _invoices = Substitute.For<IInvoiceRepository>();
    private readonly IMailer _mailer = Substitute.For<IMailer>();
    private readonly IReminderLog _log = Substitute.For<IReminderLog>();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero));
    private readonly InvoiceReminder _reminder;

    public InvoiceReminderTests()
    {
        _reminder = new InvoiceReminder(_invoices, _mailer, _log, _time);
    }

    [Fact]
    public void SendReminders_OverdueInvoice_SendsReminderToCustomer()
    {
        var overdue = new Invoice(DueDate: new DateTime(2026, 11, 1), CustomerEmail: "zakaznik@firma.sk");
        _invoices.GetUnpaid().Returns(new[] { overdue });

        _reminder.SendReminders();

        _mailer.Received(1).Send("zakaznik@firma.sk", "Pripomienka");
    }

    [Fact]
    public void SendReminders_InvoiceNotOverdueYet_SendsNothing()
    {
        var notYet = new Invoice(DueDate: new DateTime(2026, 11, 25), CustomerEmail: "zakaznik@firma.sk");
        _invoices.GetUnpaid().Returns(new[] { notYet });

        _reminder.SendReminders();

        _mailer.DidNotReceive().Send(Arg.Any<string>(), Arg.Any<string>());
    }
}
```

Všimni si:

- Závislosti sa vytvoria v poliach a trieda v konštruktore testu. xUnit vytvára novú inštanciu pre každý test, takže každý test dostane čerstvých dvojníkov.
- `_invoices` je **stub**: len vracia dáta, neoverujeme ho.
- `_mailer` je **mock**: poslanie e-mailu je výstup, ktorý nás zaujíma.
- `_time` je **fake**: dnes je 1. decembra, vždy.
- Hranice pravidla (14 a 15 dní) tu netestujeme. Tie sú už pokryté testami `ReminderRules`. Test triedy overuje, že kroky sú správne zapojené.

## 5. Kedy dvojníka nepoužiť

- **Čistú logiku testuj priamo.** `ReminderRules` žiadnych dvojníkov nepotrebuje.
- **Jednoduchá skutočná implementácia je často lepšia ako mock.** Repozitár v pamäti sa správa ako skutočný: čo do neho uložíš, to z neho vyberieš. Mock vráti len to, čo mu povieš.
- **Over výsledok, nie postup.** Test, ktorý overuje len to, že sa zavolali metódy, sa rozbije pri každom refaktoringu, aj keď sa správanie nezmení. Volania over len tam, kde je volanie samo výsledkom (e-mail, správa, zápis).
- **Veľa dvojníkov je varovanie.** Ak test potrebuje päť a viac mockov, trieda robí príliš veľa vecí.

K posledným dvom bodom sa vrátime v lekcii 5.

## 6. Balíky

| Balík | Čo robí |
|---|---|
| `NSubstitute` | knižnica na dvojníkov (stuby a mocky) |
| `NSubstitute.Analyzers.CSharp` | upozorní, keď sa NSubstitute použije nesprávne |
| `Microsoft.Extensions.TimeProvider.Testing` | `FakeTimeProvider`: hodiny, ktoré v teste nastavíme |

## Čo si odniesť

1. **Stub** vracia dáta (vstup), **mock** overujeme (výstup), **fake** je jednoduchá funkčná náhrada.
2. Stub nikdy neoverujeme volaním.
3. Na čas použi `FakeTimeProvider`.
4. Pravidlá testuj priamo, triedu so závislosťami len na správne zapojenie krokov.
5. Veľa mockov znamená, že trieda robí veľa.
