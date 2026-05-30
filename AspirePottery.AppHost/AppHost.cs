var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddConnectionString("pottery-db");
var identityDb = builder.AddConnectionString("identity-db");

// Azurite runs automatically in Docker during local dev and CI test runs.
// In publish mode (azd up / cloud deploy) Aspire provisions real Azure Blob Storage.
// No manual changes needed between environments.
var storage = builder.AddAzureStorage("storage");
if (builder.ExecutionContext.IsRunMode)
    storage.RunAsEmulator();

var blobs = storage.AddBlobs("pottery-blobs");

var apiService = builder.AddProject<Projects.AspirePottery_ApiService>("apiservice")
    .WithHttpEndpoint(port: 5342)
    .WithReference(db)
    .WithReference(blobs)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.AspirePottery_Web>("webfrontend")
    .WithHttpEndpoint(port: 5041)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WithReference(identityDb)
    .WaitFor(apiService);

builder.Build().Run();
