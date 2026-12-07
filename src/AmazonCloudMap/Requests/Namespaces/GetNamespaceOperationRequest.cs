using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Namespaces;

/// <summary>
/// The inputs of the GetNamespace operation.
/// </summary>
public sealed record GetNamespaceOperationRequest
{
    public required XAmzTargetGetNamespace XAmzTarget { get; init; }
}
