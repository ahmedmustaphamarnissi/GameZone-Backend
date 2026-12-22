# Categories Architecture Notes

This document summarizes the **Categories** reference implementation used to demonstrate three improvements in the existing GameZone 3-tier architecture:

1. Dependency Injection (DI)
2. Clear separation between Business and Data Access
3. Unit testing without SQL Server

---

## A. BEFORE

```text
CategoriesController
        ↓
new clsCategories(_config)
        ↓
new CategoriesData(_config)
        ↓
GameMarketplaceContext / SQL Server
```

### Main problems

- **Tight coupling**: `CategoriesController` directly created `clsCategories` with `new`, and `clsCategories` directly created `CategoriesData` with `new`.
- **Hard to test**: Calling `clsCategories.GetCategoriesAsync()` always executed real EF Core queries against SQL Server.
- **Unnecessary config passing**: Every layer had to pass `IConfiguration` down just so the next layer could construct the database class.

---

## B. AFTER

```text
CategoriesController
        ↓
ICategoriesService  (implemented by clsCategories)
        ↓
ICategoriesData     (implemented by CategoriesData)
        ↓
GameMarketplaceContext / SQL Server
```

### What changed

- Added `ICategoriesData` in `Data Access Layer/Categories/ICategoriesData.cs`.
- Updated `CategoriesData` to implement `ICategoriesData`.
- Added `ICategoriesService` in `Business Layer/Categories/ICategoriesService.cs`.
- Updated `clsCategories` to implement `ICategoriesService` and receive `ICategoriesData` through its constructor.
- Updated `CategoriesController` to receive `ICategoriesService` through its constructor instead of `IConfiguration`.
- Registered `ICategoriesData` and `ICategoriesService` in `GameZoneBack/Program.cs`.
- Kept a temporary compatibility constructor `clsCategories(IConfiguration config)` only so unrelated controllers (`GamesController` and `filtrationController`) continue to compile without refactoring the rest of the solution.

---

## C. WHY DI?

With constructor injection, a class **declares what it needs** instead of building it with `new`:

```csharp
public CategoriesController(ICategoriesService categoriesService)
```

ASP.NET Core's DI container automatically creates and passes the right implementation during HTTP requests.

Benefits:
- Changing an implementation only requires updating the DI registration in `Program.cs`.
- Layers depend on small interfaces, not concrete database classes.
- Unit tests can pass fake/mock implementations directly into the constructor.

---

## D. WHY SEPARATE BUSINESS AND DATA?

Each layer has one clear responsibility:

| Layer | Responsibility |
| :--- | :--- |
| **Controller** | Receives HTTP requests, calls `ICategoriesService`, returns HTTP responses (`200 OK`, `400 Bad Request`). |
| **Business Layer** | Decides **what** the application should do (e.g., throwing `ArgumentException` if the data layer returns `null`). Calls `ICategoriesData`. |
| **Data Access Layer** | Knows **how** to query SQL Server using EF Core (`GameMarketplaceContext`). Contains no business rules. |

---

## E. WHY UNIT TEST?

Because `clsCategories` now depends on `ICategoriesData` instead of `new CategoriesData(_config)`, we can test the Business Layer logic in milliseconds without:

- A running SQL Server instance
- Connection strings or seed data
- Slow database I/O

If a test fails, we know the bug is inside the Business Layer logic—not in the database or network.

---

## F. WHAT IS MOCKING?

A **mock** is a test-only implementation of an interface (`ICategoriesData`) that:

- Returns controlled data prepared by the test (e.g., 2 categories, an empty list, or `null`).
- Records and verifies how it was called (e.g., `Times.Once`, exact argument values like `42`).

In `GameZone.Tests/Categories/CategoriesServiceTests.cs`, we use **Moq** (`Mock<ICategoriesData>`):

- `mockData.Setup(...).ReturnsAsync(...)` defines what the fake data layer returns.
- `mockData.Object` is passed into `new clsCategories(mockData.Object)`.
- `mockData.Verify(..., Times.Once)` confirms the Business Layer called the Data Access Layer as expected.

---

## G. TEST FLOW

Instead of hitting SQL Server:

```text
Unit Test
   ↓
clsCategories (Business Layer)
   ↓
SQL Server   <-- slow, fragile, requires real DB
```

Our tests run in memory:

```text
Unit Test
   ↓
clsCategories (Business Layer)
   ↓
Mock<ICategoriesData> (Moq)   <-- fast, predictable, no DB
```
