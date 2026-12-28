<div align="center">

# 🎮 GameZone — Backend API

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)

An **actively developed ASP.NET Core backend** for a game marketplace/community platform, built as a **portfolio and learning project**.

**👨‍💻 Author:** Marnissi Ahmed Mustapha &nbsp;|&nbsp; **📅 Last Updated:** December 2026

[![GitHub](https://img.shields.io/badge/GitHub-AhmedMustaphaMarnissi-181717?style=flat-square&logo=github)](https://github.com/AhmedMustaphaMarnissi)

</div>

---

## ⚡ TL;DR

GameZone Backend is a **personal portfolio and learning project** exploring real-world backend development with **ASP.NET Core (.NET 8)**, **C#**, **Entity Framework Core**, **SQL Server**, and **REST APIs**. It implements endpoints for authentication, game catalog browsing, purchasing, wishlists, reviews, friends, direct messaging, notifications, events, and more — secured with JWT Bearer authentication and documented with Swagger UI.

It is **not** a deployed commercial or production system; it is under active development to practice and improve backend architecture, separation of concerns, dependency injection, API security, and unit testing.

---

## 📌 Project Status

GameZone is an **actively developed portfolio and learning project**. Some parts of the codebase are already implemented, while architectural improvements and broader test coverage are being introduced incrementally.

| Area                                          | Status          | Notes                                                                                                                                                     |
| --------------------------------------------- | --------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| ASP.NET Core Web API (19 controllers)         | **Implemented** | Organized by feature across 12 folders under `Controllers/`.                                                                                              |
| Entity Framework Core & SQL Server model      | **Implemented** | `GameMarketplaceContext` with 39 entity classes in `Models/Entities/`.                                                                                    |
| JWT authentication & role-based authorization | **Implemented** | Token validation configured in `Program.cs`; `JWT_SECRET_KEY` read from environment variables.                                                            |
| Swagger / OpenAPI documentation               | **Implemented** | Configured with Bearer security scheme in Development mode.                                                                                               |
| Global exception middleware & CORS            | **Implemented** | `ExceptionMiddleware` and `GameZoneApiCorsPolicy`.                                                                                                        |
| Feature-based folder organization             | **Implemented** | Controllers, Business Layer, Data Access Layer, and DTOs grouped by feature.                                                                              |
| File storage & email integration              | **Implemented** | `AWSSDK.S3` (Filebase-compatible options) and `MailKit` email service.                                                                                    |
| 3-tier architecture                           | **Implemented** | `Controllers` → `Business Layer` → `Data Access Layer` → `EF Core / SQL Server`.                                                                          |
| Interfaces & Dependency Injection             | **Implemented** | Applied across all controllers, business services, and data access classes (`IService` / `IData` interfaces registered in `Program.cs` with `AddScoped`). |
| Unit testing (`xUnit` + `Moq`)                | **In progress** | Unit tests covering `Categories` and `Auth` login; broader feature coverage is planned.                                                                   |
| Environment/secret management cleanup         | **Planned**     | Move any remaining scaffolded connection string references out of source code and rely consistently on configuration/User Secrets/environment variables.  |

---

## 💡 Key Highlights

- JWT Bearer Authentication with token validation (Issuer, Audience, Lifetime, Signature)
- Role-based authorization on protected endpoints (e.g., `Customer` role checks)
- Swagger UI with Bearer security scheme configured for testing protected endpoints
- **3-Tier Architecture** organized by feature: `Controllers` → `Business Layer` → `Data Access Layer`
- Full **Dependency Injection** across Controllers, Business Layer, and Data Access Layer using `IService` / `IData` interfaces registered in `Program.cs`
- Unit testing with **xUnit** and **Moq** (currently covering `Categories` and `Auth` login)
- Custom **ExceptionMiddleware** for centralized error handling
- CORS policy configured (`GameZoneApiCorsPolicy`)
- **39 EF Core entity classes** modeling games, users, purchases, friends, notifications, messages, events, reviews, and more
- **19 API controllers** organized into **12 feature folders** covering GET, POST, PUT, and DELETE endpoints
- Password hashing with **BCrypt.Net-Next**, email sending with **MailKit**, and S3-compatible file storage with **AWSSDK.S3**
- Environment variable support for the JWT signing key (`JWT_SECRET_KEY`)

---

## 📋 Table of Contents

- [Project Status](#-project-status)
- [Overview](#overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Database Design (ERD)](#-database-design-erd)
- [Security & Authentication](#-security--authentication)
- [API Reference](#-api-reference)
  - [Auth](#-auth)
  - [Categories](#-categories)
  - [Comments](#-comments)
  - [Companies](#-companies)
  - [Events](#-events)
  - [Feature](#-feature)
  - [Filtration](#-filtration)
  - [Friends](#-friends)
  - [Games](#-games)
  - [Installation](#-installation)
  - [Messages](#-messages)
  - [News](#-news)
  - [Notifications](#-notifications)
  - [PaymentMethods](#-paymentmethods)
  - [PurchasedGames](#-purchasedgames)
  - [Reviews](#-reviews)
  - [Users](#-users)
  - [Validation](#-validation)
  - [Wishlist](#-wishlist)
- [Middleware & Pipeline](#-middleware--pipeline)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [What I Learned](#-what-i-learned)

---

## Overview

**GameZone Backend** is the server-side API for a game marketplace and community platform developed as a portfolio and learning project (paired with a separate Angular frontend). Rather than a minimal CRUD demo, it models interconnected domain features — user accounts, game browsing and filtering, purchases, gifting, reviews, comments, direct messages, friend requests, installation tracking, and notifications.

The API is documented via Swagger/OpenAPI in development mode and uses JWT Bearer authentication with role-based authorization on protected endpoints. Unhandled runtime errors are caught by a custom `ExceptionMiddleware` in the HTTP pipeline.

---

## Architecture

The solution is organized into **5 projects** following a **3-tier architecture**:

```text
Controller (GameZoneBack)
        ↓
Business Layer
        ↓
Data Access Layer
        ↓
Entity Framework Core
        ↓
SQL Server
```

```text
Solution 'GameZoneBack' (5 projects)
│
├── 📦 Business Layer              → Business logic & service classes (grouped by feature)
├── 📦 Data Access Layer           → EF Core data access, DI helper & file storage (grouped by feature)
├── 📦 Models                      → Entities, DTOs, Enums, DbContext, Validation
│   ├── Data/
│   │   ├── enums/
│   │   └── GameMarketplaceContext.cs
│   ├── DTO/                       → Feature-grouped DTOs
│   ├── Entities/                  → 39 entity classes
│   └── Validation/
├── 📦 GameZoneBack (API Entry)    → Feature-grouped Controllers, Middleware, Program.cs
│   ├── Controllers/
│   ├── MiddleWare/
│   ├── appsettings.json
│   └── Program.cs
└── 📦 GameZone.Tests              → Unit tests (xUnit + Moq)
```

> **Dependency Injection:** All controllers, business services, and data access classes use interface-based constructor injection (`Controller` → `IService` → `Business Layer` → `IData` → `Data Access Layer`), registered with `AddScoped` in `Program.cs`. Unit test coverage (`xUnit` + `Moq`) is still expanding incrementally.

![Architecture](screenshots/Architecture.png)

---

## Project Structure

Each main layer is organized into feature folders (such as `Auth/`, `Categories/`, `Companies/`, `Events/`, `Games/`, `Messages/`, `News/`, `Notifications/`, `Purchases/`, `Reviews/`, `Users/`, and `Wishlist/`) to keep related files together and easier to navigate.

```text
GameZoneBack/
│
├── Controllers/                   # 19 controllers grouped into 12 feature folders
├── MiddleWare/
│   └── ExceptionMiddleware.cs     # Global exception handling
├── appsettings.json               # App config (development/non-secret settings)
├── GameZoneBack.http              # HTTP test file
└── Program.cs                     # DI registration & HTTP pipeline
```

---

## 🗃️ Database Design (ERD)

The database model contains **39 entity classes** representing the game marketplace and community domain, with relationships configured through Entity Framework Core (`GameMarketplaceContext`).

![ERD](screenshots/erd.png)

### Core Entity Groups

**🎮 Games Domain**

| Table                | Description                                                                          |
| -------------------- | ------------------------------------------------------------------------------------ |
| Games                | Core game records: name, description, price, discount, size, version, rating, status |
| Games_Types          | Game types (e.g. Action, RPG, Strategy)                                              |
| GameGenres           | Junction table linking games to genres                                               |
| GamesStatus          | Status lookup: Active, Inactive, Coming Soon                                         |
| GamesFeatures        | Junction: games linked to their features                                             |
| Features             | Reusable feature tags (e.g. Multiplayer, Cloud Save)                                 |
| GameLanguages        | Languages supported per game                                                         |
| Languages            | Language name and code lookup                                                        |
| GameDevices          | Devices a game is available on                                                       |
| Devices              | Device name and icon                                                                 |
| GamesVidsAndPictures | Media assets (videos and images) per game                                            |
| SystemRequirements   | Min/Recommended system specs per game                                                |
| RequirementTypes     | Lookup for requirement category names                                                |

**👤 Users & People Domain**

| Table              | Description                                                       |
| ------------------ | ----------------------------------------------------------------- |
| Users              | Platform accounts: username, password, picture, bio, status       |
| Person             | Personal details: name, DOB, country, email, phone, gender, grade |
| Grades             | User grade/level system                                           |
| GradePermissions   | Permissions tied to each grade level                              |
| Permissions        | Permission name definitions                                       |
| Employees          | Staff accounts with salary and status                             |
| Employees_Pictures | Profile picture paths for employees                               |
| PeopleStatus       | Active/Inactive/Banned status lookup                              |
| Users_Pictures     | Profile picture paths for users                                   |

**🛒 Commerce Domain**

| Table          | Description                                                            |
| -------------- | ---------------------------------------------------------------------- |
| PurchasedGames | Records of every game purchase with price, date, payment method        |
| PaymentMethods | Stored cards per user: card number, holder, expiry, type, default flag |
| CardTypes      | Card type lookup (Visa, Mastercard, etc.)                              |
| InstalledGames | Tracks which games a user has installed, download progress, version    |
| WishList       | Per-user wishlist entries with date added                              |

**🌐 Social Domain**

| Table               | Description                                              |
| ------------------- | -------------------------------------------------------- |
| FriendRequests      | Sent/received friend requests with status and timestamps |
| FriendRequestStatus | Status lookup: Pending, Accepted, Rejected, Blocked      |
| Messages            | Direct messages between users with read/delete flags     |
| Reviews             | Per-game user reviews with rating and comment            |
| Comments            | User comments on game pages                              |

**🔔 Notifications & Content Domain**

| Table               | Description                                                |
| ------------------- | ---------------------------------------------------------- |
| UserNotifications   | Per-user notifications with type, title, body, read status |
| GlobalNotifications | Platform-wide notifications created by employees           |
| NotificationTypes   | Notification category lookup                               |
| Event               | Time-limited game events with banner image and active flag |
| EventGame           | Junction: games linked to events with discount percentage  |
| Companies           | Publisher/developer companies with country and logo        |
| Countries           | Country name, phone code, and country code                 |

---

## 🔐 Security & Authentication

The API uses **JWT Bearer Authentication** with strict token validation enforced on every protected endpoint. All auth configuration is handled in `Program.cs` using `AddAuthentication().AddJwtBearer()`.

### JWT Configuration

```csharp
string Secretkey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? "";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,           // Token must come from "GameZoneApi"
            ValidateAudience = true,         // Token must target "GameZoneApiUsers"
            ValidateLifetime = true,         // Token must not be expired
            ValidateIssuerSigningKey = true, // Signature must match the secret key
            ValidIssuer = "GameZoneApi",
            ValidAudience = "GameZoneApiUsers",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Secretkey))
        };
    });
```

![JWT Auth Configuration](screenshots/1.png)

### Swagger Bearer Security Scheme

Swagger UI is configured to support JWT token authorization — allowing developers to authenticate directly inside the documentation interface using the **Authorize** button.

```csharp
options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Name = "Authorization",
    Type = SecuritySchemeType.Http,
    Scheme = "Bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Description = "Enter: Bearer {your JWT token}"
});
```

![Swagger JWT Security Setup](screenshots/2.png)

### HTTP Pipeline Order

The middleware pipeline is configured in the correct security-critical order:

```csharp
app.UseHttpsRedirection();
app.UseCors("GameZoneApiCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();
```

![HTTP Pipeline](screenshots/3.png)

> `UseAuthentication()` must always precede `UseAuthorization()`. The custom `ExceptionMiddleware` sits after auth but before controller routing to catch any runtime exceptions globally.

---

## 📡 API Reference

The full API is documented through **Swagger UI** and organized into **19 controllers** grouped into **12 feature folders**. Protected endpoints require a valid JWT Bearer token (shown by the 🔒 lock icon in Swagger).

---

### 🔑 Auth

Entry point for all users — register and log in to receive a JWT token.

![Auth & Categories & Comments APIs](screenshots/apis1.png)

| Method | Endpoint             | Description                            |
| ------ | -------------------- | -------------------------------------- |
| POST   | `/api/Auth/login`    | Authenticate user and return JWT token |
| POST   | `/api/Auth/Register` | Register a new user account            |

---

### 🗂️ Categories

| Method | Endpoint          | Description             |
| ------ | ----------------- | ----------------------- |
| GET    | `/api/Categories` | Get all game categories |

---

### 💬 Comments

Full CRUD for user comments on game pages.

| Method | Endpoint        | Description                |
| ------ | --------------- | -------------------------- |
| POST   | `/api/Comments` | Add a comment to a game    |
| GET    | `/api/Comments` | Get all comments           |
| DELETE | `/api/Comments` | Delete a comment           |
| PUT    | `/api/Comments` | Update an existing comment |

---

### 🏢 Companies

Publisher and developer company browsing with search and detail views.

| Method | Endpoint                      | Description                              |
| ------ | ----------------------------- | ---------------------------------------- |
| GET    | `/api/Companies`              | Get all companies                        |
| GET    | `/api/Companies/search`       | Search companies by name                 |
| GET    | `/api/Companies/details/{id}` | Get detailed info for a specific company |

---

### 🎪 Events

![Events, Feature & Filtration APIs](screenshots/apis2.png)

| Method | Endpoint      | Description                    |
| ------ | ------------- | ------------------------------ |
| GET    | `/api/Events` | Get all active platform events |

---

### ⭐ Feature

| Method | Endpoint       | Description                     |
| ------ | -------------- | ------------------------------- |
| GET    | `/api/Feature` | Get all available game features |

---

### 🔍 Filtration

Smart filtering endpoints that scope results to the authenticated user or a specific category/publisher.

| Method | Endpoint                         | Description                                |
| ------ | -------------------------------- | ------------------------------------------ |
| GET    | `/api/filtration/category/{Id}`  | Filter games by category ID                |
| GET    | `/api/filtration/publisher/{Id}` | Filter games by publisher/company ID       |
| GET    | `/api/filtration/user/section`   | Get games scoped to user's library section |
| GET    | `/api/filtration/user/wishlist`  | Filter games in the user's wishlist        |

---

### 👥 Friends

![Friends APIs](screenshots/apis3.png)

Friend management endpoints — requests, blocking, searching, and removal.

| Method | Endpoint                | Description                              |
| ------ | ----------------------- | ---------------------------------------- |
| GET    | `/api/Friends/requests` | Get all pending friend requests          |
| PUT    | `/api/Friends`          | Accept or respond to a friend request    |
| GET    | `/api/Friends`          | Get the authenticated user's friend list |
| DELETE | `/api/Friends`          | Remove a friend                          |
| POST   | `/api/Friends`          | Send a friend request                    |
| GET    | `/api/Friends/blocked`  | Get all blocked users                    |
| GET    | `/api/Friends/search`   | Search users by name or username         |
| GET    | `/api/Friends/{Id}`     | Get details of a specific friend         |

---

### 🎮 Games

![Games APIs](screenshots/apis4.png)

The largest and most feature-rich controller — covering every way a user can browse and discover games in the store.

| Method | Endpoint                            | Description                                   |
| ------ | ----------------------------------- | --------------------------------------------- |
| GET    | `/api/Games/NewGames`               | Get recently added games                      |
| GET    | `/api/Games/FiltrationNewGames`     | Filtered new games                            |
| GET    | `/api/Games/trending`               | Get trending games                            |
| GET    | `/api/Games/topSellers`             | Get top-selling games                         |
| GET    | `/api/Games/topSellersFiltration`   | Filtered top sellers                          |
| GET    | `/api/Games/public/store`           | Public store listing (no auth required)       |
| GET    | `/api/Games/user/store`             | Store listing personalized for logged-in user |
| GET    | `/api/Games/public/storeFiltration` | Filter the public store                       |
| GET    | `/api/Games/user/storeFiltration`   | Filter the user-personalized store            |
| GET    | `/api/Games/public/store/search`    | Search games in the public store              |
| GET    | `/api/Games/CommingSoon`            | Get upcoming / coming soon games              |
| GET    | `/api/Games/FiltrationCommingSoon`  | Filtered coming soon games                    |
| GET    | `/api/Games/free`                   | Get free-to-play games                        |
| GET    | `/api/Games/specialOffers`          | Get games with active discounts               |
| GET    | `/api/Games/category/{id}`          | Get games by category                         |
| GET    | `/api/Games/publisher/{id}`         | Get games by publisher                        |
| GET    | `/api/Games/hover/{id}`             | Get quick hover preview data for a game       |
| GET    | `/api/Games/details/{id}`           | Get full game detail page data                |
| GET    | `/api/Games/user/section`           | Get user's library organized by section       |

---

### 💾 Installation

![Installation, Messages, News & Notifications APIs](screenshots/apis5.png)

Track and manage game installations per user.

| Method | Endpoint           | Description                                          |
| ------ | ------------------ | ---------------------------------------------------- |
| POST   | `/api/Instalation` | Register a new game installation                     |
| PUT    | `/api/Instalation` | Update installation status (pause, resume, progress) |
| DELETE | `/api/Instalation` | Remove a game installation record                    |

---

### 📩 Messages

Direct messaging between users with read status updates and soft-delete support.

| Method | Endpoint                      | Description                                 |
| ------ | ----------------------------- | ------------------------------------------- |
| GET    | `/api/Messages`               | Get all messages for the authenticated user |
| POST   | `/api/Messages`               | Send a new message                          |
| GET    | `/api/Messages/user/{userId}` | Get conversation with a specific user       |
| PUT    | `/api/Messages/read/{userId}` | Mark all messages from a user as read       |
| PUT    | `/api/Messages/remove`        | Soft-delete a message (remove for sender)   |

---

### 📰 News

| Method | Endpoint           | Description                              |
| ------ | ------------------ | ---------------------------------------- |
| GET    | `/api/News/public` | Get public news feed (no auth required)  |
| GET    | `/api/News/user`   | Get personalized news for logged-in user |

---

### 🔔 Notifications

| Method | Endpoint                  | Description                                      |
| ------ | ------------------------- | ------------------------------------------------ |
| PUT    | `/api/Notifications/read` | Mark notifications as read                       |
| GET    | `/api/Notifications`      | Get all notifications for the authenticated user |

---

### 💳 PaymentMethods

![PaymentMethods, PurchasedGames & Reviews APIs](screenshots/apis6.png)

| Method | Endpoint                           | Description                                 |
| ------ | ---------------------------------- | ------------------------------------------- |
| GET    | `/api/PaymentMethods`              | Get all stored payment methods for the user |
| PUT    | `/api/PaymentMethods/default-card` | Set a card as the default payment method    |

---

### 🛒 PurchasedGames

Purchasing endpoints — buy, gift, view history, and manage favorites.

| Method | Endpoint                              | Description                              |
| ------ | ------------------------------------- | ---------------------------------------- |
| GET    | `/api/PurshasedGames`                 | Get all purchased games for the user     |
| GET    | `/api/PurshasedGames/{id}`            | Get details of a specific purchased game |
| GET    | `/api/PurshasedGames/history`         | Get full purchase history                |
| PUT    | `/api/PurshasedGames/favorite/add`    | Mark a purchased game as favorite        |
| PUT    | `/api/PurshasedGames/favorite/remove` | Remove a game from favorites             |
| POST   | `/api/PurshasedGames/purchase`        | Purchase a game                          |
| POST   | `/api/PurshasedGames/gift`            | Gift a purchased game to another user    |

---

### ⭐ Reviews

| Method | Endpoint       | Description                |
| ------ | -------------- | -------------------------- |
| POST   | `/api/Reviews` | Submit a review for a game |
| GET    | `/api/Reviews` | Get reviews                |
| DELETE | `/api/Reviews` | Delete a review            |
| PUT    | `/api/Reviews` | Update an existing review  |

---

### 👤 Users

![Users, Validation & Wishlist APIs](screenshots/apis7.png)

Account management — profile, credentials, password, and navbar state.

| Method | Endpoint                      | Description                                           |
| ------ | ----------------------------- | ----------------------------------------------------- |
| GET    | `/api/Users/profile`          | Get the authenticated user's profile                  |
| GET    | `/api/Users/dashboard`        | Get user dashboard data                               |
| GET    | `/api/Users/settings/profile` | Get editable profile settings                         |
| POST   | `/api/Users/deactivate`       | Deactivate the user account                           |
| PUT    | `/api/Users/password`         | Change the user's password                            |
| PUT    | `/api/Users/credentials`      | Update username or email                              |
| GET    | `/api/Users/navbar-state`     | Get notification/friend request counts for the navbar |

---

### ✅ Validation

Uniqueness validation endpoints to check email and username availability before form submission.

| Method | Endpoint                   | Description                                |
| ------ | -------------------------- | ------------------------------------------ |
| POST   | `/api/Validation/Email`    | Check if an email address is already taken |
| POST   | `/api/Validation/UserName` | Check if a username is already taken       |

---

### 💝 Wishlist

| Method | Endpoint               | Description                           |
| ------ | ---------------------- | ------------------------------------- |
| POST   | `/api/Wishlist/Add`    | Add a game to the wishlist            |
| DELETE | `/api/Wishlist/Remove` | Remove a game from the wishlist       |
| GET    | `/api/Wishlist`        | Get the authenticated user's wishlist |
| GET    | `/api/Wishlist/search` | Search within the wishlist            |

---

## ⚙️ Middleware & Pipeline

### ExceptionMiddleware

A custom middleware class registered in the HTTP pipeline to catch all unhandled runtime exceptions before they reach the client. Instead of exposing raw stack traces, it returns structured JSON error responses with appropriate HTTP status codes.

```
Request → HTTPS Redirect → CORS → Authentication → Authorization
       → ExceptionMiddleware → Controllers → Response
```

### CORS

CORS is configured with a named policy (`GameZoneApiCorsPolicy`) registered in `Program.cs`, allowing controlled cross-origin access for the frontend client.

### Swagger

Available only in the **Development** environment:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

---

## Tech Stack

| Layer              | Technology                                                |
| ------------------ | --------------------------------------------------------- |
| Language & Runtime | C# (.NET 8)                                               |
| Framework          | ASP.NET Core Web API                                      |
| ORM                | Entity Framework Core 8                                   |
| Database           | Microsoft SQL Server                                      |
| Authentication     | JWT Bearer Tokens                                         |
| Password Hashing   | BCrypt.Net-Next                                           |
| Validation         | FluentValidation & Data Annotations                       |
| Email              | MailKit                                                   |
| Object Storage     | AWSSDK.S3 (Filebase-compatible configuration)             |
| API Documentation  | Swagger / OpenAPI (Swashbuckle)                           |
| Testing            | xUnit & Moq                                               |
| Architecture       | 3-Tier (Controllers / Business Layer / Data Access Layer) |
| IDE                | Visual Studio                                             |

---

## Getting Started

### Prerequisites

- Windows OS (or any OS supporting .NET 8 SDK)
- Visual Studio 2022 or later (or .NET CLI)
- SQL Server (LocalDB or full instance)
- **.NET 8 SDK**

### Setup

1. **Clone the repository:**

   ```bash
   git clone https://github.com/ahmedmustaphamarnissi/GameZone-Backend.git
   cd GameZone-Backend
   ```

2. **Set the JWT secret key as an environment variable:**

   ```bash
   # Windows (PowerShell)
   $env:JWT_SECRET_KEY = "your-strong-secret-key-here"

   # Windows (CMD)
   set JWT_SECRET_KEY=your-strong-secret-key-here
   ```

3. **Configure the database connection string** (`DefaultConnection`) in `appsettings.json` (or User Secrets) to point to your SQL Server instance.

4. **Set up the database** matching `GameMarketplaceContext` (note: this repository does not currently include an EF Core `Migrations/` folder).

5. **Set the startup project** to `GameZoneBack` in Visual Studio.

6. **Build and run** — Swagger UI opens in Development mode.

7. **Authenticate in Swagger:** Click the **Authorize** button, register or log in via `/api/Auth/Register` and `/api/Auth/login`, then paste your JWT token as `Bearer {token}` to access protected endpoints.

8. **Run unit tests:**
   ```bash
   dotnet test GameZone.Tests/GameZone.Tests.csproj
   ```

---

## 🧠 What I Learned

- Modeling a relational domain with 39 EF Core entity classes and many-to-many relationships
- Implementing JWT Bearer authentication and role-based authorization in ASP.NET Core
- Configuring Swagger with a Bearer security scheme for authenticated endpoint testing
- Organizing a 3-tier solution into feature-based folders across multiple projects
- Writing a custom `ExceptionMiddleware` for centralized error handling
- Separating Business Layer and Data Access Layer responsibilities using interfaces
- Applying interface-based constructor dependency injection across an entire ASP.NET Core 3-tier backend
- Using mocking (`Moq`) with `xUnit` to unit test business logic without SQL Server
- Building interconnected API features (friends, messaging, notifications, purchasing/gifting, reviews, and wishlist)

---

<div align="center">

Built with ❤️ in Bizerte, Tunisia 🇹🇳

[![GitHub](https://img.shields.io/badge/GitHub-AhmedMustaphaMarnissi-181717?style=for-the-badge&logo=github)](https://github.com/AhmedMustaphaMarnissi)

</div>
