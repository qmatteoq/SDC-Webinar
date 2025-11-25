var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.PolicyAgent>("policyagent");

var agent = builder.AddNodeApp("PolicyAgent-Copilot", "../PolicyAgent.Copilot", "/src/index.js")
.WithNpm()
.WithRunScript("dev:teamsfx")
.WithReference(api)
.WithHttpEndpoint(port: 3978, targetPort: 3978, isProxied: false);

builder.AddDevTunnel("agent")
       .WithReference(agent)
       .WithAnonymousAccess();


builder.Build().Run();
