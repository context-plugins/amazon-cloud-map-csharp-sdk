using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Extensions;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record DnsConfigChange
{
    /// <summary>
    /// An array that contains one DnsRecord object for each Route 53 record that you want Cloud Map to create when you register an instance.
    /// </summary>
    [JsonPropertyName("DnsRecords")]
    public required IReadOnlyList<DnsRecord> DnsRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DnsConfigChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DnsRecords.ValueEquals(other.DnsRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DnsRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
