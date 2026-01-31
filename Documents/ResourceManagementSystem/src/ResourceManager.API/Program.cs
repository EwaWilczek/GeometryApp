using Microsoft.EntityFrameworkCore;
using ResourceManager.API.Data;
using ResourceManager.API.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Dodaj usługi do kontenera
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Resource Manager API",
        Version = "v1",
        Description = "API do zarządzania zasobami firmowymi",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Twoje Imię",
            Email = "twoj@email.pl"
        }
    });
});

// Dodaj DbContext z SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=resourcemanager.db"));

// Dodaj SignalR
builder.Services.AddSignalR();

// Dodaj CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Automatyczne utworzenie i migracja bazy danych
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated(); // Tworzy bazę jeśli nie istnieje
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Resource Manager API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.MapHub<SyncHub>("/synchub");

Console.WriteLine("========================================");
Console.WriteLine("Resource Manager API uruchomione!");
Console.WriteLine("Swagger: https://localhost:7001/swagger");
Console.WriteLine("API: https://localhost:7001/api");
Console.WriteLine("SignalR Hub: https://localhost:7001/synchub");
Console.WriteLine("========================================");

app.Run();
