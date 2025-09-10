using Application;
using Data;
using Domain.entities;
using Microsoft.EntityFrameworkCore;
using WebApi.hubs;
using WebApi.Realtime;

var builder = WebApplication.CreateBuilder(args);

const string AllowAngularDev = "AllowAngularDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AllowAngularDev, p =>
        p.WithOrigins("http://localhost:4200")   // your Angular dev server
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()                     // needed if you use cookies/auth
    );
});

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ProdutosDb"));
builder.Services.AddScoped<IProductNotifier, SignalRProductNotifier>();
// Add your real provider if needed:
// opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
builder.Services.AddScoped<IProdutoService, ProdutoService>();

builder.Services.AddSignalR();



// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// builder.Services.AddCors(options =>
// {
//     options.AddDefaultPolicy(p =>
//         p.AllowAnyHeader().AllowAnyMethod().AllowCredentials().SetIsOriginAllowed(_ => true));
// });

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors(AllowAngularDev);

app.UseSwagger();
app.UseSwaggerUI();



app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


// === Minimal APIs for /api/produto ===
var produtoGroup = app.MapGroup("/api/produto").WithTags("Produto");

// POST /api/produto/{clienteId}
produtoGroup.MapPost("{clienteId}", async (
    string clienteId,
    Produto produto,                 // body is bound automatically
    IProdutoService svc) =>
{
    if (string.IsNullOrWhiteSpace(clienteId))
        return Results.BadRequest("clienteId é obrigatório.");

    var novo = await svc.AdicionarAsync(clienteId, produto);
    return Results.Created($"/api/produto/{clienteId}/{novo.Id}", novo);
})
.Produces<Produto>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest)
.WithName("AdicionarProduto")
.WithOpenApi();

// GET /api/produto/{clienteId}
produtoGroup.MapGet("{clienteId}", async (
    string clienteId,
    IProdutoService svc) =>
{
    if (string.IsNullOrWhiteSpace(clienteId))
        return Results.BadRequest("clienteId é obrigatório.");

    var lista = await svc.ListarPorClienteAsync(clienteId);
    return Results.Ok(lista);
})
.Produces<List<Produto>>()
.Produces(StatusCodes.Status400BadRequest)
.WithName("ListarProdutosPorCliente")
.WithOpenApi();

// SignalR hub
app.MapHub<ProdutoHub>("/hubs/produto");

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

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
