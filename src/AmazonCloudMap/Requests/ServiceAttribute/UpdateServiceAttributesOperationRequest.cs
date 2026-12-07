using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.ServiceAttribute;

/// <summary>
/// The inputs of the UpdateServiceAttributes operation.
/// </summary>
public sealed record UpdateServiceAttributesOperationRequest
{
    public required XAmzTargetUpdateServiceAttributes XAmzTarget { get; init; }
}
