using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.ServiceAttribute;

/// <summary>
/// The inputs of the DeleteServiceAttributes operation.
/// </summary>
public sealed record DeleteServiceAttributesOperationRequest
{
    public required XAmzTargetAwsCloudMapServiceAttributeApi XAmzTarget { get; init; }
}
