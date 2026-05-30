var builder = DistributedApplication.CreateBuilder(args);

// SQL Server: runs in a Docker container locally, provisions Azure SQL in the cloud.
// No code changes needed between environments — ExecutionContext drives it.
var sql = builder.AddAzureSqlServer("sql");
if (builder.ExecutionContext.IsRunMode)
    sql.RunAsContainer();

var potteryDb = sql.AddDatabase("pottery-db");
var identityDb = sql.AddDatabase("identity-db");

// Azure Blob Storage: Azurite in Docker locally, real Azure Storage in the cloud.
var storage = builder.AddAzureStorage("storage");
if (builder.ExecutionContext.IsRunMode)
    storage.RunAsEmulator();

var blobs = storage.AddBlobs("pottery-blobs");

var apiService = builder.AddProject<Projects.AspirePottery_ApiService>("apiservice")
    .WithHttpEndpoint(port: 5342)
    .WithReference(potteryDb)
    .WithReference(blobs)
    .WithHttpHealthCheck("/health")
    .WaitFor(potteryDb);

builder.AddProject<Projects.AspirePottery_Web>("webfrontend")
    .WithHttpEndpoint(port: 5041)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WithReference(identityDb)
    .WaitFor(apiService)
    .WaitFor(identityDb);

builder.Build().Run();
