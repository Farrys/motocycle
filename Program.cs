using Microsoft.EntityFrameworkCore;
using MotoVektor.Data;
using MotoVektor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<CatalogService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    EnsureApplicationSchema(db);
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void EnsureApplicationSchema(ApplicationDbContext db)
{
    var schemaPath = Path.Combine(AppContext.BaseDirectory, "sql", "schema.sql");

    if (!File.Exists(schemaPath))
    {
        schemaPath = Path.Combine(Directory.GetCurrentDirectory(), "sql", "schema.sql");
    }

    if (!File.Exists(schemaPath))
    {
        throw new FileNotFoundException("Schema file not found.", schemaPath);
    }

    var sql = File.ReadAllText(schemaPath);
    db.Database.ExecuteSqlRaw(sql);
}
