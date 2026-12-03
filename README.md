# Lahore Housing Schemes Hub

Windows Forms project for the OOP lab. The first version includes sample listings, property search, a side-by-side comparison, and a PKR cost and installment calculator.

## Run

Install the .NET 10 SDK on Windows, clone the repository, and run:

```powershell
dotnet run --project LahoreHousingSchemesHub.csproj
```

Search by scheme, block, size or property type and set a maximum asking price. Use Ctrl to select multiple listings for comparison. Select one listing and enter charges, down payment and the number of installments to calculate an estimate.

Run the catalog and calculation checks with `dotnet run -- --check`.

## Scope

This version uses illustrative in-memory records. The proposal also describes SQL Server persistence, user roles, listing administration, document reviews, development updates, favourites, and inquiries. Those modules are pending.
