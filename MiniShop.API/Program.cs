using MiniShop.API.Services;
using MiniShop.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register HttpCurrentUserService.
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, HttpCurrentUserService>();

// Register Data Layer.
builder.Services.AddDataLayer(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
