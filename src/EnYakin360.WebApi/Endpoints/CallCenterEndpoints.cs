using EnYakin360.Application.CallCenter.Commands;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class CallCenterEndpoints
{
    public static void MapCallCenterEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/call-center")
            .WithTags("CallCenter")
            .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin", "CallCenterOperator"));

        group.MapPost("/dispatch", async (CreateDispatchCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Created($"/api/call-center/dispatch/{result.Value}", result) : Results.BadRequest(result);
        });

        group.MapPost("/dispatch/{id:guid}/assign", async (Guid id, AssignProviderToDispatchCommand command, ISender sender) =>
        {
            var result = await sender.Send(command with { DispatchId = id });
            return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}
