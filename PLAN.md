# RecipeVault – план до 8 декември 2026 (16:00)

## Къде сме сега (2 дек.)
- Entity модели: 5 (Recipe, Cuisine, Ingredient, RecipeIngredient, Review). OK, но ще станат 7.
- Контролери: 2 (Home, Recipe). Трябват >= 5 → ще станат 10.
- Views: 8 пълни + 3 partial. Трябват >= 10 → ще станат ~22.
- Липсва: Identity + роли, Area Admin, търсене/филтър/пагинация, 404/500 страници, AJAX, unit тестове, пълен README.
- Git: 19 комита в 4 различни дни. Трябват >= 30 комита и >= 7 дни → всеки ден от 2 до 8 дек. по 2–4 комита (общо >= 35 комита, 11 дни).

## Избрани бонуси
1. Демо видео 3–7 мин (Snipping Tool, Win+Shift+S → Record), линк в README.
2. HTML5 Local Storage: „Списък за пазаруване“ – от Details на рецепта добавяш съставките в localStorage, отделна страница ги показва и ги маркираш.

## Правила за всеки ден
- Комит след всяка логическа стъпка (модел → миграция → сървис → контролер → view).
- Съобщения на английски, императив: "Add Identity with User and Administrator roles", "Add pagination to recipe list".
- Преди push: `dotnet build` без грешки, приложението тръгва, `dotnet ef database update` минава.

---

## Ден 1 – вт. 2 дек.: ASP.NET Identity + роли + собственост на рецепти ✅ ГОТОВО 2 дек.
1. Пакети (в папка RecipeVault):
   `dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore`
   `dotnet add package Microsoft.AspNetCore.Identity.UI`
2. Models/ApplicationUser.cs : IdentityUser { DisplayName (string, max 50); ICollection<Recipe> Recipes; ICollection<Review> Reviews }
3. Data/ApplicationDbContext.cs: наследява IdentityDbContext<ApplicationUser>; в OnModelCreating извикай base.OnModelCreating(builder) ПРЕДИ твоята конфигурация.
4. Models/Recipe.cs: + string AuthorId; ApplicationUser Author. Models/Review.cs: AuthorName → string UserId; ApplicationUser User.
5. Program.cs:
   ```csharp
   builder.Services.AddDefaultIdentity<ApplicationUser>(o => { o.SignIn.RequireConfirmedAccount = false; o.Password.RequiredLength = 6; })
       .AddRoles<IdentityRole>()
       .AddEntityFrameworkStores<ApplicationDbContext>();
   builder.Services.AddRazorPages();
   // ...
   app.UseAuthentication();
   app.UseAuthorization();
   // ...
   app.MapRazorPages();
   ```
6. Миграция: `dotnet ef migrations add AddIdentityAndOwnership` → `dotnet ef database update`
   (seed-натите рецепти/ревюта получават AuthorId/UserId на admin потребителя – виж т.7; ако миграцията се бие със seed данните, временно махни seed-а на рецептите от OnModelCreating и го върни в т.7 чрез DbSeeder).
7. Data/Seed/DbSeeder.cs: статичен метод SeedAsync(IServiceProvider): създава роли "Administrator" и "User", админ admin@recipevault.com / Admin123!, обикновен user user@recipevault.com / User123!, слага всички рецепти без автор на админа. Извикване в Program.cs след app.Build():
   `using (var scope = app.Services.CreateScope()) { await DbSeeder.SeedAsync(scope.ServiceProvider); }`
8. Views/Shared/_LoginPartial.cshtml (Register / Login / Hello name / Logout form с antiforgery) → включи в _Layout.cshtml navbar.
9. RecipeController: [Authorize] на Create/Edit/Delete/AddReview; при Edit/Delete проверка: recipe.AuthorId == userId || User.IsInRole("Administrator") → иначе Forbid(). User id: User.FindFirstValue(ClaimTypes.NameIdentifier).
10. Details.cshtml: бутони Edit/Delete само ако потребителят е автор или админ.

Комити (4): "Add ASP.NET Identity with ApplicationUser", "Link recipes and reviews to users", "Seed roles and default admin/user accounts", "Restrict recipe editing to author and administrators".

## Ден 2 – ср. 3 дек.: нови модели, сървиси и контролери (стигаме 7 модела / 6 контролера) ✅ ГОТОВО 3 дек.
1. Models/Favorite.cs { string UserId; int RecipeId; DateTime AddedOn } – композитен ключ (UserId, RecipeId) в DbContext. Миграция AddFavorites.
2. Services/Interfaces + Services: ICuisineService/CuisineService (AllAsync, DetailsWithRecipesAsync, CRUD), IIngredientService/IngredientService (AllAsync, CRUD, ExistsAsync), IReviewService/ReviewService (AddAsync, DeleteAsync, ByRecipeAsync), IFavoriteService/FavoriteService (ToggleAsync, MineAsync, IsFavoriteAsync). Всички с AddScoped в Program.cs. Логиката за ревюта се мести от RecipeService в ReviewService.
3. Controllers: CuisineController (Index, Details), IngredientController (Index), ReviewController (Add [POST], Delete [POST]), FavoriteController (Toggle [POST], Mine).
4. Views: Cuisine/Index.cshtml (карти на кухните с брой рецепти), Cuisine/Details.cshtml (рецепти в кухнята чрез _RecipeCardPartial), Ingredient/Index.cshtml (таблица), Favorite/Mine.cshtml.
5. ViewModels: папки ViewModels/Cuisine, ViewModels/Ingredient, ViewModels/Favorite – с валидационни атрибути от Common/ValidationConstants.cs.
6. Navbar: Recipes, Cuisines, Ingredients, My Favorites (само за логнати).

Комити (4): "Add Favorite entity and migration", "Extract cuisine, ingredient, review and favorite services", "Add Cuisine, Ingredient, Review and Favorite controllers with views", "Add navigation links for new sections".

## Ден 3 – чт. 4 дек.: MVC Area "Admin" ✅ ГОТОВО 5 дек.
1. Структура: Areas/Admin/Controllers, Areas/Admin/Views/{Dashboard,Cuisine,Ingredient,User}, Areas/Admin/Views/_ViewImports.cshtml и _ViewStart.cshtml (Layout = "~/Views/Shared/_Layout.cshtml" или отделен _AdminLayout с ляво меню).
2. Areas/Admin/Controllers/BaseAdminController.cs: [Area("Admin")] [Authorize(Roles = "Administrator")] – всички админ контролери го наследяват.
3. DashboardController (Index: брой рецепти/потребители/ревюта/кухни), CuisineController (пълен CRUD), IngredientController (пълен CRUD), UserController (Index – потребители с роли; MakeAdmin / RemoveAdmin [POST] чрез UserManager/RoleManager).
4. Program.cs – маршрутът за area ПРЕДИ default:
   `app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");`
5. Views: Dashboard/Index, Cuisine/{Index,Create,Edit,Delete}, Ingredient/{Index,Create,Edit,Delete}, User/Index. Partial Areas/Admin/Views/Shared/_AdminMenuPartial.cshtml.
6. В navbar-а линк "Admin" само за роля Administrator (asp-area="Admin").

Комити (3): "Add Admin area with dashboard and base controller", "Add cuisine and ingredient management in Admin area", "Add user and role management in Admin area".

## Ден 4 – пт. 5 дек.: търсене, филтри, пагинация, AJAX, грешки, сигурност, бонус Local Storage ✅ ГОТОВО 5–6 дек.
(Направено още на 2 дек.: RecipeAllQueryModel със SearchTerm + TotalRecipes, RecipeService.GetAllAsync(searchTerm) с EF.Functions.Like по Title/Description/Cuisine, търсачка в Recipe/Index и в hero-то на Welcome. Остава да се разшири с филтри/сортиране/пагинация.)
1. ViewModels/Recipe/RecipeAllQueryModel.cs: string? SearchTerm; int? CuisineId; Difficulty? Difficulty; RecipeSorting Sorting (Newest, Oldest, TitleAsc, HighestRated); int CurrentPage = 1; const int RecipesPerPage = 6; int TotalRecipes; IEnumerable<RecipeAllViewModel> Recipes; IEnumerable<CuisineDropdownViewModel> Cuisines.
2. RecipeService.AllAsync(RecipeAllQueryModel q): Where по Title/Description (EF.Functions.Like с параметър), CuisineId, Difficulty; OrderBy според Sorting; Skip((CurrentPage-1)*RecipesPerPage).Take(RecipesPerPage); връща и TotalRecipes.
3. Views/Recipe/Index.cshtml: GET форма с input + 2 select + sort; Views/Shared/_PaginationPartial.cshtml (Prev / 1 2 3 / Next, пази query параметрите).
4. Error pages: Views/Shared/NotFound.cshtml и ServerError.cshtml. HomeController: StatusCodeError(int code) → 404 връща View("NotFound"), иначе View("ServerError"); Error() → View("ServerError"). Program.cs за ВСИЧКИ среди:
   ```csharp
   app.UseExceptionHandler("/Home/Error");
   app.UseStatusCodePagesWithReExecute("/Home/StatusCodeError/{0}");
   ```
   В контролерите при несъществуващ id → return NotFound(). Тест: /Recipe/Details/9999 и /nqma-takova.
5. Сигурност: `builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));` – всички POST форми са чрез tag helpers (токенът е автоматичен). Никъде @Html.Raw с user данни – Razor escape-ва <script>/<br /> сам. Параметър tampering: Edit/Delete проверяват автора (ден 1); Review.Delete проверява автор/админ. EF Core = параметризирани заявки.
6. AJAX: wwwroot/js/favorites.js – бутон сърце праща fetch POST /Favorite/Toggle с header RequestVerificationToken (от @Html.AntiForgeryToken() скрит input), сменя иконата без reload. FavoriteController.Toggle връща Json(new { isFavorite }).
7. Бонус Local Storage: wwwroot/js/shopping-list.js. В Details бутон "Add ingredients to shopping list" → записва {recipeId, title, ingredients[]} в localStorage ("rv-shopping-list"). Нова страница ShoppingListController.Index → Views/ShoppingList/Index.cshtml чете localStorage, рисува списък с чекбоксове, бутон Clear. Линк в navbar.

Комити (4): "Add search, filtering, sorting and pagination to recipe list", "Add custom 404 and 500 error pages", "Add AJAX favorite toggle with anti-forgery protection", "Add Local Storage shopping list".

## Ден 5 – сб. 6 дек.: Unit тестове (>= 65% покритие на Services) ✅ ГОТОВО 7 дек. (126 теста, Services 100%, общо 82%)
1. От FinalProject:
   ```
   dotnet new xunit -n RecipeVault.Tests
   dotnet sln RecipeVault.slnx add RecipeVault.Tests
   cd RecipeVault.Tests
   dotnet add reference ../RecipeVault
   dotnet add package Microsoft.EntityFrameworkCore.InMemory
   dotnet add package Moq
   ```
2. RecipeVault.Tests/Helpers/DbContextFactory.cs: нов ApplicationDbContext с UseInMemoryDatabase(Guid.NewGuid().ToString()) + seed на 2 кухни, 3 рецепти, 1 потребител.
3. Services тестове: RecipeServiceTests (All с търсене/филтър/пагинация/сортиране, Details, Create, Edit, Delete, Exists, NotFound случаи), CuisineServiceTests, IngredientServiceTests, ReviewServiceTests (среден рейтинг), FavoriteServiceTests (Toggle добавя/маха).
4. Controllers тестове с Moq: RecipeControllerTests (Index → ViewResult с модел; Details с невалиден id → NotFoundResult; Create с невалиден ModelState → View), CuisineControllerTests.
5. Покритие:
   ```
   dotnet test --collect:"XPlat Code Coverage"
   dotnet tool install -g dotnet-reportgenerator-globaltool
   reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coveragereport
   ```
   Отвори coveragereport/index.html, гледай % за RecipeVault.Services; добавяй тестове докато >= 65% (цел 80%). Числото влиза в README.

Комити (3): "Add test project with in-memory database helper", "Add unit tests for all services", "Add controller tests and coverage report".

## Ден 6 – нд. 7 дек.: seed данни, UI полиране, README, screenshots
1. Seed: ~10 рецепти с реални снимки (Unsplash URL), ревюта от двата seed потребителя, 2–3 favorites.
2. UI: всички страници на 375px (DevTools device toolbar) – карти една колона, таблици в `<div class="table-responsive">`, navbar collapse. Flash съобщения (TempData["Success"]) след Create/Edit/Delete чрез Views/Shared/_AlertPartial.cshtml.
3. Screenshots в docs/screenshots/ (home, list с филтри, details, admin dashboard, login, 404).
4. README.md – секции: Concept · Features · Technologies · Architecture & Layers (диаграма) · Services · Validation (клиент/сървър/БД) · Security · Seeding · Database schema · Setup · Tests & Coverage (число + команда) · Screenshots · Demo video · Bonuses.

Комити (3–4): "Expand seed data with recipes, reviews and favorites", "Improve responsive layout and add alert messages", "Add screenshots to documentation", "Rewrite README with architecture, validation, security and testing sections".

## Ден 7 – пн. 8 дек. (до 16:00, целим готово до 13:00)
1. Fresh тест: git clone в нова папка → dotnet ef database update → dotnet run → логни се като админ и user, мини през всичко; dotnet test зелено.
2. Видео 3–7 мин: Win+Shift+S → Record. Сценарий: home → register/login → списък + търсене/филтър/пагинация → details + review + favorite (AJAX) → shopping list (Local Storage) → admin area → 404 страница → тестове в терминала. YouTube (Unlisted), линк в README.
3. Последен комит "Add demo video link and final documentation touches", git push, провери на GitHub, че README се рендира, submit линка.

## Проверка на изискванията (за накрая)
- [x] >=10 views (15)  - [x] >=5 модела (7)  - [x] >=5 контролера (6)  - [x] sections + partials  - [x] SQL Server + EF Core  - [x] Area Admin
- [x] Identity с роли User/Administrator  - [x] AJAX  - [x] тестове >=65% Services (126 теста, Services 100%)  - [x] 404 + 500 custom views
- [x] escape на HTML  - [x] DI  - [x] пагинация  - [x] търсене/филтър/сортиране  - [x] seed  - [x] AntiForgery/XSS/SQLi/tampering
- [x] README пълен  - [x] >=30 комита в >=7 дни (40+ комита, 11 дни)  - [ ] бонус видео  - [x] бонус Local Storage
