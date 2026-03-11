using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProjectHealthMonitor.Middleware;
using ProjectHealthMonitor.Services;
using ProjectHealthMonitor.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddScoped<IProjectHealthService, ProjectHealthService>();
// builder.Services.AddScoped<IRiskEvaluationService, RiskEvaluationService>();
builder.Services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
