using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;
using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Models;

public record UpdateInstanceCustomHealthStatusRequest
{
    /// <summary>
    /// The ID or Amazon Resource Name (ARN) of the service that includes the configuration for the custom health check that you want to change the status for. For services created in a shared namespace, specify the service ARN. For more information about shared namespaces, see Cross-account Cloud Map namespace sharing in the Cloud Map Developer Guide.
    /// </summary>
    [JsonPropertyName("ServiceId")]
    public required string ServiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the instance that you want to change the health status for.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new status of the instance, HEALTHY or UNHEALTHY.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusUpdateInstanceCustomHealthStatusRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
