# FitTrack

Gym management system

Visitors register, buy a membership, browse the group class schedule and book sessions.
The administrator manages trainers, membership types and the class schedule. A user's "state"
(active membership, number of remaining sessions) changes through their own actions (booking/cancelling)
and also **on its own over time**: a background service periodically expires memberships whose term has
ended and, if the user has enabled it, renews them automatically, independently of any HTTP request.

**Key business rules:**
- A user can have at most one **active** membership at a time.
- A class can be booked only if the class has a free spot, the user has an active membership, and (if the
  membership type limits the number of sessions) the user has at least one session left.
- A successful booking decreases `BrojPreostalihTermina` (remaining sessions) by 1, unless the type is unlimited.
- Cancelling a booking, or the administrator cancelling an entire class, returns the session to the user.
- When `DatumIsteka` (expiry date) passes, the background service (`ClanarinaObnavljanjeService`) sets the
  status to `Istekla` (expired) and, if `AutoObnavljanje = true`, creates a new `Clanarina` (membership)
  of the same type.

## Architecture

Clean Architecture with four projects. Dependencies point toward the center (Domain depends on nothing):

```
FitTrack.Domain           → entities, enums, repository interfaces (no external dependencies)
FitTrack.Application       → CQRS commands/queries (MediatR), DTOs, FluentValidation validators
FitTrack.Infrastructure    → EF Core (SQL Server LocalDB), Identity, JWT, repository implementations,
                              background service
FitTrack.API                → controllers, middleware, wwwroot (frontend), composition root
```

**Mediator pattern (MediatR / CQRS)**: every use case is a `Command` (write) or a `Query` (read),
organized as a vertical slice in `Features/{Area}/{Commands,Queries}/{Operation}/` (request + handler +
validator together for readability). `ValidationBehavior` is a MediatR pipeline behavior that automatically
runs FluentValidation on every request before it reaches the handler.

**Repository + Unit of Work pattern**: `IRepository<T>` and specific repository interfaces
(`ITrenerRepository`, `ICasRepository`, ...) live in the Domain layer. The concrete EF Core implementations
are in Infrastructure. `UnitOfWork` brings all repositories together (lazy initialization) and exposes
`SaveChangesAsync()`.

**Advanced feature: `ClanarinaObnavljanjeService`** is a `BackgroundService`
(Microsoft.Extensions.Hosting). Independently of any HTTP request, it periodically goes through all active
memberships, marks them as expired once their term ends, and automatically creates a new membership if the
user enabled auto-renewal. The interval is configurable in `appsettings.json`
(`ClanarinaObnavljanje:IntervalMinuta`). The default is 2 minutes to make it easy to demonstrate; in
production this would run, for example, once a day.

**Middleware**: `GlobalExceptionMiddleware` catches `NotFoundException` (404), `BusinessRuleException`
(400, e.g. "the class is full") and FluentValidation's `ValidationException` (400, with a list of errors),
and turns them into consistent JSON responses.

## Tech stack

**Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server LocalDB,
ASP.NET Core Identity, JWT Bearer authentication, MediatR, FluentValidation, Scalar (API documentation)

**Frontend:** plain HTML/CSS/JavaScript (no framework), served by the API itself from the `wwwroot`
folder. No separate frontend server or CORS setup is needed.

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB, which comes with Visual Studio's "ASP.NET and web development" workload, so nothing
  extra needs to be installed
- Visual Studio 2022/2026 or any IDE with .NET support

### Setup

1. Open `FitTrack.slnx` in Visual Studio (or work from the terminal).
2. Create the configuration file: in the `FitTrack.API` folder, copy `appsettings.Example.json` and name
   the copy `appsettings.json`. (The real `appsettings.json` is not on GitHub because it contains the
   secret JWT key.)
   - The LocalDB connection string works without changes (`Server=(localdb)\mssqllocaldb;Database=FitTrackDb;...`).
   - Replace `Jwt:Key` with any secret string of at least 32 characters.
3. Run the API from Visual Studio (**https** profile) or from the terminal (from the root FitTrack folder):
   ```
   dotnet run --project FitTrack.API --launch-profile https
   ```
   The `FitTrackDb` database and all tables are created **automatically** on first run (the application
   applies EF Core migrations itself), so you don't need to run `dotnet ef database update` manually.
4. Open `https://localhost:7080` (or `http://localhost:5080`). The frontend loads automatically. The API
   documentation (Scalar) is at `/scalar/v1`.

   If the browser reports an HTTPS certificate problem, run `dotnet dev-certs https --trust` once.

On first run, the roles (`Administrator`, `Clan`) and an administrator account are created automatically:
- Email: `admin@gmail.com`
- Password: `admin1234`

### Project structure

```
FitTrack/
├── FitTrack.Domain/
│   ├── Entities/          (Trener, TipClanarine, Clanarina, Cas, Rezervacija)
│   ├── Enums/
│   └── Repositories/      (interfaces)
├── FitTrack.Application/
│   ├── Common/{Behaviors,Exceptions,Dtos}/
│   └── Features/{Treneri,TipoviClanarina,Casovi,Clanarine,Rezervacije}/{Commands,Queries}/
├── FitTrack.Infrastructure/
│   ├── Data/               (FitTrackContext)
│   ├── Identity/            (Korisnik)
│   ├── Repositories/
│   ├── Services/            (JwtTokenService)
│   └── BackgroundServices/  (ClanarinaObnavljanjeService)
├── FitTrack.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Handlers/
│   └── wwwroot/             (frontend: index, raspored, moje, admin)
```



-----------------------------------------------------------------------------------------------



# FitTrack

Sistem za upravljanje teretanom

Posetioci se registruju, kupuju članarinu, pregledaju raspored grupnih časova i rezervišu termine.
Administrator upravlja trenerima, tipovima članarina i rasporedom časova. "Stanje" korisnika (aktivna
članarina, broj preostalih termina) se menja i kroz njegove akcije (rezervacija/otkazivanje), i **samo
od sebe kroz vreme** — pozadinski servis periodično ističe članarine kojima je prošao rok i, ako je
korisnik to uključio, automatski ih obnavlja, nezavisno od bilo kog HTTP zahteva.



**Ključna poslovna pravila:**
- Korisnik u datom trenutku može imati najviše jednu **aktivnu** članarinu.
- Rezervacija časa je moguća samo ako: čas ima slobodno mesto, korisnik ima aktivnu članarinu, i (ako
  tip članarine ograničava broj termina) korisniku je ostao bar jedan termin.
- Uspešna rezervacija umanjuje `BrojPreostalihTermina` za 1 (ako tip nije neograničen).
- Otkazivanje rezervacije, kao i otkazivanje čitavog časa od strane administratora, vraća termin
  korisniku.
- Kad `DatumIsteka` prođe, pozadinski servis (`ClanarinaObnavljanjeService`) postavlja status na
  `Istekla`, i ako je `AutoObnavljanje = true`, sam kreira novu `Clanarinu` istog tipa.

## Arhitektura

Clean Architecture sa četiri projekta, zavisnosti idu ka centru (Domain nema
zavisnosti ni od čega):

```
FitTrack.Domain           → entiteti, enumi, repository interfejsi (bez spoljnih zavisnosti)
FitTrack.Application       → CQRS komande/upiti (MediatR), DTO-ovi, FluentValidation validatori
FitTrack.Infrastructure    → EF Core (SQL Server LocalDB), Identity, JWT, repository implementacije,
                              pozadinski servis
FitTrack.API                → kontroleri, middleware, wwwroot (frontend), kompozicioni koren
```

**Mediator pattern (MediatR / CQRS)** — svaki slučaj korišćenja je `Command` (upis) ili `Query`
(čitanje), organizovan kao vertikalna celina u `Features/{Oblast}/{Commands,Queries}/{Operacija}/`
(zahtev + handler + validator u istom fajlu radi preglednosti). `ValidationBehavior` je MediatR
pipeline koje automatski pokreće FluentValidation nad svakim zahtevom pre nego što stigne do
handlera.

**Repository + Unit of Work pattern** — `IRepository<T>` i specifični repository interfejsi
(`ITrenerRepository`, `ICasRepository`, ...) žive u Domain sloju; konkretne EF Core implementacije
su u Infrastructure. `UnitOfWork` objedinjuje sve repository-je (lenja inicijalizacija) i izlaže
`SaveChangesAsync()`.

**Napredna funkcionalnost: `ClanarinaObnavljanjeService`** — `BackgroundService`
(Microsoft.Extensions.Hosting) koji periodično, nezavisno od bilo kog HTTP zahteva, prolazi kroz sve
aktivne članarine, ističe im status kad prođe rok, i automatski kreira novu članarinu ako je korisnik
uključio automatsko obnavljanje. Interval je podesiv u `appsettings.json`
(`ClanarinaObnavljanje:IntervalMinuta`, podrazumevano 2 minuta radi lakšeg demonstriranja — u
produkciji bi ovo bilo npr. jednom dnevno). 

**Middleware** — `GlobalExceptionMiddleware` hvata `NotFoundException` (404), `BusinessRuleException`
(400, npr. "čas je popunjen") i FluentValidation `ValidationException` (400, sa listom grešaka),
pretvarajući ih u dosledne JSON odgovore.

## Tehnologije

**Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server LocalDB,
ASP.NET Core Identity, JWT Bearer autentifikacija, MediatR, FluentValidation, Scalar (API dokumentacija)

**Frontend:** čist HTML/CSS/JavaScript (bez frameworka), servira ga sâm API iz `wwwroot` foldera —
nema potrebe za posebnim frontend serverom ni CORS konfiguracijom.

## Pokretanje projekta

### Preduslovi

- .NET 10 SDK
- SQL Server LocalDB — dolazi automatski uz Visual Studio-ov "ASP.NET i veb development" workload,
  ništa dodatno nije potrebno instalirati
- Visual Studio 2022/2026 ili bilo koji IDE sa .NET podrškom

### Podešavanje

1. Otvori `FitTrack.slnx` u Visual Studio-u (ili radi iz terminala).
2. Napravi konfiguracioni fajl: u folderu `FitTrack.API` iskopiraj `appsettings.Example.json` i nazovi kopiju
   `appsettings.json`. (Pravi `appsettings.json` nije na GitHub-u jer sadrži tajni JWT ključ.)
   - Connection string za LocalDB radi bez izmena (`Server=(localdb)\mssqllocaldb;Database=FitTrackDb;...`).
   - `Jwt:Key` zameni bilo kojim tajnim nizom od barem 32 karaktera.
3. Pokreni API iz Visual Studio-a (profil **https**) ili iz terminala (iz root FitTrack foldera):
   ```
   dotnet run --project FitTrack.API --launch-profile https
   ```
   Baza `FitTrackDb` i sve tabele se prave **automatski** pri prvom pokretanju (aplikacija sama primenjuje
   EF Core migracije), pa nije potrebno ručno pokretati `dotnet ef database update`.
4. Otvori `https://localhost:7080` (ili `http://localhost:5080`); frontend se automatski učitava. API
   dokumentacija (Scalar) je na `/scalar/v1`.

   Ako browser prijavi problem sa HTTPS sertifikatom, jednom pokreni `dotnet dev-certs https --trust`.

Pri prvom pokretanju se automatski kreiraju uloge (`Administrator`, `Clan`) i administratorski nalog:
- Email: `admin@gmail.com`
- Lozinka: `admin1234`



### Struktura projekta

```
FitTrack/
├── FitTrack.Domain/
│   ├── Entities/          (Trener, TipClanarine, Clanarina, Cas, Rezervacija)
│   ├── Enums/
│   └── Repositories/      (interfejsi)
├── FitTrack.Application/
│   ├── Common/{Behaviors,Exceptions,Dtos}/
│   └── Features/{Treneri,TipoviClanarina,Casovi,Clanarine,Rezervacije}/{Commands,Queries}/
├── FitTrack.Infrastructure/
│   ├── Data/               (FitTrackContext)
│   ├── Identity/            (Korisnik)
│   ├── Repositories/
│   ├── Services/            (JwtTokenService)
│   └── BackgroundServices/  (ClanarinaObnavljanjeService)
├── FitTrack.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Handlers/
│   └── wwwroot/             (frontend: index, raspored, moje, admin)
```


