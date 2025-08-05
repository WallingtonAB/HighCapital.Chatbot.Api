using HighCapital.Chatbot.Api.Data;
using HighCapital.Chatbot.Api.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;  // <== importante importar

var builder = WebApplication.CreateBuilder(args);

// AddDbContext com SQL Server Express
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS para o frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Aqui o ajuste importante:
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injetar o GeminiService
builder.Services.AddScoped<GeminiService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.Run();
