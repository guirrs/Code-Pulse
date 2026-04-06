using Code_Pulse.Data;
using Code_Pulse.Interface;
using Code_Pulse.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore; // Adicione esse using!

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // Nativo do .NET 10

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CodePulseConnectionStrings")));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Gera o JSON
    app.MapScalarApiReference(options =>
    {
        options.WithOpenApiRoutePattern("/openapi/v1.json");
    }); // Gera a interface visual bonitona!
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();