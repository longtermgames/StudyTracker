using Abstractions.Interfaces;
using API.Middlewares;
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
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ловим ошибки из сервиса: 404 и 400 вместо 500
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();     // описание API в формате JSON
    app.UseSwaggerUI();   // страница /swagger с кнопками
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();