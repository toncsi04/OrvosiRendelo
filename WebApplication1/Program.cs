using Microsoft.EntityFrameworkCore;
using OrvosApi;
using OrvosApi.Repositories;
using OrvosApi.Repositories.Impl;
using OrvosApi.Services;
using OrvosApi.Services.Impl;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
.AddJsonOptions(options =>
 {
     options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
 });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("OrvosDb")));

builder.Services.AddScoped<IBetegRepository, BetegRepository>();
builder.Services.AddScoped<IVizsgalatRepository, VizsgalatRepository>();
builder.Services.AddScoped<IBetegService, BetegService>();
builder.Services.AddScoped<IVizsgalatService, VizsgalatService>();

// CORS engedélyezése a BlazorApp portjaira (ellenőrizd a BlazorApp/Properties/launchSettings.json-ben!)
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5198", "https://localhost:7235")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseExceptionHandler("/error");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("BlazorPolicy");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
