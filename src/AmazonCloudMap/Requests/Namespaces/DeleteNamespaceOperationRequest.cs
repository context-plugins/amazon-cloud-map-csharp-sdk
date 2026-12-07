using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Namespaces;

/// <summary>
/// The inputs of the DeleteNamespace operation.
/// </summary>
public sealed record DeleteNamespaceOperationRequest
{
    public required XAmzTargetAwsCloudMapNamespacesApi XAmzTarget { get; init; }
}
