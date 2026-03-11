using MathServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add gRPC services
builder.Services.AddGrpc();

var app = builder.Build();

// Map your gRPC service
app.MapGrpcService<MathServiceImpl>();

// Optional: endpoint for health checks
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();