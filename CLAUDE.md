# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

A todo app: an ASP.NET Core minimal API (`api/`, .NET 10, EF Core) with an Angular 22 frontend (`client/`), backed by Azure SQL.

## Commands

API, from `api/`:

```bash
dotnet run                             # http://localhost:5168
dotnet build
dotnet ef migrations add <Name>
dotnet ef database update              # changes the Azure database, see below
```

Client, from `client/`. The Angular CLI is not installed globally, so use the npm scripts or `npx ng`:

```bash
npm start                              # http://localhost:4200, needs the API running for data
npm run build
npm test -- --watch=false
npm test -- --watch=false --include='**/todo-api.spec.ts'     # one file
npm test -- --watch=false --filter 'should be created'        # by test name
npx prettier --check src
```

There are no API tests and no linter.

## Architecture

**Request path in development:** the client only calls relative `/api/...` URLs. `ng serve` forwards them to the API using `client/src/proxy.conf.json`, so there is no CORS setup. The proxy target must match the port in `api/Properties/launchSettings.json`. Restart `npm start` after changing the proxy file.

**Database:** there is no local database. `DefaultConnection` in `api/appsettings.json` points at Azure SQL, so running the API locally or applying a migration affects that shared database. The connection string has no password: `Active Directory Default` uses the developer's `az login`. The database is serverless, so the first connection after it pauses can be slow, and the server firewall must allow the developer's IP. Migrations are SQL Server specific and are not applied at startup.

**API:** `Program.cs` holds the startup code, the endpoint handlers (`TodoEndpoints`) and the request records. Handlers return `TypedResults`. Request records carry DataAnnotations, which `AddValidation()` enforces, so invalid input gets a 400 before reaching the handler.

**Client data flow:** `TodoList` owns the list through `httpResource`. All writes go through the `TodoApi` service, followed by `todos.reload()`. `AddTodo` does not touch the list; it emits `added` and `TodoList` reloads.

**Kept in sync by hand:**

- The `Todo` interface in `client/src/app/todo-api.ts` mirrors `api/Todo.cs` (camelCase in JSON).
- The 200-character title limit appears in the `TodoContext` model, both request records and the `AddTodo` form.

## Angular conventions

The client uses current Angular APIs: standalone components, signals, `@if`/`@for`, `inject()`, `@Service()` and Signal Forms (`@angular/forms/signals`). Do not introduce NgModules, `*ngIf`/`*ngFor`, `FormGroup` or `ngModel`.

In Signal Forms, `todoForm.title` is the field (for `[formField]`) and `todoForm.title()` is its state. Likewise, `todoForm` is the form and `todoForm()` is the form's state.
