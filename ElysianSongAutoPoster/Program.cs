using Azure;
using Azure.Data.Tables;
using ElysianSongAutoPoster.Services.AzureStorage;
using ElysianSongAutoPoster.Services.Elysian;
using ElysianSongAutoPoster.Services.Facebook;
using ElysianSongAutoPoster.Services.OpenAI;
using ElysianSongAutoPoster.Services.Usplash;
using ElysianSongAutoPoster.Services.YouTube;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAI.Chat;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Configuration.AddConfiguration(
    new ConfigurationBuilder()
        .AddJsonFile("local.appsettings.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables()
        .AddUserSecrets<Program>(optional: true, reloadOnChange: true)
        .Build()
);

builder.Services.AddHttpClient();

builder.Services.AddSingleton<IAzureTableService, AzureTableService>();
builder.Services.AddSingleton<IElysianService, ElysianService>();
builder.Services.AddSingleton<ILocalYouTubeService, LocalYouTubeService>();
builder.Services.AddSingleton<IOpenAIService, OpenAIService>();
builder.Services.AddSingleton<IFacebookServiceFactory, FacebookServiceFactory>();
builder.Services.AddSingleton<IUnsplash, Unsplash>();
builder.Services.AddSingleton<UnsplashBuilder>();


var sasToken = builder.Configuration["Azure:SASToken"];
var tableUrl = builder.Configuration["Azure:TableUri"];

if (string.IsNullOrEmpty(sasToken) || string.IsNullOrEmpty(tableUrl))
{
    throw new ArgumentNullException("SASToken or TableUri cannot be null or empty.");
}

var tableUri = new Uri(tableUrl);
var tableServiceClient = new TableServiceClient(tableUri, new AzureSasCredential(sasToken));

var openAIModel = builder.Configuration["OpenAI:Model"];
var openAIKey = builder.Configuration["OpenAI:ApiKey"];

if (string.IsNullOrEmpty(openAIModel) || string.IsNullOrEmpty(openAIKey))
{
    throw new ArgumentNullException("OpenAI Model or ApiKey cannot be null or empty.");
}

builder.Services.AddSingleton(tableServiceClient);
builder.Services.AddSingleton(new ChatClient(
    builder.Configuration["OpenAI:Model"],
    builder.Configuration["OpenAI:ApiKey"]
    )
);

builder.Build().Run();
