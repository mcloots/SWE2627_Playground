using DotNetEnv;
using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Application.Follows;
using ITFPulse.Application.Posts;
using ITFPulse.Application.Users;
using ITFPulse.Infrastructure.Persistence;
using ITFPulse.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables("ITFPULSE_");
var connectionString = Environment.GetEnvironmentVariable("ITFPULSE_CONNECTION_STRING")
    ?? throw new InvalidOperationException("ITFPULSE_CONNECTION_STRING is not configured.");

// Add services to the container.
builder.Services.AddDbContext<ITFPulseDbContext>(options =>
    options.UseNpgsql(
        connectionString,
        npgsql => npgsql.MigrationsAssembly(typeof(ITFPulseDbContext).Assembly.FullName)));
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<IFollowRepository, EfFollowRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<CreateUserFromIdentity>();
builder.Services.AddScoped<GetUsers>();
builder.Services.AddScoped<GetUsersByIds>();
builder.Services.AddScoped<CreatePost>();
builder.Services.AddScoped<GetPosts>();
builder.Services.AddScoped<GetFeed>();
builder.Services.AddScoped<FollowUser>();
builder.Services.AddScoped<GetFollowing>();
builder.Services.AddScoped<UnfollowUser>();
builder.Services.AddScoped<AddCommentToPost>();
builder.Services.AddScoped<TogglePostLike>();
builder.Services.AddScoped<ToggleCommentLike>();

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

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ITFPulseDbContext>();
    ITFPulseSeedData.Seed(dbContext);
}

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
