using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the ListOperations operation.
/// </summary>
public sealed record ListOperationsOperationRequest
{
    public required XAmzTargetListOperations XAmzTarget { get; init; }
}
