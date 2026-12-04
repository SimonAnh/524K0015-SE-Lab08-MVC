using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Data;
var builder = WebApplication.CreateBuilder(args);
var useSqlite = builder.Configuration["DatabaseProvider"] == "Sqlite";
builder.Services.AddDbContext<SchoolContext>(options => {
    if(useSqlite) options.UseSqlite(builder.Configuration.GetConnectionString("SchoolDBConnectionString"));
    else options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolDBConnectionString"));
});
builder.Services.AddControllersWithViews();
var app = builder.Build();
if (args.Contains("--initialize-demo")) {
    if (!useSqlite) throw new InvalidOperationException("Demo initialization requires DatabaseProvider=Sqlite; it does not initialize a SQL Server database.");
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    await db.Database.EnsureCreatedAsync();
    await DemoData.SeedAsync(db);
    return;
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status="ok", student="524K0015" }));
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
