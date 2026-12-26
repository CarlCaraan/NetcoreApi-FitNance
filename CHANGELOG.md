# Changelog

Notable changes to the FitNance API. Versions follow [Semantic Versioning](https://semver.org).

## 1.0.0 - 2026-12-26

The first numbered version.

### Added

- Meal types from `Setup_MealType`, at `api/MealTypes`.
- Create, edit and delete for activity levels, fitness goals, food categories, serving units and meal types. A record that is in use cannot be deleted.
- Admins, listed in `Admin:Usernames`. Only admins can change the setup lists.
- `AddSetupTables` migration. It creates and fills only the setup tables that are missing or empty.
- API version in Swagger.

### Changed

- Setup lists also return the values used to calculate targets, such as `activityFactor` and `proteinPerKg`.
- Updating a profile also saves BMR and TDEE, which used to go out of date.

### Security

- Profiles now need a login, and users can open and change only their own profile and theme.
- `api/Auth/users` is for admins only and no longer returns password hashes.
- Removed a JWT key from a code comment. It is still in the git history, so **replace the key wherever it is used**.

### Known issues

- The stored procedures are not in the migrations, so a new database cannot calculate targets.
- The `AddSetupTables` migration has not been run on SQL Server yet.
