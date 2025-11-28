using BFF.API;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

// Register HTTP Client and BFF Service
builder.Services.AddHttpClient();
builder.Services.AddScoped<IBffService, BffServiceImplementation>();

// Read service URLs from appsettings.json
var UserUrl = builder.Configuration.GetValue<string>("Services:UserServiceUrl");
var GameUrl = builder.Configuration.GetValue<string>("Services:GameUrl");

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

// Map Controllers
app.MapControllers();
app.Run();
