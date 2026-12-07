using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Requests.Instances;

/// <summary>
/// The inputs of the RegisterInstance operation.
/// </summary>
public sealed record RegisterInstanceOperationRequest
{
    public required XAmzTargetRegisterInstance XAmzTarget { get; init; }
}
