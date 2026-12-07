using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the DiscoverInstancesRevision operation.
/// </summary>
public sealed record DiscoverInstancesRevisionOperationRequest
{
    public required XAmzTargetDiscoverInstancesRevision XAmzTarget { get; init; }
}
