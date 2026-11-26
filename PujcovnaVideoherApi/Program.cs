using PujcovnaVideoherApi.Repositories;
using PujcovnaVideoherApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();//najde všechny kontrolery
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();//vygeneruje popis API

builder.Services.AddSingleton<IAuthorRepository, InMemoryAuthorRepository>();
builder.Services.AddScoped<AuthorService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())//pokud běží jen v developmentu
{
    app.MapOpenApi(); // /openapi/v1.json
    app.MapScalarApiReference();
}

app.UseHttpsRedirection(); // http -> https

app.UseAuthorization(); // zatim nic nedělá

app.MapControllers(); // URL -> pošle to správné metodě kontroleru

//Middleware - požadavek od uživatele -> stanoviště (upravit, zahodit, poslat dál) -> stanoviště -> controller (správná metoda) ===> vrátí výsledek

app.Run(); //běž a čekej na požadavky


