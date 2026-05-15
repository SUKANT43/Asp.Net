using Scalar.AspNetCore;

var builder=WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<ProductService>();

var app=builder.Build();

app.MapScalarApiReference();
app.MapOpenApi();
app.MapControllers();

app.Run();