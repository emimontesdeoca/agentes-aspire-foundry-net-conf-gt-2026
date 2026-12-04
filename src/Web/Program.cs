using Azure.Identity;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel.Primitives;
using Web.Services;
using Web.Stories;

AppContext.SetSwitch("OpenAI.Experimental.EnableOpenTelemetry", true);

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var foundryUri = builder.Configuration["STORY_URI"]
    ?? throw new InvalidOperationException("Missing STORY_URI. Start the application with `aspire run` from src/.");
var modelName = builder.Configuration["STORY_MODELNAME"]
    ?? throw new InvalidOperationException("Missing STORY_MODELNAME. Start the application with `aspire run` from src/.");
var endpoint = new Uri($"{foundryUri.TrimEnd('/')}/openai/v1/");

builder.Services.AddSingleton<DefaultAzureCredential>();
builder.Services.AddSingleton<ChatClient>(services => new ChatClient(
    model: modelName,
    authenticationPolicy: new BearerTokenPolicy(
        services.GetRequiredService<DefaultAzureCredential>(),
        "https://ai.azure.com/.default"),
    options: new OpenAIClientOptions { Endpoint = endpoint }));
builder.Services.AddSingleton<IStoryTeller, StoryTeller>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.MapStories();
app.Run();
