using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the CreatePublicDnsNamespace operation.
/// </summary>
public sealed record CreatePublicDnsNamespaceOperationRequest
{
    public required XAmzTargetCreatePublicDnsNamespace XAmzTarget { get; init; }
}
