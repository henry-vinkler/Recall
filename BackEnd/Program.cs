using System.Text;
using AspNetCoreRateLimit;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenAI.Chat;
using RecallApi.Data;
using RecallApi.Data.Repos;
using RecallApi.Interfaces;
using RecallApi.Services;
using RecallApi.Services.QuizGeneration;

var builder = WebApplication.CreateBuilder(args);

Env.Load();
var isDevelopment = builder.Environment.IsDevelopment();

// Quiz Generation services
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

if (!string.IsNullOrWhiteSpace(apiKey))
{
    builder.Services.AddSingleton(new ChatClient(builder.Configuration["QuizGeneration:Model"], apiKey));
    builder.Services.AddScoped<IQuestionGenerator, AiQuestionGenerator>();
}
else
{
    builder.Services.AddScoped<IQuestionGenerator, DummyQuestionGenerator>();
}

builder.Services.AddTransient<QuizGenerator>();

// Authentication services
builder.Services.AddScoped<IPasswordService, PasswordHashingService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<AuthService>();

// JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Key"]!;
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthorization();

// Rate Limiting
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddDbContext<DataContext>(options => options
        .UseNpgsql(builder.Configuration.GetConnectionString("Default"),
            npgsqlOptions => npgsqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)))
    .AddScoped<QuizSourceRepo>()
    .AddScoped<GroupRepo>()
    .AddScoped<QuizRepo>()
    .AddScoped<UserRepo>()
    .AddScoped<QuizSessionRepo>();

builder.Services.AddCors(options =>
{
    var policyName = isDevelopment ? "Development" : "Production";

    options.AddPolicy(policyName, policy =>
    {
        if (isDevelopment)
        {
            policy.SetIsOriginAllowed(_ => true);
        }
        else
        {
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? throw new InvalidOperationException("Cors:AllowedOrigins not configured");
            policy.WithOrigins(allowedOrigins);
        }

        policy.AllowCredentials()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("X-Rate-Limit-Limit", "X-Rate-Limit-Remaining", "X-Rate-Limit-Reset");
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero,
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = ((IApplicationBuilder)app).ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
using (var context = scope.ServiceProvider.GetService<DataContext>())
{
    context?.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(isDevelopment ? "Development" : "Production");
app.UseHttpsRedirection();

// Rate limiting middleware
app.UseIpRateLimiting();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();