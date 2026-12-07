using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the CreateHttpNamespace operation.
/// </summary>
public sealed record CreateHttpNamespaceOperationRequest
{
    public required XAmzTargetCreateHttpNamespace XAmzTarget { get; init; }
}
