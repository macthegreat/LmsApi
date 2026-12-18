using Microsoft.EntityFrameworkCore;
using LmsApi.Data;
using LmsApi.models;
using LmsApi.Services.BookServices;
using LmsApi.Services.AuthorServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<LmsDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("LmsDatabase")));
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService , AuthorService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
