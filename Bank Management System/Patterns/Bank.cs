using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using Pastel;

public class Bank
{
    private List<Customers> AllCustomers = new List<Customers>();
    Dictionary<string ,int> CustomerMapping = new Dictionary<string, int>();
    public string Name = "Jindal's";

    private Bank(){}
    private static Bank instance = null;

    public int CustomerCount
    {
        get
        {
            return AllCustomers.Count;
        }
    }
    public static Bank GetInstance()
    {
        if (instance == null)
        {
            instance = new Bank();
        }
        return instance;
    }

    public void AddCustomer(Customers Customer)
    {
        AllCustomers.Add(Customer);
        Console.WriteLine(("Welcome " + Customer.Name + " to the " + Name + " Bank!").Pastel(Color.LimeGreen));
        Console.WriteLine(("Your CustomerID is: " + Customer.CustomerID).Pastel(Color.Aquamarine));
    }

    public Customers FetchDetails(int CustomerID)
    {
        int low = 0, high = AllCustomers.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            int midId = AllCustomers[mid].CustomerID;

            if (midId == CustomerID) return AllCustomers[mid];
            if (midId < CustomerID) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }
}


