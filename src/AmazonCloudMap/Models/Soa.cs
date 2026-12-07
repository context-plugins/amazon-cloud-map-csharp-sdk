using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record Soa
{
    /// <summary>
    /// The time to live (TTL) for purposes of negative caching.
    /// </summary>
    [JsonPropertyName("TTL")]
    public required int Ttl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
