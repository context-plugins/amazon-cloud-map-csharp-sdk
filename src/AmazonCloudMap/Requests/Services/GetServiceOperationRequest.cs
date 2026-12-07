using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Services;

/// <summary>
/// The inputs of the GetService operation.
/// </summary>
public sealed record GetServiceOperationRequest
{
    public required XAmzTargetGetService XAmzTarget { get; init; }
}
