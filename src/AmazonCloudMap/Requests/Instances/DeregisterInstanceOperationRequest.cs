using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Instances;

/// <summary>
/// The inputs of the DeregisterInstance operation.
/// </summary>
public sealed record DeregisterInstanceOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
