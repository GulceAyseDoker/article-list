using System.Text.Json.Serialization;
using ArticleList.Data;
using ArticleList.Exporters;
using ArticleList.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Controller'lar: sayı alanlarına "2017" gibi metin gelirse 400 döner.
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=articles.db"));

//cereates a seperate instance of ArticleService for each request
builder.Services.AddScoped<ArticleService>();

// IArticleExporter isteyen sınıfa BibTexExporter verilir.
builder.Services.AddScoped<IArticleExporter, BibTexExporter>();

// Swagger şeması bu ayarı kullanır.
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
    
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "ArticleList"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
