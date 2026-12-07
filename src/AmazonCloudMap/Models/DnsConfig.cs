using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Extensions;
using AmazonCloudMap.Core.Models;
using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Models;

public record DnsConfig
{
    /// <summary>
    /// Use NamespaceId in Service instead. The ID of the namespace to use for DNS configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NamespaceId")]
    public string? NamespaceId { get; init; }

    /// <summary>
    /// The routing policy that you want to apply to all Route 53 DNS records that Cloud Map creates when you register an instance and specify this service. If you want to use this service to register instances that create alias records, specify WEIGHTED for the routing policy. You can specify the following values: MULTIVALUE If you define a health check for the service and the health check is healthy, Route 53 returns the applicable value for up to eight instances. For example, suppose that the service includes configurations for one A record and a health check. You use the service to register 10 ins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicy")]
    public RoutingPolicy? RoutingPolicy { get; init; }

    /// <summary>
    /// An array that contains one DnsRecord object for each Route 53 DNS record that you want Cloud Map to create when you register an instance. The record type of a service specified in a DnsRecord object can't be updated. To change a record type, you need to delete the service and recreate it with a new DnsConfig.
    /// </summary>
    [JsonPropertyName("DnsRecords")]
    public required IReadOnlyList<DnsRecord> DnsRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DnsConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NamespaceId.ValueEquals(other.NamespaceId)
            && RoutingPolicy.ValueEquals(other.RoutingPolicy)
            && DnsRecords.ValueEquals(other.DnsRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NamespaceId);
        hash.AddValue(RoutingPolicy);
        hash.AddValue(DnsRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
