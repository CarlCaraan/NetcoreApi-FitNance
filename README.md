# FitNance API

The ASP.NET Core API for FitNance, an app for planning meals, reaching fitness goals and keeping an eye on savings.

The website is in a separate repository: [FitNance](https://github.com/CarlCaraan/FitNance).

**Current version:** 1.0.0. See the [changelog](CHANGELOG.md).

## Requirements

- .NET SDK 10
- SQL Server

## Set up

1. Create `FitNance/appsettings.json`. Git ignores this file because it holds secrets.

   ```json
   {
     "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } },
     "AllowedHosts": "*",
     "ConnectionStrings": {
       "FitNanceConnection": "Server=YOUR_SERVER;Database=FitNance;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Key": "A_LONG_RANDOM_SECRET_OF_AT_LEAST_32_CHARACTERS",
       "Issuer": "FitNance",
       "Audience": "FitNanceAngular",
       "ExpiresInMinutes": 60
     },
     "Admin": { "Usernames": [] }
   }
   ```

2. Prepare the database. See [Database](#database).
3. Start the API:

   ```bash
   dotnet run --project FitNance --launch-profile https
   ```

The API runs at `https://localhost:7114`. Swagger is at `https://localhost:7114/swagger`.

Never commit a real password or JWT key, not even in a comment. In production, set them as environment variables, such as `Jwt__Key` and `ConnectionStrings__FitNanceConnection`.

## Endpoints

Every endpoint needs a JWT, except register and login.

| Endpoint | What it does | Who can use it |
| --- | --- | --- |
| `POST api/Auth/register`, `POST api/Auth/login` | Create an account, get a token | Everyone |
| `GET api/Auth/profile` | Username, and whether the user is an admin | Any user |
| `GET api/Auth/users` | List accounts, without passwords | Admins |
| `api/ProfileSetup` | Calculate targets and finish the first setup | Any user |
| `api/Profile` | Read and update a profile | Its owner |
| `api/UserTheme` | Read and update a theme | Its owner |
| `api/Settings/change-password` | Change password | Any user |
| `api/Food` | List foods; add, edit and delete your own | Any user |
| `api/MealPlan` | Manage your own meal plans | Any user |
| `api/ActivityLevel`, `api/NutritionGoals`, `api/FoodCategories`, `api/ServingUnits`, `api/MealTypes` | Setup lists | Read: any user. Change: admins |

## Admins

Admins are listed by username in `Admin:Usernames`. An empty list means there are no admins.

1. Register the account first. A listed username cannot be registered.
2. Add it to `Admin:Usernames` in `appsettings.json`, or set `Admin__Usernames__0` in production.
3. Restart the API.

## Database

| Table | Holds |
| --- | --- |
| `UserLogin` | Accounts and hashed passwords |
| `UserProfile` | Body details, goal, finances and daily targets |
| `UserTheme` | Theme mode and colors |
| `Master_Food` | System foods (`UserId` is `D`) and foods added by users |
| `MealPlan_H`, `MealPlan_D` | Meal plans and the foods in them |
| `Setup_ActivityLevel`, `Setup_NutritionGoals` | Values used to calculate the targets |
| `Setup_FoodCategory`, `Setup_ServingUnit`, `Setup_MealType` | Choices shown in forms |

The targets are calculated by stored procedures, starting with `PROC_ProfileSetupResult`. **The procedures are not in the migrations**, so a new database needs them restored from a backup.

### Migrations

```bash
dotnet ef database update --project FitNance
```

Back up the database first. If the tables came from the original SQL schema and `__EFMigrationsHistory` is empty, `InitialCreate` fails because the tables already exist. Record it as applied, then run the update:

```sql
INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
VALUES ('20261004022515_InitialCreate', '10.0.11');
```

## Tests

```bash
dotnet test FitNance/FitNance.Tests/FitNance.Tests.csproj
```

The tests use an in-memory database. They do not run the stored procedures or the migrations.

## Release a version

Versions follow [Semantic Versioning](https://semver.org). Use the same number for the API and the website when they are released together.

1. Change `<Version>` in `FitNance/FitNance.csproj`. Swagger shows this number.
2. Add the changes to `CHANGELOG.md`, and update the version at the top of this file.
3. After the changes are merged, tag them: `git tag v1.0.0`, then `git push origin v1.0.0`.

Pushing to `master` runs the tests. It does not deploy, because the deployment workflow's push trigger is turned off.

## License

[MIT](LICENSE.txt)
