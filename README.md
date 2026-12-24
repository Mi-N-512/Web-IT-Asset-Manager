<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="IT Asset Manager: An ASP.NET Core MVC application for searching and managing IT assets and assigning Identity user roles.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512bd4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-6e7681" alt="ASP.NET Core">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a> ·
  <a href="#known-limitations">Known limitations</a>
</p>

An ASP.NET Core MVC application for searching and managing IT assets and assigning Identity user roles.

## See it in action

<p align="center">
  <img src="docs/images/demo.webp" width="760" alt="Animated walkthrough of the screens shown below">
</p>

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Home: The landing page. Its two photos are not in the repository, so a placeholder shows at the top."></td>
    <td align="center" width="50%"><img src="docs/screenshots/create.png" width="400" alt="Add an asset: Name, description, serial number, date and condition."></td>
  </tr>
  <tr>
    <td align="center"><b>Home.</b> The landing page. Its two photos are not in the repository, so a placeholder shows at the top.</td>
    <td align="center"><b>Add an asset.</b> Name, description, serial number, date and condition.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/list.png" width="400" alt="Assets: Each asset gets its own card."></td>
    <td align="center" width="50%"><img src="docs/screenshots/search.png" width="400" alt="Search: Find assets by ID, name or description."></td>
  </tr>
  <tr>
    <td align="center"><b>Assets.</b> Each asset gets its own card.</td>
    <td align="center"><b>Search.</b> Find assets by ID, name or description.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/users.png" width="400" alt="Manage users: IT managers can see everyone&#x27;s role and assets."></td>
  </tr>
  <tr>
    <td align="center"><b>Manage users.</b> IT managers can see everyone&#x27;s role and assets.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real pages, running on a local computer.
- The data came from a temporary local SQL Server database. All names, addresses and numbers in the pictures are made up.

</details>

## Main features

- Asset list/search by ID, name or description; create, details, edit and delete forms.
- Asset fields: name, description, serial number, purchase date, condition and creating-user ID.
- Identity registration/login/account pages and manager-only user listing/promotion and assets-by-user pages.
- Roles named ITManager, ITSupport and ITIntern; sign-in assigns ITSupport when neither manager nor support is present.

C#, ASP.NET Core 9, Entity Framework Core 9 and SQL Server. `Program.cs` configures the app. `Controllers/`, `Models/`, `Views/` implement MVC; `Areas/Identity/` contains account pages; `Data/Migrations/` includes Identity and asset migrations. The solution and project files are included.

## Build and run

### Setup and database initialization

Install the .NET 9 SDK and SQL Server or Windows SQL Server LocalDB. Run from the repository root:

```powershell
dotnet restore
Copy-Item appsettings.Local.example.json appsettings.Local.json
```

Edit ignored `appsettings.Local.json` with your database connection under `ConnectionStrings:DefaultConnection`. The example targets your own LocalDB using Windows authentication. Environment variable `ConnectionStrings__DefaultConnection` can override it.

```powershell
dotnet tool install --tool-path ./.tools dotnet-ef --version 9.0.1
./.tools/dotnet-ef database update
```

Apply migrations before using database pages. No real accounts, database files or asset datasets are bundled.

For first-time role initialization, temporarily set `InitializeRoles` to true. To optionally create your own manager, also supply `BootstrapAdmin:Email` and `BootstrapAdmin:Password` in ignored local configuration (environment equivalents use `__`). Use a strong password satisfying ASP.NET Identity rules. Start once after migrations, then set `InitializeRoles` false and remove bootstrap values. Role/database initialization is opt-in so ordinary startup does not contact SQL Server. An existing bootstrap email is not automatically promoted.

### Build and run

```powershell
dotnet build
dotnet run --no-launch-profile --urls http://localhost:5080
```

For local HTTP evaluation use the Development environment; configure normal ASP.NET HTTPS before any deployment. Identity requires confirmed accounts; the scaffold's local confirmation flow is present, but a production email sender is not configured.

### Good to know

- The committed migrations are older than the current model, so `dotnet-ef database update` stops with a "pending changes" message. Run `dotnet-ef migrations add SyncModel` first, then the update.

## Known limitations

This is a prototype with inconsistent authorization: details require roles and the user controller requires ITManager, while several asset actions are not role-protected. Promotion lacks an explicit antiforgery attribute. Edit binding can lose the creating-user ID. Production email delivery, strong authorization review and comprehensive validation remain necessary. The app requires SQL Server for database-backed behavior; the SQLite dependency is present but is not the configured provider.

<details>
<summary><b>Technical notes</b></summary>

### Verification and repairs

Restore/build passed with ten existing nullable-reference warnings. Home and login pages returned HTTP 200 in a temporary local process, with role initialization disabled and no database connection. No meaningful automated tests were included; Signing in, adding assets, searching and the user list were later tried by hand against a temporary SQL Server LocalDB database. Role changes, editing and deleting were not tried.

Repairs: removed the baked-in administrator identity/password and former connection settings/UserSecretsId; introduced ignored local JSON and environment configuration; made role seeding and optional administrator provisioning explicit. Application structure and migrations are preserved. Required vendored Bootstrap, jQuery and validation distributions and licenses are retained under wwwroot/lib; those dist directories are application dependencies, not disposable build output.

### Source preparation and security

Published as a clean snapshot. No original Git history was found for this application. Originals remain untouched. Only the new sanitized snapshot is published, with a GitHub noreply author; original commit hashes are not preserved. No existing remote history is rewritten.

Local environment files, old TLS certificates/private keys, personal account bindings, machine settings, dependency installations and build output are excluded. Configuration templates intentionally contain no working credentials. Supply resources belonging to you; discovered original credentials were never used. Only a credential's owner can revoke it. The presence of credential-shaped data does not establish that it is active.

</details>
