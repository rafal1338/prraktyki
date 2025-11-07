using SurveyApp.Data; 
using Microsoft.EntityFrameworkCore; 
// === WAŻNE: Dodaj ten import dla JsonNamingPolicy ===
using System.Text.Json; 
// ===================================================

var builder = WebApplication.CreateBuilder(args);

// 1. Dodaj konfigurację CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200") 
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

// 2. Konfiguracja bazy danych
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                         ?? "Data Source=survey.db";

builder.Services.AddDbContext<SurveyDbContext>(options =>
    options.UseSqlite(connectionString)
);

// 3. Reszta serwisów
builder.Services.AddControllers() // <--- ZNAJDŹ TĘ LINIĘ
    // === I DODAJA TĘ LINIĘ ===
    .AddJsonOptions(options => 
    {
        // To automatycznie zmieni "Pages" na "pages" w wysyłanym JSON-ie
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
    // ========================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Budowanie aplikacji ---
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. Włącz CORS
app.UseCors("AllowAngularApp");

app.UseAuthorization();
app.MapControllers();

app.Run();