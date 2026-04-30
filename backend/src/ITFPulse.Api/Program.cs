using DotNetEnv;
using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Application.Users;
using ITFPulse.Infrastructure.Persistence;

Env.Load();


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables("ITFPULSE_");

// Add services to the container.
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddScoped<CreateUserFromIdentity>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Swagger support
builder.Services.AddSwaggerGen();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultCorsPolicy", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

app.UseCors("DefaultCorsPolicy");

app.MapControllers();

app.Run();
