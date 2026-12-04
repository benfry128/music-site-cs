using BenFryMusic.Components;
using BenFryMusic.Context;
using BenFryMusic.Services;
using BenFryMusic.Entities;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new NullReferenceException("No connection string");

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddDbContextFactory<MyDbContext>(options => 
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddTransient<AlbumService>();

IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName("us-east-1"));
var request = new GetSecretValueRequest { SecretId = "benfrymusic/prod/spotify" };
var response = await client.GetSecretValueAsync(request);
var j = JsonSerializer.Deserialize<SpotifyCredentials>(response.SecretString);
var spotifyClientId = j?.SpotifyClientId;
var spotifyClientSecret = j?.SpotifyClientSecret;

builder.Services.AddSingleton(new SpotifyService(spotifyClientId!, spotifyClientSecret!));

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.MapGet("/health", () => Results.Ok("Healthy"))
    .AllowAnonymous();

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();