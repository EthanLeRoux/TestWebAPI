using TestWebAPI.Repositories;
using TestWebAPI.Services;
using TestWebAPI.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DogDatabaseSettings>(
builder.Configuration.GetSection("DogDatabaseSettings"));

var settings = builder.Configuration.GetSection("DogDatabaseSettings")
    .Get<DogDatabaseSettings>();
Console.WriteLine($"MongoDB Connection: {settings.ConnectionString}");


builder.Services.AddSingleton<IDogRepository, DogRepository>();
builder.Services.AddSingleton<DogService>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
