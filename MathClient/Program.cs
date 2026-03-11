using Grpc.Net.Client;
using MathServer;


using var channel = GrpcChannel.ForAddress("http://localhost:5080");


var client = new MathService.MathServiceClient(channel);

Console.WriteLine("=== gRPC Math Client ===\n");

var addRequest = new MathRequest { X = 10, Y = 5 };
var addResponse = await client.AddAsync(addRequest);
Console.WriteLine($"Add: {addRequest.X} + {addRequest.Y} = {addResponse.Result}");


var subtractRequest = new MathRequest { X = 10, Y = 5 };
var subtractResponse = await client.SubtractAsync(subtractRequest);
Console.WriteLine($"Subtract: {subtractRequest.X} - {subtractRequest.Y} = {subtractResponse.Result}");


var multiplyRequest = new MathRequest { X = 10, Y = 5 };
var multiplyResponse = await client.MultiplyAsync(multiplyRequest);
Console.WriteLine($"Multiply: {multiplyRequest.X} * {multiplyRequest.Y} = {multiplyResponse.Result}");


var divideRequest = new MathRequest { X = 10, Y = 5 };
var divideResponse = await client.DivideAsync(divideRequest);
Console.WriteLine($"Divide: {divideRequest.X} / {divideRequest.Y} = {divideResponse.Result}");


try
{
    var divByZeroRequest = new MathRequest { X = 10, Y = 0 };
    var divByZeroResponse = await client.DivideAsync(divByZeroRequest);
    Console.WriteLine($"Divide: {divByZeroRequest.X} / {divByZeroRequest.Y} = {divByZeroResponse.Result}");
}
catch (Grpc.Core.RpcException ex)
{
    Console.WriteLine($"\nError: {ex.Status.Detail}");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();