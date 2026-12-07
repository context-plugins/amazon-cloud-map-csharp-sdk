using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the GetInstancesHealthStatus operation.
/// </summary>
public sealed record GetInstancesHealthStatusOperationRequest
{
    public required XAmzTargetGetInstancesHealthStatus XAmzTarget { get; init; }
}
