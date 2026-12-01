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


