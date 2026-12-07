using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record DiscoverInstancesRevisionResponse
{
    /// <summary>
    /// The increasing revision associated to the response Instances list. If a new instance is registered or deregistered, the InstancesRevision updates. The health status updates don't update InstancesRevision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesRevision")]
    public int? InstancesRevision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
