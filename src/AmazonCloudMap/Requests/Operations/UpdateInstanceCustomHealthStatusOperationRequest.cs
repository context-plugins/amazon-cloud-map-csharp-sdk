using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the UpdateInstanceCustomHealthStatus operation.
/// </summary>
public sealed record UpdateInstanceCustomHealthStatusOperationRequest
{
    public required XAmzTargetUpdateInstanceCustomHealthStatus XAmzTarget { get; init; }
}
