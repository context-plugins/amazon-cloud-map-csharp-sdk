using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Services;

/// <summary>
/// The inputs of the CreateService operation.
/// </summary>
public sealed record CreateServiceOperationRequest
{
    public required XAmzTargetAwsCloudMapServicesApi XAmzTarget { get; init; }
}
