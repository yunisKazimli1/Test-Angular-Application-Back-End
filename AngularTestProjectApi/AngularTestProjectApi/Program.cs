using AngularTestProjectApi.Application.Interfaces;
using AngularTestProjectApi.Infrastructure.Context;
using AngularTestProjectApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

const string AngularDevPolicy = "AngularDevPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularDevPolicy, policy =>
        policy
            .WithOrigins("http://localhost:4200") // angular dev server
            .AllowAnyHeader()
            .AllowAnyMethod()
    // only add .AllowCredentials() if you actually use cookies/auth headers
    // .AllowCredentials()
    );
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<RegistrationContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = "<License Key Here>", typeof(Program));

builder.Services.AddScoped<IRegistration, Registration>();

var app = builder.Build();

app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors(AngularDevPolicy);

app.MapControllers();

app.Run();
