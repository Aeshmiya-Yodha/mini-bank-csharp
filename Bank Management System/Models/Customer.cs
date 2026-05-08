using System.Drawing;
using System.Dynamic;
using Pastel;

public class Customers
{
    public string Name { get; init; }
    public int Age { get; init; }
    public int CustomerID;
    private string AccountNumber;
    private Dictionary<Accounts, int> AccountNumbers = new Dictionary<Accounts, int>();

    public Customers(string name, int age )
    {
        Name = name;
        Age = age;
        CustomerID = Bank.GetInstance().CustomerCount+1;
    }
    public Accounts AddAccount(int value)
    {
        CreateAccount factory = new CreateAccount();
        string accountNumber = "JAC" + CustomerID.ToString("D3") + (AccountNumbers.Count + 1);
        Accounts newAccount = factory.CreateNewAccount(value, Name, Age, accountNumber);
        AccountNumbers.Add(newAccount, value);
        Console.WriteLine(("Customer " + Name + " successfully added!").Pastel(Color.LimeGreen));
        return newAccount;

    }
    public void RemoveAccount(Accounts Account)
    {
      AccountNumbers.Remove(Account);
      Console.WriteLine(("Account: " + Account.AccountNumber + " successfully closed!").Pastel(Color.LimeGreen));

    }
    public Accounts FetchDetails(int number)
    {
        
        Accounts CustomerAccount= null;
        if(number > AccountNumbers.Count || number <1)
        {
            Console.WriteLine("Please select a valid number.".Pastel(Color.OrangeRed));
        }
        else
        {
           CustomerAccount = AccountNumbers.Keys.ElementAt(number-1);
        }
        return CustomerAccount;

    }
    public void DisplayAccounts()
    {
        Console.WriteLine("Your Accounts:".Pastel(Color.DeepSkyBlue));
        int counter =1;
        foreach (var Account in AccountNumbers)
        {
            string type = Account.Value == 1 ? "Saving Account" : "Salaried Account";
            Console.WriteLine((counter + ". Account Number: " + Account.Key.AccountNumber + " , Account Type: " + type).Pastel(Color.MediumOrchid));
            counter++;
        }
    }

}