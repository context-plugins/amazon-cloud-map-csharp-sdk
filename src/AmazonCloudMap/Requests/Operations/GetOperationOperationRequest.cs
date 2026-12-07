using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the GetOperation operation.
/// </summary>
public sealed record GetOperationOperationRequest
{
    public required XAmzTargetGetOperation XAmzTarget { get; init; }
}
