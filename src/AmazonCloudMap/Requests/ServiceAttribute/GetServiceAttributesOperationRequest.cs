using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.ServiceAttribute;

/// <summary>
/// The inputs of the GetServiceAttributes operation.
/// </summary>
public sealed record GetServiceAttributesOperationRequest
{
    public required XAmzTargetGetServiceAttributes XAmzTarget { get; init; }
}
