# Book Management System

Stack: ASP.NET Core 8 (Inertia.js adapter) + React + Tailwind CSS + SQL Server (EF Core).

## Prerequisites
- .NET 8 SDK
- Node.js 18+
- SQL Server (LocalDB works fine on Windows; adjust the connection string in
  `appsettings.json` for Linux/Docker SQL Server)

## 1. Install backend packages
```bash
dotnet restore
```

## 2. Install frontend packages
```bash
npm install
```

## 3. Create the database (EF Core migration)
```bash
dotnet tool install --global dotnet-ef   # only once, if not already installed
dotnet ef migrations add InitialCreate
dotnet ef database update
```
(`Program.cs` also auto-runs `db.Database.Migrate()` on startup, so step 3's
`database update` is optional once a migration exists.)

## 4. Run the app (two terminals)

**Terminal 1 — Vite dev server (React + Tailwind, hot reload):**
```bash
npm run dev
```

**Terminal 2 — ASP.NET Core server:**
```bash
dotnet run
```

Open the URL shown by `dotnet run` (e.g. `https://localhost:7000/books`).

## 5. Production build
```bash
npm run build
dotnet publish -c Release
```
`npm run build` outputs to `wwwroot/dist` with a manifest that
`AspNetCore.InertiaCore`'s Vite helper reads automatically in production.

## Project structure
```
BookManagementSystem/
├── Controllers/BooksController.cs   # CRUD routes (Inertia responses)
├── Models/Book.cs                   # Book entity
├── Data/AppDbContext.cs             # EF Core DbContext
├── Views/App.cshtml                 # Root view Inertia hydrates into
├── resources/js/
│   ├── app.jsx                      # Inertia + React entry point
│   └── Pages/Books/                 # Index, Create, Edit, BookForm
├── resources/css/app.css            # Tailwind entry
├── vite.config.js
├── tailwind.config.js
└── appsettings.json                 # SQL Server connection string
```

## Routes
| Method | Route              | Action              |
|--------|---------------------|---------------------|
| GET    | /books               | List books          |
| GET    | /books/create         | Show create form     |
| POST   | /books               | Save new book        |
| GET    | /books/{id}/edit      | Show edit form        |
| PUT    | /books/{id}           | Update book           |
| DELETE | /books/{id}           | Delete book            |
