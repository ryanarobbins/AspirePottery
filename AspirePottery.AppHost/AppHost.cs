var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddConnectionString("pottery-db");
var identityDb = builder.AddConnectionString("identity-db");

var apiService = builder.AddProject<Projects.AspirePottery_ApiService>("apiservice")
    .WithHttpEndpoint(port: 5342)
    .WithReference(db)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.AspirePottery_Web>("webfrontend")
    .WithHttpEndpoint(port: 5041)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WithReference(identityDb)
    .WaitFor(apiService);

builder.Build().Run();
