using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Instances;

/// <summary>
/// The inputs of the GetInstance operation.
/// </summary>
public sealed record GetInstanceOperationRequest
{
    public required XAmzTargetGetInstance XAmzTarget { get; init; }
}
