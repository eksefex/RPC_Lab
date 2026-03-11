using Grpc.Core;

namespace MathServer.Services;

public class MathServiceImpl : MathService.MathServiceBase
{
    private readonly ILogger<MathServiceImpl> _logger;

    public MathServiceImpl(ILogger<MathServiceImpl> logger)
    {
        _logger = logger;
    }

    public override Task<MathResponse> Add(MathRequest request, ServerCallContext context)
    {
        _logger.LogInformation($"Add called: {request.X} + {request.Y}");
        return Task.FromResult(new MathResponse
        {
            Result = request.X + request.Y
        });
    }

    public override Task<MathResponse> Subtract(MathRequest request, ServerCallContext context)
    {
        _logger.LogInformation($"Subtract called: {request.X} - {request.Y}");
        return Task.FromResult(new MathResponse
        {
            Result = request.X - request.Y
        });
    }

    public override Task<MathResponse> Multiply(MathRequest request, ServerCallContext context)
    {
        _logger.LogInformation($"Multiply called: {request.X} * {request.Y}");
        return Task.FromResult(new MathResponse
        {
            Result = request.X * request.Y
        });
    }

    public override Task<MathResponse> Divide(MathRequest request, ServerCallContext context)
    {
        _logger.LogInformation($"Divide called: {request.X} / {request.Y}");
        
        if (request.Y == 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Division by zero"));
        }
        
        return Task.FromResult(new MathResponse
        {
            Result = request.X / request.Y
        });
    }
}