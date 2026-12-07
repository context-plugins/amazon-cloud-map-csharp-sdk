using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record PublicDnsNamespacePropertiesChange
{
    [JsonPropertyName("DnsProperties")]
    public required PublicDnsPropertiesMutableChange DnsProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
