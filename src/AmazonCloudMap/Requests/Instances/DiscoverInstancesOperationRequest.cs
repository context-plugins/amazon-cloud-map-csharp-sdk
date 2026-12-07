using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Instances;

/// <summary>
/// The inputs of the DiscoverInstances operation.
/// </summary>
public sealed record DiscoverInstancesOperationRequest
{
    public required XAmzTargetDiscoverInstances XAmzTarget { get; init; }
}
