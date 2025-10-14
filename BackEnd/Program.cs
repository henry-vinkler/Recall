using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;
using RecallApi.Data;
using RecallApi.Data.Repos;
using RecallApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ChatClient>(serviceProvider =>
{
    var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    var model = "gpt-5-nano-2025-08-07";

    return new ChatClient(model, apiKey);
});

builder.Services.AddTransient<QuizGenerator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddDbContext<DataContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")))
    .AddScoped<QuizSourceRepo>()
    .AddScoped<QuizRepo>();

builder.Services.AddCors(o => o.AddPolicy("Development", builder =>
    {
        builder
        .SetIsOriginAllowed(_ => true)
        .AllowCredentials()
        .AllowAnyMethod()
        .AllowAnyHeader();
    }));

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
    app.UseCors("Development");
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();