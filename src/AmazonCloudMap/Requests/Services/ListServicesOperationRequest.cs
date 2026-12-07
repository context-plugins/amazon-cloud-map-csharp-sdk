using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Services;

/// <summary>
/// The inputs of the ListServices operation.
/// </summary>
public sealed record ListServicesOperationRequest
{
    public required XAmzTargetListServices XAmzTarget { get; init; }
}
