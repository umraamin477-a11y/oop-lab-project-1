using Microsoft.EntityFrameworkCore;
using ScholarshipLedger.Data;
using ScholarshipLedger.Models;
using ScholarshipLedger.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<LedgerDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=scholarship.db"));
builder.Services.AddScoped<ILedgerService, LedgerService>();

var app = builder.Build();

// Create the database and seed pools + genesis block on first run
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ILedgerService>().InitializeAsync();
}

// Turn AppException into a clean JSON error: { "error": "..." }
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (AppException ex)
    {
        ctx.Response.StatusCode = ex.StatusCode;
        await ctx.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.UseDefaultFiles();   // serves wwwroot/index.html
app.UseStaticFiles();
app.MapControllers();
app.Run();
