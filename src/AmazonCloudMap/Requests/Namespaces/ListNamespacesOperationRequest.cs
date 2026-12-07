using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Namespaces;

/// <summary>
/// The inputs of the ListNamespaces operation.
/// </summary>
public sealed record ListNamespacesOperationRequest
{
    public required XAmzTargetListNamespaces XAmzTarget { get; init; }
}
