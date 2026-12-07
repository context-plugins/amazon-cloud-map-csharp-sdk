using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record PrivateDnsNamespacePropertiesChange
{
    [JsonPropertyName("DnsProperties")]
    public required PrivateDnsPropertiesMutableChange DnsProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
