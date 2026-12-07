using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePrivateDnsNamespace operation.
/// </summary>
public sealed record UpdatePrivateDnsNamespaceOperationRequest
{
    public required XAmzTargetUpdatePrivateDnsNamespace XAmzTarget { get; init; }
}
