using CVSite.Business.Interfaces;
using CVSite.Business.Services;
using CVSite.Data;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Repositories;
using CVSite.Web.Authentication;
using CVSite.Web.Development;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

// Program.cs är applikationens startpunkt. Registrera alla beroenden före Build och konfigurera sedan HTTP-flödet.
// Seedning är ett särskilt CLI-kommando; argumentet ska inte tolkas som webbserverkonfiguration.
var seedDemoData = args.Contains("--seed-demo-data", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--seed-demo-data").ToArray());

// Kontrollera att registrerade beroenden och livstider är giltiga vid uppstart.
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateOnBuild = true;
    options.ValidateScopes = true;
});

// Läs anslutningen från appsettings. Ett tydligt fel vid start är bättre än en fråga mot okänd databas.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("The database connection string is missing.");

// AddDbContext registrerar en scoped kontext enligt EF Core. Alla repositories och Identity delar den inom begäran.
// Tutorial del 2 använder lazy-loading proxies; vi använder Include/ThenInclude som i föreläsning 1 för att välja relationerna explicit.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
// Samma befintliga DbContext hämtas som IUnitOfWork, så en SaveChanges sparar alla samordnade ändringar.
builder.Services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<ApplicationDbContext>());
// Data: registrera konkreta repositories bakom sina gränssnitt, så Business kan använda konstruktorinjektion.
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IProfileVisitRepository, ProfileVisitRepository>();
// Business: varje gränssnitt kopplas till sin tjänst. De flesta funktionsmetoder är fortfarande förberedda TODOs.
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IProfileVisitService, ProfileVisitService>();
builder.Services.AddScoped<IProfileExportService, ProfileExportService>();

// Identity tillhandahåller autentisering och standard-UI. Lokal e-postbekräftelse är avstängd eftersom
// e-posttjänst saknas, men unika e-postadresser och standardlösenordskontroller bevaras.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager<ActiveAccountSignInManager>();

// Ersätt endast den registrerade stamp-validatorn med vår utökning för VG3.
// ActiveAccountSecurityStampValidator anropar själv standardvalideringen för aktiva konton.
builder.Services.RemoveAll<ISecurityStampValidator>();
builder.Services.AddScoped<ISecurityStampValidator, ActiveAccountSecurityStampValidator>();

// Alla ändrande MVC-anrop måste ha antiforgery-token. Identitys Razor Pages har eget standardfilter.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
// Identitys sidor är Razor Pages och behöver därför också registreras och mappas.
builder.Services.AddRazorPages();

builder.Services.AddScoped<DevelopmentDataSeeder>();

var app = builder.Build();

// Dataseedning är ett uttryckligt utvecklarkommando och startar ingen webbserver.
if (seedDemoData)
{
    await using var scope = app.Services.CreateAsyncScope();
    try
    {
        // Spärra kommandot i andra miljöer innan seeder-tjänsten hämtas ur scopet.
        if (!app.Environment.IsDevelopment())
        {
            throw new InvalidOperationException("Demo seeding is available only in Development.");
        }

        await scope.ServiceProvider.GetRequiredService<DevelopmentDataSeeder>().SeedAsync();
    }
    catch (Exception exception)
    {
        // Ett misslyckat CLI-kommando ska ge ett begripligt fel och en exitkod som kan kontrolleras i terminalen.
        Console.Error.WriteLine($"Demo seeding failed: {exception.Message}");
        Environment.ExitCode = 1;
    }

    return;
}

// Utvecklaren får detaljerade fel lokalt. Övriga miljöer visar den gemensamma säkra felvyn.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Uppställningen motsvarar det vanliga MVC-flödet i Tutorial del 3. Routing väljer action och
// autentisering måste ske före auktorisering så att rätt identitet används vid behörighetskontroll.
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/Home/Error");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// MVC använder Controller/Action/valfritt ID. Identitys Razor Pages och lokala statiska filer mappas också.
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
