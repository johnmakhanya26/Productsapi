using System.Text.Json.Serialization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Named HttpClient for Supabase
builder.Services.AddHttpClient("Supabase", client =>
{
    client.BaseAddress = new Uri("https://ifxihisqycqdwltxheza.supabase.co");
    client.DefaultRequestHeaders.Add("apikey", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImlmeGloaXNxeWNxZHdsdHhoZXphIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzQxODIwNzYsImV4cCI6MjA4OTc1ODA3Nn0.oa90LR0DSysPtlPednrSp6zGL6GvpsWR2DOk9ajgWoo");
    client.DefaultRequestHeaders.Add("Authorization", "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImlmeGloaXNxeWNxZHdsdHhoZXphIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzQxODIwNzYsImV4cCI6MjA4OTc1ODA3Nn0.oa90LR0DSysPtlPednrSp6zGL6GvpsWR2DOk9ajgWoo");
    client.DefaultRequestHeaders.Add("Accept", "application/json"); 
});

// Add controllers
builder.Services.AddControllers();

// Add Scalar
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Enable Scalar UI at /scalar
app.MapOpenApi();
app.MapScalarApiReference();   // 

// Map controllers
app.MapControllers();

app.Run();
