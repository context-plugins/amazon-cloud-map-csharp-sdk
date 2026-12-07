using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the DiscoverInstances2 operation.
/// </summary>
public sealed record DiscoverInstances2Request
{
    public required XAmzTargetDiscoverInstances XAmzTarget { get; init; }
}
