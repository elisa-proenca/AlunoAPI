using AlunoApi.Application.Services;
using AlunoApi.Infrastructure.Data.Context;
using AlunoApi.Domain.Interfaces;
using AlunoApi.Domain.Entities;
using AlunoApi.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using AlunoApi.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<IAlunoService, AlunoService>();

var mysqlString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<BaseContext>(options =>
    options.UseMySql(mysqlString, ServerVersion.AutoDetect(mysqlString)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

