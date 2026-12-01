using FitTrack.API.Middleware;
using FitTrack.API.OpenApi;
using FitTrack.Application;
using FitTrack.Infrastructure;
using FitTrack.Infrastructure.Data;
using FitTrack.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApplication();    //on skenira samo FitTrack.Application pa mi za one handlere u APIju treba i ovaj Services.AddMediatR jer kombinuju Domain i Identity podatke (Application sloj ne sme da zavisi od Infrastructure).
builder.Services.AddInfrastructure(builder.Configuration);


builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services.AddCors(options =>
{
    // Frontend  sa istog origina (wwwroot), ali CORS ostavljamo otvoren sko se API testira sa nekog drugog porta/alata Swagger/Scalar, Postman.
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // na /scalar/v1
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseDefaultFiles();    // index.html
app.UseStaticFiles();      // html,css,js oz wwwroot

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

await SeedAsync(app);

app.Run();

static async Task SeedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<FitTrackContext>();
    await context.Database.MigrateAsync();

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var uloga in new[] { "Administrator", "Clan" })
    {
        if (!await roleManager.RoleExistsAsync(uloga))
        {
            await roleManager.CreateAsync(new IdentityRole(uloga));
        }
    }

    var userManager = services.GetRequiredService<UserManager<Korisnik>>();
    const string adminEmail = "admin@gmail.com";
    if (await userManager.FindByEmailAsync(adminEmail) is null)
    {
        var admin = new Korisnik
        {
            UserName = adminEmail,
            Email = adminEmail,
            Ime = "Admin",
            Prezime = "FitTrack",
            EmailConfirmed = true
        };

        var rezultat = await userManager.CreateAsync(admin, "admin1234");
        if (rezultat.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Administrator");
        }
    }
}
