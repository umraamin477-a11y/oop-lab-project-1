using FintechEducation2.Data;
using FintechEducation2.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MySQL connection string appsettings.json se uthate hain
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection appsettings.json mein nahi mili.");

// Database (MySql.EntityFrameworkCore provider: UseMySQL, SQL capital mein)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

// Score calculator service
builder.Services.AddScoped<ScoreCalculator>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
        
builder.Services.AddOpenApi();

// CORS: frontend ko API call karne ki ijazat (development ke liye khula rakha hai)
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "FinTech Education API"));
}

// Development mein HTTPS redirect band hai, warna frontend ki request CORS mein fail ho sakti hai
// app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();