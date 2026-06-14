using System.Text.Json.Serialization;
using PaymentApi.Factories;
using PaymentApi.Models;
using PaymentApi.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Accept/return enums as strings (so the client can post "Sadad" instead of 1).
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Allow the Angular dev server to call the API.
const string CorsPolicy = "AllowAngular";
builder.Services.AddCors(options =>
    options.AddPolicy(CorsPolicy, policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

// --- Payment strategies (keyed DI) ---
// Adding a new payment method = add ONE line here plus its strategy class. Nothing else changes.
builder.Services.AddKeyedScoped<IPaymentStrategy, VisaMasterStrategy>(PaymentMethod.VisaMaster);
builder.Services.AddKeyedScoped<IPaymentStrategy, SadadStrategy>(PaymentMethod.Sadad);
builder.Services.AddKeyedScoped<IPaymentStrategy, TabbyStrategy>(PaymentMethod.Tabby);
builder.Services.AddKeyedScoped<IPaymentStrategy, ApplePayStrategy>(PaymentMethod.ApplePay);

builder.Services.AddScoped<IPaymentStrategyFactory, PaymentStrategyFactory>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
