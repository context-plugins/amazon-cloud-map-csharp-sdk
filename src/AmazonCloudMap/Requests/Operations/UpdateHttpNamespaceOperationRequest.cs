using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the UpdateHttpNamespace operation.
/// </summary>
public sealed record UpdateHttpNamespaceOperationRequest
{
    public required XAmzTargetUpdateHttpNamespace XAmzTarget { get; init; }
}
