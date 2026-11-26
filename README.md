# Útulek zvířat s virtuální adopcí

Webová aplikace ASP.NET Core MVC (.NET 10) pro útulek. Návštěvníci si prohlížejí zvířata k adopci, zákazníci si je mohou virtuálně adoptovat, zaměstnanci a administrátor spravují data v oblasti Admin.

## Architektura

| Projekt | Vrstva | Obsah |
|---|---|---|
| `UTB.Utulek.Domain` | Domain | entity, výčty (`Gender`, `UserRole`), validační atribut, rozhraní repozitářů, `IApplicationUser`, `IAuthManager`, `IImageStorage` |
| `UTB.Utulek.Application` | Application | služby (`IAnimalAppService`, `ISpeciesAppService`, `IAnimalUpdateAppService`, `IVirtualAdoptionAppService`, `IUserAppService`, `IAuthService`, `ICurrentUserService`), ViewModely |
| `UTB.Utulek.Infrastructure` | Infrastructure | EF Core (`UtulekDbContext`), migrace, seed přes `HasData`, repozitáře, `ImageStorage`, Identity (`ApplicationUser`, `AuthManager`) |
| `UTB.Utulek.Web` | Presentation | MVC kontrolery a pohledy, Areas Admin, Security a Customer |

`UserManager`, `SignInManager` a `RoleManager` se používají jen v Infrastructure. Web a Application pracují s rozhraními z Domain. Kontrolery používají jen služby z Application. Přístup bez oprávnění vrací 404.

## Požadavky

- .NET 10 SDK
- MySQL 8
- Visual Studio 2022+ nebo VS Code

## Spuštění

1. Naklonuj repozitář a otevři `UTB.Utulek.slnx`.
2. V projektu `UTB.Utulek.Web` vytvoř soubor `appsettings.Development.json` (je v `.gitignore`):

   ```json
   {
     "ConnectionStrings": {
       "MySQL": "server=localhost;port=3306;database=utulek;user=root;password=TVOJE_HESLO"
     }
   }
   ```

3. Vytvoř databázi: v Package Manager Console nastav jako výchozí projekt `UTB.Utulek.Infrastructure` a spusť `Update-Database`. Migrace se nespouštějí automaticky při startu aplikace. Vytvoří i role a výchozího administrátora (v seedu je jen hash hesla).
4. Spusť projekt `UTB.Utulek.Web`.

## Role a přihlášení

| Role | Oprávnění |
|---|---|
| Admin | vše v Area Admin: zvířata, druhy, novinky, adopce a uživatelé (bez změny hash hesla) |
| Manager | správa zvířat, druhů, novinek a adopcí (bez správy uživatelů) |
| Customer | prohlížení zvířat, vlastní virtuální adopce (každý nově registrovaný uživatel) |

Přihlašovací údaje výchozího administrátora předá autor vyučujícímu zvlášť.

## Co je hotové

- vícevrstvá architektura, entity, EF Core Code-First, migrace, generický Repository pattern
- Identity jen v Infrastructure: registrace, přihlášení, role Admin / Manager / Customer, navigační property `VirtualAdoption.User`
- Area Security (registrace, přihlášení), Area Customer (virtuální adopce zákazníka), Area Admin (zvířata, druhy, novinky o zvířatech, adopce včetně editace a uživatelé bez změny hash hesla)
- veřejná úvodní stránka se zvířaty a detail zvířete s novinkami, upload fotografií, vlastní validační atribut `NotInFuture`

## Plánováno

- logování a unit testy
