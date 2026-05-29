var builder = DistributedApplication.CreateBuilder(args);

// Local: SQLite connection string — a plain file, no container needed.
// Workshop teaching point: replace this with builder.AddAzureSqlDatabase(...) or
// builder.AddSqlServer(...) when targeting the cloud. The ApiService code is unchanged.
var db = builder.AddConnectionString("pottery-db");

var apiService = builder.AddProject<Projects.AspirePottery_ApiService>("apiservice")
    .WithReference(db)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.AspirePottery_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
