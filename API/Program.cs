using Abstractions.Interfaces;
using DAL.EntityFramework;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Подключаем базу данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Кто попросит IStudySessionRepository, получит StudySessionRepository
builder.Services.AddScoped<IStudySessionRepository, StudySessionRepository>();

builder.Services.AddScoped<IStudySessionService, StudySessionService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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