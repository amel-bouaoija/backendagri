using AgriBackendClean.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Configuration de la base de données
builder.Services.AddDbContext<AgriAssistantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔧 CORS pour autoriser le frontend React
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:5173") // adapte si ton frontend est ailleurs
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// 🔧 Services HTTP pour les appels externes (OpenAI, météo, etc.)
builder.Services.AddHttpClient();

// 🔧 Swagger pour la documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔧 Ajout des contrôleurs MVC
builder.Services.AddControllers();

var app = builder.Build();

// 🔧 Middleware de développement
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔧 Pipeline HTTP
app.UseRouting();               // Active le routage
app.UseCors("AllowFrontend");   // Applique la politique CORS
app.UseHttpsRedirection();      // Redirige vers HTTPS
app.UseAuthorization();         // Gère l'autorisation

// 🔧 Routing des contrôleurs
app.MapControllers();

// 🔧 Exemple de route GET (optionnelle)
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

// 🔧 Modèle temporaire (à déplacer dans Models/ si utilisé)
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
