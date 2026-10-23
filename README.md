# Programmeerimine2

Alexander Ehte

Jalgpalli ennustusmängu Web API. Iga `ApplicationDbContext`i `DbSet`i kohta on Features kaustas Get ja List päring koos handleriga. Kontrollerid päritakse `ApiControllerBase`ist ja küsivad andmeid MediatR kaudu.

## Käivitamine Visual Studios

Ava `KooliProjekt.sln`, sea käivitusprojektiks `KooliProjekt.WebAPI` ja käivita. Andmebaas on LocalDB (`KooliProjekt`). Esimene käivitus rakendab migratsiooni ja lisab algandmed.

## Päringud

- `GET /api/Users` ja `GET /api/Users/{id}`
- `GET /api/Teams` ja `GET /api/Teams/{id}`
- `GET /api/Tournaments` ja `GET /api/Tournaments/{id}`
- `GET /api/Matches` ja `GET /api/Matches/{id}`
- `GET /api/Predictions` ja `GET /api/Predictions/{id}`
- `GET /api/Scoreboards` ja `GET /api/Scoreboards/{id}`

`Get` kontrollib, et `id` ei oleks null ega nullist väiksem või sellega võrdne. Sellisel juhul on vastus `404 Not Found`. Kui mediaatori `Send()` tagastab nulli, sest sellise id-ga rida puudub, on vastus samuti `404`.

## Testid

```bash
dotnet test
```

Linuxil, kus LocalDB puudub, saab API käivitada SQLite peal:

```bash
UseSqlite=true ConnectionStrings__DefaultConnection="Data Source=kooliprojekt.db" dotnet run --project KooliProjekt.WebAPI
```
