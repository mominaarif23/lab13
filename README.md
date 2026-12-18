# Lab 13 — Singleton & Facade Design Patterns (C# Console App)

A C# (.NET 9.0) console application implementing both the **Singleton** (`DatabaseConnection`) and **Facade** (`ATMFacade` with `Account`, `Bank`, `ATM`) design patterns in one unified project.

> **Note:** This lab is a standalone C# console application (not an ASP.NET Core Web API and does not use a database, Swagger, or HTTP endpoints).

---

## Requirements

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or higher

---

## Setup Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mominaarif23/lab13.git
   cd lab13
   ```

2. **Restore and build:**
   ```bash
   dotnet restore
   dotnet build
   ```

---

## Run Command

```bash
dotnet run --project DesignPatterns/DesignPatterns.csproj
```

---

## Project Structure

```
DesignPatterns/
├── Facade/
│   ├── Subsystems/
│   │   ├── Account.cs              # Subsystem 1: account verification
│   │   ├── ATM.cs                  # Subsystem 3: cash dispensing
│   │   └── Bank.cs                 # Subsystem 2: balance check
│   └── ATMFacade.cs                # Simplified facade interface (WithdrawMoney)
├── Singleton/
│   └── DatabaseConnection.cs       # Thread-safe singleton instance manager
├── Program.cs                      # Client executing both pattern demos
└── DesignPatterns.csproj
```

---

## Expected Console Output

```text
Design Patterns!
Example of Singleton Design Pattern!
Database Connected!
Using Database Connection
Same instance: True

Example of Facade Design Pattern!
Account verified.
Balance checked.
Cash dispensed.
```
