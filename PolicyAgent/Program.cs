using Azure.AI.Agents.Persistent;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var foundryEndpoint = builder.Configuration["FoundryEndpoint"] ?? throw new InvalidOperationException("Foundry endpoint not configured");

var persistentAgentsClient = new PersistentAgentsClient(foundryEndpoint, new AzureCliCredential());
var knowledgeAgent = await persistentAgentsClient.GetAIAgentAsync("asst_ickFVXEnzKpzgxtoYx4u2F7J");

builder.AddAIAgent("Policy Research Agent", (sp, key) =>
{
     return knowledgeAgent.AsBuilder()
    .Build();
});

var app = builder.Build();

app.MapDefaultEndpoints();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/agent/chat", async (
    [FromKeyedServices("Policy Research Agent")] AIAgent policyAgent,
    string prompt) =>
    {
        var response = await policyAgent.RunAsync(prompt);
        return Results.Ok(response.Text);
    }
);


app.Run();


