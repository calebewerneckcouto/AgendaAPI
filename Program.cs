using Microsoft.EntityFrameworkCore;
using AgendaAPI.Data;
using AgendaAPI.Repositories;
using AgendaAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Agenda API",
        Version = "v1",
        Description = "API para gerenciamento de compromissos"
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure Database with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    connectionString = "Host=localhost;Port=5432;Database=agendadotnet;Username=postgres;Password=admin;";
}

Console.WriteLine($"🔗 Connection String: {connectionString}");

builder.Services.AddDbContext<AgendaContext>(options =>
    options.UseNpgsql(connectionString));

// REGISTRE O REPOSITÓRIO - LINHA CRÍTICA ADICIONADA
builder.Services.AddScoped<ICompromissoRepository, CompromissoRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Agenda API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Verificação simples do banco
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<AgendaContext>();
        var canConnect = await context.Database.CanConnectAsync();
        Console.WriteLine(canConnect ? "✅ Banco de dados conectado!" : "❌ Não foi possível conectar ao banco");
        
        if (canConnect)
        {
            var count = await context.Compromissos.CountAsync();
            Console.WriteLine($"📊 Total de compromissos: {count}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️  Aviso: {ex.Message}");
    }
}

// Rota de teste
app.MapGet("/", () => new
{
    Status = "Agenda API Online ✅",
    Message = "API de compromissos funcionando!",
    Swagger = "/swagger",
    DateTime = DateTime.Now,
    Endpoints = new[] {
        "GET    /api/compromissos",
        "GET    /api/compromissos/{id}",
        "POST   /api/compromissos",
        "PUT    /api/compromissos/{id}",
        "DELETE /api/compromissos/{id}",
        "PATCH  /api/compromissos/{id}/concluir",
        "GET    /api/compromissos/proximos"
    }
});

app.MapGet("/health", () => "Healthy");

app.Run();