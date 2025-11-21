using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Projeto.Application.Services.AlunoServices; // Ensure AutoMapper namespace is included
using Projeto.Application.Services.CursoServices; // Ensure AutoMapper namespace is included
using Projeto.Application.Services.MatriculaServices; // Ensure AutoMapper namespace is included
using Projeto.Data.Context;
using Projeto.Data.Repositorios.AlunoRepository;
using Projeto.Data.Repositorios.CursoRepositories;
using Projeto.Data.Repositorios.MatriculaRepositories; // Ensure EntityFrameworkCore namespace is included
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.AlunoInterface;
using Projeto.Domain.Interfaces.CursoInterface;
using Projeto.Domain.Interfaces.MatriculaInterface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(Program).Assembly));

//configura o contexto do banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//instancia repositorios
builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<IMatriculaRepository, MatriculaRepository>();

//instancia services
builder.Services.AddScoped<IAlunoService, AlunoService>();
builder.Services.AddScoped<ICursoService, CursoService>();
builder.Services.AddScoped<IMatriculaService, MatriculaService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
