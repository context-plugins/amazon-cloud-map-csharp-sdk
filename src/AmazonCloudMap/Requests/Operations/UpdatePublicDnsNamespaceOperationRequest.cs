using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePublicDnsNamespace operation.
/// </summary>
public sealed record UpdatePublicDnsNamespaceOperationRequest
{
    public required XAmzTargetUpdatePublicDnsNamespace XAmzTarget { get; init; }
}
