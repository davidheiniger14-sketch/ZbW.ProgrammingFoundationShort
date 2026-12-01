namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// AUFTRAG 1 – BankAccount (⭐ Einfach | ~15 Min.)
//
// Erstelle eine BankAccount-Klasse und teste sie.
//
// Anforderungen:
//   - BankAccount.cs: Owner, Balance, Deposit, Withdraw, ToString
//   - Konstruktor mit optionalem initialBalance = 0
//   - 2 Objekte erstellen, Methoden aufrufen
//   - Kontostand nach Transaktionen anzeigen
// ============================================================

public static class BankAccountDemo
{
  public static void Start()
  {
    var konto1 = new BankAccount("Anna", 1000m);
    var konto2 = new BankAccount("Bob");

    Console.WriteLine("--- Startzustand ---");
    PrintAccountInfo(konto1);
    PrintAccountInfo(konto2);

    Console.WriteLine("\n--- Transaktionen ---");
    konto1.Deposit(200m);
    bool erfolg1 = konto1.Withdraw(1500m); // gibt false zurück (1200 < 1500)
    Console.WriteLine($"Anna Abhebung 1500 CHF erfolgreich? {erfolg1}");

    konto2.Deposit(500m);
    bool erfolg2 = konto2.Withdraw(100m); // gibt true zurück (500 >= 100)
    Console.WriteLine($"Bob Abhebung 100 CHF erfolgreich? {erfolg2}");

    Console.WriteLine("\n--- Endzustand ---");
    PrintAccountInfo(konto1); // [Anna] Saldo: 1200.00 CHF
    PrintAccountInfo(konto2); // [Bob] Saldo: 400.00 CHF
  }

  public static void PrintAccountInfo(BankAccount account)
  {
    Console.WriteLine(account.ToString());
  }
}
