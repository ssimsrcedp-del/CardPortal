# Card Portal (ASP.NET Core 8 MVC + SQL Server)

## Run
1. Open SQL Server (SSMS) and run `Database/schema.sql`.
2. Edit the connection string in `appsettings.json` (default: `localhost\SQLEXPRESS`, Windows auth).
3. In this folder run: `dotnet run` and open the URL shown (e.g. https://localhost:5001).
4. Sign in with **admin / Admin@123** (created on first run - change it after login).

## Features
- Login (cookie auth, PBKDF2 password hashing; every page requires sign-in)
- Card holder registration (duplicate card numbers blocked)
- Family member registration, per card holder (add / remove)
- Search by holder name, card number, registration date range
