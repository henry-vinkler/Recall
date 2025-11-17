using System.Text;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenAI.Chat;
using RecallApi.Data;
using RecallApi.Data.Repos;
using RecallApi.Services;

var builder = WebApplication.CreateBuilder(args);

var useAI = builder.Configuration.GetSection("QuizGeneration").GetValue<bool>("UseAI");

// Quiz Generation services
if (useAI)
{
    builder.Services.AddSingleton(serviceProvider =>
    {
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        var model = "gpt-5-nano-2025-08-07";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "OPENAI_API_KEY environment variable is not set. " +
                "Please set the OPENAI_API_KEY environment variable with your OpenAI API key.");
        }

        return new ChatClient(model, apiKey);
    });

    builder.Services.AddScoped<IQuestionGenerator, AiQuestionGenerator>();
}
else
{
    // Dummy implementation, no ChatClient needed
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
    .AddScoped<QuizRepo>()
    .AddScoped<UserRepo>();

builder.Services.AddCors(o => o.AddPolicy("Development", builder =>
    {
        builder
        .SetIsOriginAllowed(_ => true)
        .AllowCredentials()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .WithExposedHeaders("X-Rate-Limit-Limit", "X-Rate-Limit-Remaining", "X-Rate-Limit-Reset");
    }));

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

app.UseCors("Development");
app.UseHttpsRedirection();

// Rate limiting middleware
app.UseIpRateLimiting();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();