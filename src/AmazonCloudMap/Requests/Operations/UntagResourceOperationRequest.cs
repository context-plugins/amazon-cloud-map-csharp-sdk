using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceOperationRequest
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
