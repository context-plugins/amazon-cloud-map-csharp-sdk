using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Instances;

/// <summary>
/// The inputs of the ListInstances operation.
/// </summary>
public sealed record ListInstancesOperationRequest
{
    public required XAmzTargetListInstances XAmzTarget { get; init; }
}
