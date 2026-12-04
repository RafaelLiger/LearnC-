using Microsoft.EntityFrameworkCore;
using TarefasAPI.Data;
using TarefasAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

string? stringConexao = builder.Configuration.GetConnectionString("StringConexaoBanco");

if(stringConexao is null)
{
    throw new Exception("A string de conexão não foi definida no appsettings");
}

builder.Services.AddDbContext<TarefasAPIContext>
(
    option => option.UseNpgsql(stringConexao)
);

//Adiçao dos repositórios ID
builder.Services.AddScoped<CategoriaRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


