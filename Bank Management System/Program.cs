using System.Drawing;
using System.Timers;
using Pastel;

public class Program
{

    public static void Operations(Accounts CustomerAccount, Notifications Notifier)
    {
        CustomerAccount.SetNotifier(Notifier);
        Console.WriteLine("Please select an operation:".Pastel(Color.DeepSkyBlue));
        Console.WriteLine("  1. Withdraw".Pastel(Color.Gold));
        Console.WriteLine("  2. Deposit".Pastel(Color.Gold));
        Console.WriteLine("  3. Check Balance".Pastel(Color.Gold));
        Console.WriteLine("  Any other number to exit".Pastel(Color.Khaki));
        int Nextchoice = Convert.ToInt32(Console.ReadLine());
        while (Nextchoice == 1 || Nextchoice == 2 || Nextchoice == 3)
        {
            if (Nextchoice == 1)
            {
                Console.WriteLine("Please enter the amount to withdraw: ".Pastel(Color.HotPink));
                int amount = Convert.ToInt32(Console.ReadLine());
                CustomerAccount.Withdraw(amount);
            }
            else if (Nextchoice == 2)
            {
                Console.WriteLine("Please enter the amount to deposit: ".Pastel(Color.HotPink));
                int amount = Convert.ToInt32(Console.ReadLine());
                CustomerAccount.Deposit(amount);
            }
            else
            {
                CustomerAccount.CheckBalance();
            }
            Console.WriteLine("Please select an operation:".Pastel(Color.DeepSkyBlue));
            Console.WriteLine("  1. Withdraw".Pastel(Color.Gold));
            Console.WriteLine("  2. Deposit".Pastel(Color.Gold));
            Console.WriteLine("  3. Check Balance".Pastel(Color.Gold));
            Console.WriteLine("  Any other number to exit".Pastel(Color.Khaki));
            Nextchoice = Convert.ToInt32(Console.ReadLine());
        }
    }
    public static void Main()
    {
        Notifications Notifier = new Notifications();
        SMSNotification SMSNotifier = new SMSNotification();
        EmailNotification EmailNotifier = new EmailNotification();
        Notifier.AddNotifier(SMSNotifier);
        Notifier.AddNotifier(EmailNotifier);

        bool value = true;
        while (value)
        {
            Bank MyBank = Bank.GetInstance();
            Console.WriteLine(("=== Welcome to the " + MyBank.Name + " Bank ===").Pastel(Color.DeepSkyBlue));
            int choice;
            Console.WriteLine("Please select an option:".Pastel(Color.MediumOrchid));
            Console.WriteLine("  1. I am already a customer".Pastel(Color.Gold));
            Console.WriteLine("  2. Add me as a new customer".Pastel(Color.Gold));
            Console.WriteLine("  Any other number to exit".Pastel(Color.Khaki));
            choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("Please enter your CustomerID: ".Pastel(Color.HotPink));
                int CustomerID = Convert.ToInt32(Console.ReadLine());
                Customers Customer = MyBank.FetchDetails(CustomerID);
                if (Customer == null)
                {
                    Console.WriteLine("Customer does not exist, please add yourself first!".Pastel(Color.OrangeRed));
                }
                else
                {
                    Customer.DisplayAccounts();
                    Console.WriteLine("Please select the account you want to work with: ".Pastel(Color.HotPink));
                    int number = Convert.ToInt32(Console.ReadLine());
                    Accounts CustomerAccount = Customer.FetchDetails(number);
                    Operations(CustomerAccount, Notifier);
                }

            }
            else if (choice == 2)
            {
                Console.WriteLine(("Thanks for choosing " + MyBank.Name + "! Please follow the instructions below.").Pastel(Color.LimeGreen));
                Console.WriteLine("Please enter your name: ".Pastel(Color.HotPink));
                string Name = Console.ReadLine();
                Console.WriteLine("Please enter your age: ".Pastel(Color.HotPink));
                int Age = Convert.ToInt32(Console.ReadLine());
                Customers NewCustomer = new Customers(Name, Age);
                Console.WriteLine(("Customer added successfully! Your CustomerID is: " + NewCustomer.CustomerID).Pastel(Color.LimeGreen));
                Console.WriteLine("Please select an account type:".Pastel(Color.MediumOrchid));
                Console.WriteLine("  1. Savings Account".Pastel(Color.Gold));
                Console.WriteLine("  2. Salaried Account".Pastel(Color.Gold));
                int AccountChoice = Convert.ToInt32(Console.ReadLine());
                MyBank.AddCustomer(NewCustomer);
                Accounts CustomerAccount = NewCustomer.AddAccount(AccountChoice);
                Operations(CustomerAccount, Notifier);
            }
            else
            {
                Console.WriteLine("Thank you for visiting. Goodbye!".Pastel(Color.DeepSkyBlue));
                break;
            }

        }
    }
}