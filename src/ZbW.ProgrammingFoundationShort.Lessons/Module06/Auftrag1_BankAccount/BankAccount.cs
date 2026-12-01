namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// HILFSKLASSE: BankAccount
// ============================================================

public class BankAccount
{
  public string Owner { get; private set; } = "";
  public decimal Balance { get; private set; }

  public BankAccount(string owner, decimal initialBalance = 0)
  {
    if (string.IsNullOrWhiteSpace(owner))
    {
      throw new ArgumentException("Owner darf nicht leer sein.", nameof(owner));
    }
    if (initialBalance < 0)
    {
      throw new ArgumentException("Initialer Kontostand darf nicht negativ sein.", nameof(initialBalance));
    }

    Owner = owner;
    Balance = initialBalance;
  }

  public void Deposit(decimal amount)
  {
    if (amount <= 0)
    {
      throw new ArgumentException("Einzahlungsbetrag muss größer als 0 sein.", nameof(amount));
    }

    Balance += amount;
  }

  public bool Withdraw(decimal amount)
  {
    if (amount <= 0 || amount > Balance)
    {
      return false;
    }

    Balance -= amount;
    return true;
  }

  public override string ToString()
  {
    return $"[{Owner}] Saldo: {Balance:F2} CHF";
  }
}
