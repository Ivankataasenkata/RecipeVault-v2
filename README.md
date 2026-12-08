# 🍲 RecipeVault

RecipeVault is a web application for collecting, sharing and organising cooking recipes. Visitors browse a styled catalogue with search, filters and paging; registered users add their own recipes, rate and review others, bookmark favourites and build a shopping list; administrators manage cuisines, ingredients and user roles from a dedicated Admin area.

Built with ASP.NET Core MVC as the final project for the SoftUni **ASP.NET Fundamentals** course.

- **Repository:** https://github.com/Ivankataasenkata/RecipeVault-v2
- **Demo video:** _see the [Demo video](#demo-video) section_

---

## Table of contents

1. [Concept](#concept)
2. [Features](#features)
3. [Technologies](#technologies)
4. [Architecture & layers](#architecture--layers)
5. [Services](#services)
6. [Validation](#validation)
7. [Security](#security)
8. [Seeding](#seeding)
9. [Database schema](#database-schema)
10. [Setup](#setup)
11. [Tests & coverage](#tests--coverage)
12. [Screenshots](#screenshots)
13. [Demo video](#demo-video)
14. [Bonuses](#bonuses)
15. [Project structure](#project-structure)

---

## Concept

A recipe "vault" for a small community of home cooks:

| Role | What they can do |
|---|---|
| **Visitor** (not signed in) | Browse recipes, cuisines and ingredients; search, filter, sort and page the catalogue; read details and reviews; use the shopping list (browser only) |
| **User** (registered) | Everything above plus: create recipes; edit and delete **their own** recipes; post reviews; delete **their own** reviews; bookmark favourites; see "My Favorites" |
| **Administrator** | Everything above plus: edit and delete **any** recipe or review; Admin area with dashboard, cuisine and ingredient CRUD, and user role management |

Two accounts are created automatically on first run (see [Seeding](#seeding)):

| Account | Password | Role |
|---|---|---|
| `admin@recipevault.com` | `Admin123!` | Administrator |
| `user@recipevault.com` | `User123!` | User |

---

## Features

### Public
- **Welcome page** with live numbers (recipes, cuisines, reviews, cooks), top-rated recipes and the latest reviews.
- **Home page** with an interactive "menu board": client-side filtering by difficulty and cuisine, plus a "Surprise me" chef's pick.
- **Recipe catalogue** – card grid with photo, cuisine, colour-coded difficulty, prep time and star rating.
  - **Search** over title, description, cuisine and ingredient names (parameterised `LIKE`).
  - **Filters** by cuisine and difficulty, **5 sort orders** (newest, oldest, A–Z, highest rated, quickest).
  - **Pagination** – 6 per page; the paging links keep every filter; out-of-range pages are clamped.
- **Recipe details** – ingredients with quantities, step-by-step instructions, average rating, reviews, favourite count.
- **Cuisines** – cards with recipe counts; a cuisine page lists its recipes.
- **Ingredients** – filterable table with "used in N recipes" and a "find recipes" shortcut.
- **Custom 404 and 500 pages** in every environment.

### Signed-in users
- **Full recipe CRUD** with validated forms (create / edit / delete confirmation).
- **Reviews** – 1–5 stars with an optional comment; the author or an administrator can remove one.
- **Favourites** – heart button toggled **via AJAX** (no page reload); "My Favorites" page.
- **Ownership** – Edit/Delete appear only for the author or an administrator; the server enforces the same rule.

### Administrators (MVC Area `Admin`)
- **Dashboard** with counts of recipes, cuisines, ingredients, reviews, users and favourites.
- **Cuisine** and **Ingredient** management (create / edit / delete). A cuisine with recipes or an ingredient in use cannot be deleted; duplicate ingredient names are rejected.
- **Users** – list with roles and activity counts; grant or revoke the Administrator role. An administrator cannot demote themselves.

### Numbers at a glance

| Item | Count |
|---|---|
| Entity models | 7 (`Recipe`, `Cuisine`, `Ingredient`, `RecipeIngredient`, `Review`, `Favorite`, `ApplicationUser`) + Identity tables |
| Controllers | 11 (7 in the main site, 4 in the Admin area) |
| Views | 28 full views + 9 partials, with `Scripts` sections |
| Services | 7 interfaces + 7 implementations, all registered in DI |
| Unit tests | 126 (services 100 % line coverage) |

---

## Technologies

- **ASP.NET Core MVC** (.NET 10) with Razor views, layout, partials and sections; one MVC **Area** (`Admin`)
- **ASP.NET Core Identity** (users, roles, cookie authentication) with the default Razor Pages UI and customised Register / Logout pages
- **Entity Framework Core 10** – code-first, migrations, `HasData` seeding, LINQ projections
- **SQL Server** (LocalDB by default)
- **Bootstrap 5**, custom CSS theme, **jQuery unobtrusive validation**
- **Vanilla JavaScript** – `fetch` for AJAX, **HTML5 Local Storage** for the shopping list
- **xUnit**, **Moq**, **EF Core InMemory** for tests; **coverlet** + **ReportGenerator** for coverage

---

## Architecture & layers

```
                ┌──────────────────────────────────────────────────────────────┐
  Browser  ───► │  Controllers (MVC)              Areas/Admin/Controllers       │
                │  Home · Recipe · Cuisine ·      Dashboard · Cuisine ·         │
                │  Ingredient · Review ·          Ingredient · User             │
                │  Favorite · ShoppingList        (BaseAdminController:         │
                │                                  [Area] + [Authorize(Roles)]) │
                └───────────────┬──────────────────────────────┬────────────────┘
                                │ ViewModels in, ViewModels out │
                ┌───────────────▼──────────────────────────────▼────────────────┐
                │  Services (business logic, one interface per service)         │
                │  IRecipeService · ICuisineService · IIngredientService ·       │
                │  IReviewService · IFavoriteService · IDashboardService ·       │
                │  IUserService                                                 │
                └───────────────┬───────────────────────────────────────────────┘
                                │ LINQ / EF Core
                ┌───────────────▼───────────────────────────────────────────────┐
                │  Data: ApplicationDbContext (IdentityDbContext<ApplicationUser>)│
                │  Entities: Recipe, Cuisine, Ingredient, RecipeIngredient,      │
                │            Review, Favorite, ApplicationUser                   │
                └───────────────┬───────────────────────────────────────────────┘
                                │ migrations
                              SQL Server
```

- **Controllers** stay thin: they bind input, call one service method, pick a result (`View`, `RedirectToAction`, `NotFound`, `Forbid`, `Json`).
- **Services** hold every query and rule. They receive and return **view models**, never entities, so the views cannot reach the database.
- **ViewModels** carry the validation attributes (`Required`, `StringLength`, `Range`, `Url`) with the limits kept in one place, `Common/ValidationConstants.cs`, which the entities reuse for `MaxLength`.
- **RecipeProjections.ToCard** is a single EF projection reused by every list (catalogue, cuisine page, favourites, home), so a recipe card always looks the same.
- Everything is wired with **dependency injection** in `Program.cs` (`AddScoped` per service).

---

## Services

| Service | Responsibilities |
|---|---|
| `RecipeService` | Catalogue query (search + filters + sorting + paging), latest and top-rated lists, welcome-page numbers, details, create/edit/delete, author lookup for ownership checks |
| `CuisineService` | Cuisine cards with counts, cuisine page, dropdown items, CRUD; refuses to delete a cuisine that still has recipes |
| `IngredientService` | Filterable ingredient table, case-insensitive duplicate check, CRUD; refuses to delete an ingredient in use |
| `ReviewService` | Reviews per recipe, add review, ownership lookup, delete |
| `FavoriteService` | Toggle bookmark, is-favourite, count per recipe, the user's favourites |
| `DashboardService` | Row counts for the Admin dashboard |
| `UserService` | User list with roles and activity counts, grant/revoke the Administrator role |

---

## Validation

Validation happens on three levels:

1. **Client** – jQuery unobtrusive validation reads the data annotations and validates in the browser before the form is posted (`_ValidationScriptsPartial`).
2. **Server** – every `POST` action checks `ModelState.IsValid` and re-renders the form with the error messages when it fails. Business rules the attributes cannot express live in the services or controllers: duplicate ingredient names, deleting a cuisine/ingredient that is in use, demoting yourself.
3. **Database** – `MaxLength` on the entities, required foreign keys, composite primary keys (`RecipeIngredient`, `Favorite`) and delete behaviours (`Restrict` for recipe author, `SetNull` for review author, `Cascade` for favourites).

All limits are defined once in `Common/ValidationConstants.cs` (for example a recipe title is 3–100 characters, prep time 1–600 minutes, a rating 1–5) and reused by entities and view models.

---

## Security

| Threat | Protection |
|---|---|
| **Authentication** | ASP.NET Core Identity with cookie authentication; passwords hashed by Identity |
| **Authorization** | `[Authorize]` on every action that changes data; `[Authorize(Roles = "Administrator")]` on `BaseAdminController` so the whole Admin area is protected in one place |
| **Ownership / parameter tampering** | Edit, Delete and Review-delete compare the record's author with the signed-in user's id (`ClaimTypes.NameIdentifier`) and return **403 Forbid** otherwise; administrators bypass the check. Changing an id in the URL or the form does not help |
| **CSRF** | A global `AutoValidateAntiforgeryTokenAttribute` filter – every `POST` to a controller must carry a valid anti-forgery token (400 otherwise). Form tag helpers emit the token; the AJAX favourite button forwards the form's token |
| **XSS** | Razor HTML-encodes all output by default; `@Html.Raw` is never used with user data. The shopping-list script builds DOM text through `textContent` |
| **SQL injection** | EF Core parameterises every query; the search uses `EF.Functions.Like` with a parameter, never string concatenation |
| **Open redirect** | `returnUrl` values are accepted only when `Url.IsLocalUrl()` is true |
| **Secrets** | No credentials in the repository; LocalDB uses Windows authentication |

---

## Seeding

Two seeding mechanisms work together:

1. **Migrations (`HasData`)** – cuisines, ingredients, sample recipes with ingredients and reviews. They become part of the schema history, so `dotnet ef database update` produces a ready-to-browse database.
2. **Runtime (`Data/Seed/DbSeeder.cs`, called on start-up)** – everything that cannot go into a migration: the two **roles**, the **administrator** and **demo user** accounts (passwords are hashed by `UserManager`), extra recipes with reviews and favourites from both accounts, and assigning the migration-seeded recipes to the administrator. The seeder is idempotent and safe to run on every start.

---

## Database schema

```
AspNetUsers (ApplicationUser) ──< Recipes ──< RecipeIngredients >── Ingredients
     │  DisplayName                 │   │
     │                              │   └──< Reviews  (UserId → AspNetUsers, SetNull on delete)
     ├──< Reviews                   │
     └──< Favorites >───────────────┘   Favorites: PK (UserId, RecipeId), Cascade on delete
                                   Cuisines ──< Recipes   (Recipe.CuisineId, required)
AspNetRoles / AspNetUserRoles: "Administrator", "User"
```

| Table | Key columns |
|---|---|
| `Recipes` | Id, Title, Description, Instructions, PrepTimeMinutes, Servings, Difficulty (enum), ImageUrl, CreatedOn, CuisineId (FK), AuthorId (FK, nullable) |
| `Cuisines` | Id, Name, Description |
| `Ingredients` | Id, Name |
| `RecipeIngredients` | **(RecipeId, IngredientId)**, Quantity |
| `Reviews` | Id, RecipeId (FK), UserId (FK, nullable), AuthorName, Rating 1–5, Comment, CreatedOn |
| `Favorites` | **(UserId, RecipeId)**, AddedOn |
| Identity tables | AspNetUsers (+ DisplayName), AspNetRoles, AspNetUserRoles, … |

---

## Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server **LocalDB** (ships with Visual Studio) or any SQL Server instance
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Run

```bash
git clone https://github.com/Ivankataasenkata/RecipeVault-v2.git
cd RecipeVault-v2/RecipeVault
dotnet ef database update   # creates the RecipeVault database, schema and seed data
dotnet run                  # first start also seeds roles, accounts and extra recipes
```

Open the printed URL (by default `https://localhost:7067` / `http://localhost:5293`). Sign in with one of the accounts from [Concept](#concept), or register a new one.

The connection string lives in `RecipeVault/appsettings.json`:

```
Server=(localdb)\mssqllocaldb;Database=RecipeVault;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

To use another server, change `DefaultConnection` and run `dotnet ef database update` again. No environment variables or secrets are needed.

---

## Tests & coverage

The `RecipeVault.Tests` project (xUnit + Moq + EF Core InMemory) contains **126 tests**:

- **Service tests** run every service against a fresh in-memory database seeded with a small known data set (`Helpers/TestDbContextFactory.cs`): search, filters, each sort order, page clamping, details mapping, create/edit/delete, refusals and not-found cases. `UserService` is tested with a mocked `UserManager`.
- **Controller tests** mock the services and assert on the results: view models, redirects, `NotFound`, `Forbid` for non-owners, JSON for AJAX, the self-demotion guard and the 404/500 views.

```bash
cd RecipeVault-v2
dotnet test                                                     # run everything

# coverage report (once: dotnet tool install -g dotnet-reportgenerator-globaltool)
dotnet test RecipeVault.Tests --collect:"XPlat Code Coverage" --settings RecipeVault.Tests/coverage.runsettings
reportgenerator -reports:"RecipeVault.Tests/TestResults/*/coverage.cobertura.xml" -targetdir:coveragereport
# open coveragereport/index.html
```

Latest run (migrations and generated Razor code excluded by `coverage.runsettings`):

| Scope | Line coverage |
|---|---|
| **Services** (all 7) | **100 %** |
| Whole application | 82 % |

---

## Screenshots

| | |
|---|---|
| ![Home](docs/screenshots/home.png) | ![Recipe list with filters](docs/screenshots/recipes-filters.png) |
| Home – menu board | Recipes – search, filters, sorting, paging |
| ![Recipe details](docs/screenshots/details.png) | ![Admin dashboard](docs/screenshots/admin-dashboard.png) |
| Recipe details – reviews, favourite, shopping list | Admin area – dashboard |
| ![Login](docs/screenshots/login.png) | ![404 page](docs/screenshots/not-found.png) |
| Login | Custom 404 page |

---

## Demo video

▶️ **[Watch the 5-minute walkthrough on YouTube](https://youtu.be/REPLACE_WITH_VIDEO_ID)**

Covers: welcome → register / login → catalogue with search, filters and paging → details with review and AJAX favourite → shopping list (Local Storage) → Admin area → custom 404 → test run.

---

## Bonuses

1. **Demo video** – linked above.
2. **HTML5 Local Storage – shopping list.** On a recipe page, "Add ingredients to shopping list" stores the recipe and its ingredients in `localStorage` (`rv-shopping-list`). The **Shopping List** page renders the saved recipes with checkboxes, remembers what is ticked, removes a recipe or clears everything, all without a server round-trip (`wwwroot/js/shopping-list.js`).
3. **AJAX favourite toggle** – `fetch` + JSON response with anti-forgery protection and a no-JavaScript fallback (`wwwroot/js/favorites.js`).

---

## Project structure

```
FinalProject/
├── RecipeVault.slnx
├── RecipeVault/                       ASP.NET Core MVC application
│   ├── Areas/
│   │   ├── Admin/                     Area: BaseAdminController, Dashboard/Cuisine/Ingredient/User + views
│   │   └── Identity/                  customised Register and Logout pages
│   ├── Common/ValidationConstants.cs  all limits and role names in one place
│   ├── Controllers/                   Home, Recipe, Cuisine, Ingredient, Review, Favorite, ShoppingList
│   ├── Data/                          ApplicationDbContext, Seed/DbSeeder.cs
│   ├── Migrations/                    EF Core migrations (schema + HasData seed)
│   ├── Models/                        entities + Difficulty enum
│   ├── Services/                      Interfaces/ + implementations + RecipeProjections
│   ├── ViewModels/                    per feature: Recipe, Cuisine, Ingredient, Favorite, Home, Admin
│   ├── Views/                         Razor views, Shared/ partials (_RecipeCardPartial, _PaginationPartial, _AlertPartial, …)
│   └── wwwroot/                       css/site.css, js/home.js, js/favorites.js, js/shopping-list.js
├── RecipeVault.Tests/                 xUnit tests: Helpers/, Services/, Controllers/, coverage.runsettings
└── docs/screenshots/                  images used in this README
```
