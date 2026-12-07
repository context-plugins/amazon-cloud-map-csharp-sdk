using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Operations;

/// <summary>
/// The inputs of the CreatePrivateDnsNamespace operation.
/// </summary>
public sealed record CreatePrivateDnsNamespaceOperationRequest
{
    public required XAmzTargetCreatePrivateDnsNamespace XAmzTarget { get; init; }
}
