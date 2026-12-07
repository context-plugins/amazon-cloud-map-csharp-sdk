using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Services;

/// <summary>
/// The inputs of the DeleteService operation.
/// </summary>
public sealed record DeleteServiceOperationRequest
{
    public required XAmzTargetDeleteService XAmzTarget { get; init; }
}
