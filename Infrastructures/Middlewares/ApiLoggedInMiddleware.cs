using Microsoft.AspNetCore.Http.Features;
using Saga.WebApi.Infrastructures.Attributes;

namespace Saga.WebApi.Infrastructures.Middlewares;

public class ApiLoggedInMiddleware(RequestDelegate _next)
{
    public async Task Invoke(HttpContext context)
    {
        await _next(context); // Here the action in the controller is called

        // a try/catch can be added here because you don't want middleware failures to interfere with normal functionality
        var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
        var attribute = endpoint?.Metadata.GetMetadata<ApiLoggedInAttribute>();
        
        if (attribute != null)
        {
            //var ev = attribute.Event;
            // add telemetry or logging here
        }
    }
}
