using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Services;

/// <summary>
/// The inputs of the UpdateService operation.
/// </summary>
public sealed record UpdateServiceOperationRequest
{
    public required XAmzTargetUpdateService XAmzTarget { get; init; }
}
