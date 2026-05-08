
using System.Drawing;
using System.Security.Cryptography;
using Pastel;
public abstract class Accounts
{
    public string Name { get; init; }
    public int Age { get; set; }
    public string AccountNumber { get; init; }
    protected int Balance = 0;
    protected Notifications Notifier = null;
    public abstract void Deposit(int Amount);
    public abstract void Withdraw(int Amount);

    public void CheckBalance()
    {
        Console.WriteLine(("Current Balance of Account is: " + Balance).Pastel(Color.Aquamarine));
    }
    public void SetNotifier(Notifications notifier)
    {
        Notifier = notifier;
    }
}

public class SavingAccounts : Accounts
{

    public int minBalance => Age > 18 ? 5000 : 2000;

    public override void Deposit(int Amount)
    {
        Balance = Balance + Amount;
        if (Notifier != null)
        {
            Notifier.SetStatus(Amount, Balance, 2, AccountNumber);
        }

    }

    public override void Withdraw(int Amount)
    {
        int AmountLeft = Balance - Amount;
        if (AmountLeft < minBalance)
        {
            Console.WriteLine("Amount could not be withdrawn! Minimum balance must be maintained.".Pastel(Color.OrangeRed));
        }
        else
        {
            Balance = AmountLeft;
            if (Notifier != null)
            {
                Notifier.SetStatus(Amount, Balance, 1, AccountNumber);
            }
        }
    }

}

public class SalariedAccounts : Accounts
{
    public override void Deposit(int Amount)
    {
        Balance = Balance + Amount;
        if (Notifier != null)
        {
            Notifier.SetStatus(Amount, Balance, 2, AccountNumber);
        }
    }

    public override void Withdraw(int Amount)
    {
        if (Balance - Amount >= 0)
        {
            Balance = Balance - Amount;
            if (Notifier != null)
            {
                Notifier.SetStatus(Amount, Balance, 1, AccountNumber);
            }
        }
        else
            Console.WriteLine("Amount could not be withdrawn! Amount Limit Reached.".Pastel(Color.OrangeRed));
    }
}


public class CreateAccount
{

    public Accounts CreateNewAccount(int value, string name, int age, string accountNumber)
    {
        if (value == 1)
        {
            Accounts Acc = new SavingAccounts
            {
                Name = name,
                Age = age,
                AccountNumber = accountNumber
            };
            return Acc;
        }
        else
        {
            Accounts Acc = new SalariedAccounts
            {
                Name = name,
                Age = age,
                AccountNumber = accountNumber
            };

            return Acc;
        }
    }
}