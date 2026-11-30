# Practical 6 – Book Catalog (ASP.NET MVC)

Demonstrates Model, Controller, Views and Routing.

## Setup (Visual Studio, .NET Framework)
1. New Project → **ASP.NET Web Application (.NET Framework)** → template **MVC**, name it `Practical6_BookCatalog`.
2. Copy `Models/Book.cs`, `Controllers/BookController.cs` and `Views/Book/*` into the matching folders.
3. Replace the default route in `App_Start/RouteConfig.cs` with the one in `RouteConfig.cs` here.
4. Run (F5). Try `/Book` and `/Book/Details/2`.

## Concepts
- **Model** – `Book` holds the data.
- **Controller** – `BookController` builds the list and picks the view.
- **View** – Razor `@foreach` renders a table, strongly typed with `@model`.
- **Routing** – `{controller}/{action}/{id}` maps `/Book/Details/2` to `Details(2)`.
