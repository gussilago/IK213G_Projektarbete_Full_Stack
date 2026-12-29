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

// Web: Starts the app and connects Web, Business and Data. Demo seeding runs through its own
// command.
// Methods/Teknik: MVC, Identity and Dependency Injection.
// Web: Här startar vi appen och kopplar ihop Web, Business och Data.
// Teknik: MVC, Identity och Dependency Injection.
// Vi kör demoseedningen med ett eget kommando.
var seedDemoData = args.Contains("--seed-demo-data", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--seed-demo-data").ToArray());

// Check the registered dependencies and their lifetimes at startup.
// Kontrollera att registrerade beroenden och livstider är giltiga vid uppstart.
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateOnBuild = true;
    options.ValidateScopes = true;
});

// Read the connection from appsettings. A clear startup error is better than querying an unknown
// database.
// Läs anslutningen från appsettings. Ett tydligt fel vid start är bättre än en fråga mot okänd databas.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (connectionString == null)
{
    throw new InvalidOperationException("The database connection string is missing.");
}

// LocalDB uses this folder to find App_Data in the unpacked project.
// LocalDB använder den här mappen för att hitta App_Data i det uppackade projektet.
AppDomain.CurrentDomain.SetData("DataDirectory", builder.Environment.ContentRootPath);

// Methods/Teknik: AddDbContext registers one scoped context. Dependency Injection gives the same
// instance to all repositories and Identity during a request. As in tutorial parts 2 and 3, Lazy
// Loading uses proxies to get virtual links the first time we use them.
// AddDbContext registrerar en scoped kontext enligt EF Core. Alla repositories och Identity delar den inom begäran.
// TEKNIK lazy loading – som i tutorial del 2 och 3 används proxies för att ladda virtuella navigationsegenskaper vid första åtkomsten.
// TEKNIK dependency injection – AddDbContext registrerar kontexten så att repositories och Identity får samma scoped instans genom sina konstruktorer.
builder.Services.AddDbContext<ApplicationDbContext>(options => options
    .UseLazyLoadingProxies()
    .UseSqlServer(connectionString));
// Methods/Teknik: Unit of Work uses the existing DbContext so one SaveChanges saves all related
// changes. A new DbContext per repository would track changes separately.
// Samma befintliga DbContext hämtas som IUnitOfWork, så en SaveChanges sparar alla samordnade ändringar.
// TEKNIK Unit of Work – registreringen hämtar den befintliga kontexten ur scopet. En ny DbContext per repository skulle ge separata ändringsspårningar.
builder.Services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<ApplicationDbContext>());
// Data: Register repositories by their interfaces so Business can receive them through its
// constructors.
// Data: registrera konkreta repositories bakom sina gränssnitt, så Business kan använda konstruktorinjektion.
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IProfileVisitRepository, ProfileVisitRepository>();
// Business: Register each service by its interface so Web can use it through constructor
// injection.
// Business: varje gränssnitt kopplas till sin tjänst så att Web kan anropa affärslogiken genom konstruktorinjektion.
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IProfileVisitService, ProfileVisitService>();
builder.Services.AddScoped<IProfileExportService, ProfileExportService>();

// Identity handles sign-in and supplies the standard pages. We do not have a local email service,
// so local email confirmation is off. Unique emails and the usual password checks still apply.
// Identity tillhandahåller autentisering och standard-UI. Lokal e-postbekräftelse är avstängd eftersom
// e-posttjänst saknas, men unika e-postadresser och standardlösenordskontroller bevaras.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager<ActiveAccountSignInManager>();

// Replace the registered stamp validator with ours. ActiveAccountSecurityStampValidator still
// calls the standard check for active accounts. Sign-in and cookie checks use IsActive so old
// cookies cannot let deactivated users back in.
// Ersätt endast den registrerade stamp-validatorn med vår utökning för VG3.
// ActiveAccountSecurityStampValidator anropar själv standardvalideringen för aktiva konton.
// VG3: Identitys inloggnings- och cookievalidering kontrollerar IsActive så att avaktiverade användare avvisas även med gamla cookies.
builder.Services.RemoveAll<ISecurityStampValidator>();
builder.Services.AddScoped<ISecurityStampValidator, ActiveAccountSecurityStampValidator>();

// MVC requests that change data need an antiforgery token. Identity Razor Pages have their own
// standard filter.
// Methods/Teknik: The check compares the form token with the server cookie. It helps stop another
// website from sending an unwanted POST.
// Alla ändrande MVC-anrop måste ha antiforgery-token. Identitys Razor Pages har eget standardfilter.
// TEKNIK antiforgery – skyddet jämför formulärets token med serverns cookie vid ändrande anrop. Det motverkar att en annan webbplats skickar en oönskad POST.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
// Identity uses Razor Pages, so we also have to register and map them.
// Identitys sidor är Razor Pages och behöver därför också registreras och mappas.
builder.Services.AddRazorPages();

builder.Services.AddScoped<DevelopmentDataSeeder>();

var app = builder.Build();

// Seeding is a development command that runs without starting the web server.
// Dataseedning är ett uttryckligt utvecklarkommando och startar ingen webbserver.
if (seedDemoData)
{
    await using var scope = app.Services.CreateAsyncScope();
    try
    {
        // Block the command in other environments before getting the seeder from the scope.
        // Spärra kommandot i andra miljöer innan seeder-tjänsten hämtas ur scopet.
        if (!app.Environment.IsDevelopment())
        {
            throw new InvalidOperationException("Demo seeding is available only in Development.");
        }

        await scope.ServiceProvider.GetRequiredService<DevelopmentDataSeeder>().SeedAsync();
    }
    catch (Exception exception)
    {
        // A failed command should show a clear error and give an exit code we can check in the
        // terminal.
        // Ett misslyckat CLI-kommando ska ge ett begripligt fel och en exitkod som kan kontrolleras i terminalen.
        Console.Error.WriteLine($"Demo seeding failed: {exception.Message}");
        Environment.ExitCode = 1;
    }

    return;
}

// Developers see detailed errors locally. Other environments show the shared error page.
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

// This follows the MVC setup in tutorial part 3. Routing picks the action. Authentication runs
// before authorization so access checks use the right identity.
// Uppställningen motsvarar det vanliga MVC-flödet i Tutorial del 3. Routing väljer action och
// autentisering måste ske före auktorisering så att rätt identitet används vid behörighetskontroll.
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/Home/Error");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// MVC uses Controller/Action/optional ID. We also map Identity Razor Pages and local static files.
// MVC använder Controller/Action/valfritt ID. Identitys Razor Pages och lokala statiska filer mappas också.
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
