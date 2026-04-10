using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;
using OrderFlow.API.Models;
using OrderFlow.API.Repositories;
using OrderFlow.API.Validators;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------
// 1. Add DbContext - connects to SQL Server
// -----------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -----------------------------------------------
// 2. Register Repository with DI
//    Scoped = one instance per HTTP request
//    IRepository<T> -> Repository<T>
// -----------------------------------------------
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// -----------------------------------------------
// 3. Add Controllers + Swagger
// -----------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -----------------------------------------------
// 4. Register FluentValidation
//    Scans all validators in the assembly automatically
// -----------------------------------------------
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CategoryValidator>();

var app = builder.Build();

// -----------------------------------------------
// 4. Middleware pipeline
// -----------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
