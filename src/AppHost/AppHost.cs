using Aspire.Hosting;
using Aspire.Hosting.Foundry;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddAzureContainerAppEnvironment("env");

var foundry = builder.AddFoundry("foundry-net-conf-gt");
var story = foundry.AddDeployment("story", "gpt-6-luna", "2026-09-22", "OpenAI");

builder.AddDotnetProject("web", "../Web/Web.csproj")
    .WithReference(story)
    .WaitFor(story)
    .WithHttpEndpoint(port: 8080)
    .WithExternalHttpEndpoints();

builder.Build().Run();
