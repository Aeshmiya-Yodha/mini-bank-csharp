# Bank Management System

A small console-based bank simulator written in C# (.NET 10) as a hands-on learning exercise after a one-week introduction to the language. The goal of this project is not to ship a real banking product; it is to practice object-oriented design, classic design patterns, and the fundamentals of C# (properties, inheritance, generics, collections, nullable reference types) on a problem that has just enough surface area to be interesting.

## Features

- Create new customers and assign them an auto-generated `CustomerID`.
- Open multiple accounts per customer (Savings or Salaried).
- Deposit, withdraw, and check balance on a selected account.
- Per-account-type withdrawal rules:
  - Savings accounts enforce a minimum balance derived from the customer's age.
  - Salaried accounts allow withdrawals down to zero.
- Transaction notifications sent through pluggable channels (SMS and Email) using the Observer pattern.
- Color-coded console output via [Pastel](https://www.nuget.org/packages/Pastel) for a more readable UI.

## Design Patterns

The project intentionally exercises a few common patterns:

| Pattern | Where it lives | What it does |
|---------|----------------|--------------|
| Singleton | `Bank` (`Patterns/Bank.cs`) | One bank instance shared across the application. |
| Factory | `CreateAccount` (`Patterns/AccountFactory.cs`) | Builds the right concrete `Accounts` subclass based on user choice. |
| Observer | `Notifications`, `IObserver`, `SMSNotification`, `EmailNotification` (`Patterns/Notification.cs`) | Broadcasts transaction events to all registered notifiers. |

## Project Structure

```text
Bank Management System/
├── Bank Management System.sln
└── Bank Management System/
    ├── Bank Management System.csproj
    ├── Program.cs                    # Entry point and console flow
    ├── Models/
    │   └── Customer.cs               # Customer entity and account ownership
    └── Patterns/
        ├── Bank.cs                   # Singleton bank with customer registry
        ├── AccountFactory.cs         # Account base class, subtypes, factory
        └── Notification.cs           # Observer pattern for SMS / Email
```

## Getting Started

### Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or newer
- A terminal (PowerShell, Bash, etc.)

### Build and Run

```bash
git clone <your-fork-url>
cd "Bank Management System"
dotnet restore
dotnet run --project "Bank Management System/Bank Management System.csproj"
```

You should see the colored welcome banner and the main menu prompts.

### Quick Walkthrough

1. Choose **2** to add yourself as a new customer; provide a name and age.
2. Note the printed `CustomerID` — you will need it to log in next time.
3. Choose an account type (Savings or Salaried).
4. Use the operations menu to deposit, withdraw, or check balance.
5. Restart the loop and choose **1** to log in with your `CustomerID`.

## Known Limitations

This is a learning project, so a number of real-world concerns are intentionally out of scope:

- All state is in memory; nothing is persisted between runs.
- Input parsing uses `Convert.ToInt32` on raw `Console.ReadLine()` and will throw on non-numeric or empty input.
- Customer uniqueness is by name; there is no real authentication.
- No concurrency control; the singleton bank is not thread-safe.
- A few nullable-reference warnings remain on legacy initializations.
- The minimum-balance rule for savings accounts is a simple age check, not a real product policy.

## Roadmap

Possible next steps if this project is extended into a more complete banking app:

- Persist customers, accounts, and transactions to a database (SQLite or PostgreSQL).
- Add an authentication layer with hashed passwords or PINs.
- Replace the console UI with an ASP.NET Core Web API and a small front-end.
- Introduce proper input validation with `int.TryParse` and a reusable input helper.
- Add unit tests around `Bank`, `Customers`, and the account types.
- Add transaction history per account and a statement view.
- Internationalize the currency display and amounts.

## Acknowledgments

Built while working through introductory C# material; the project shape is inspired by classic textbook examples of bank simulators used to teach OOP and design patterns.
