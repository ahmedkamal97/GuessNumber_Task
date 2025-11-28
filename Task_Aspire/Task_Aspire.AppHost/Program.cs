var builder = DistributedApplication.CreateBuilder(args);
builder.AddProject<Projects.BFF_API>("BFF-API");
builder.AddProject<Projects.Game_API>("Game-API");
builder.AddProject<Projects.User_API>("User-API");
builder.Build().Run();
