using System.Drawing;
using Pastel;

public interface IObserver
{
    public void Update (int Amount , int Balance , int Mode, string AccountNumber);
}

public class Notifications
{
    private List<IObserver> Notifiers = new List<IObserver>(); 
    public void AddNotifier( IObserver Notifier)
    {
        Notifiers.Add(Notifier);
    }
    public void DeleteNotifier(IObserver Notifier)
    {
        Notifiers.Remove(Notifier);
    }
    public void Notify(int Amount, int Balance , int Mode , string AccountNumber)
    {
        foreach(var Notifier in Notifiers)
        {
            Notifier.Update(Amount ,Balance, Mode, AccountNumber);
        }
    }
    public void SetStatus(int Amount , int Balance , int Mode , string AccountNumber)
    {
        Console.WriteLine("** Alert! **".Pastel(Color.DarkOrange));
        Notify(Amount , Balance , Mode, AccountNumber);
    }

}

public class SMSNotification :IObserver
{
    public void Update(int Amount, int Balance, int Mode , string AccountNumber)
    {
        if(Mode==1) // Amount WithDrawn 
        {
            Console.WriteLine(("[SMS] Amount: " + Amount + " debited from account: " + AccountNumber + ". Current Balance: " + Balance).Pastel(Color.Crimson));
        }
        else // Amount Deposit
        {
            Console.WriteLine(("[SMS] Amount: " + Amount + " credited to account: " + AccountNumber + ". Current Balance: " + Balance).Pastel(Color.SpringGreen));
        }
    }
}


public class EmailNotification :IObserver
{
     public void Update(int Amount, int Balance, int Mode, string AccountNumber)
    {
        if(Mode==1) // Amount WithDrawn 
        {
            Console.WriteLine(("[Email] Amount: " + Amount + " debited from account: " + AccountNumber + ". Current Balance: " + Balance).Pastel(Color.Crimson));
        }
        else // Amount Deposit
        {
            Console.WriteLine(("[Email] Amount: " + Amount + " credited to account: " + AccountNumber + ". Current Balance: " + Balance).Pastel(Color.SpringGreen));
        }
    }
}


