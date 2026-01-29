using NF42GrpcServerTesting.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<GrpcTestingServerClass>();
app.MapGet("/", () => "gRPC server running");

app.Run();
