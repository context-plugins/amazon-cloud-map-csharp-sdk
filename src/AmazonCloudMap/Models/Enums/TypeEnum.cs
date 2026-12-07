using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The type of the namespace. The methods for discovering instances depends on the value that you specify: HTTP Instances can be discovered only programmatically, using the Cloud Map DiscoverInstances API. DNS_PUBLIC Instances can be discovered using public DNS queries and using the DiscoverInstances API. DNS_PRIVATE Instances can be discovered using DNS queries in VPCs and using the DiscoverInstances API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum DnsPublic = new("DNS_PUBLIC");

    public static readonly TypeEnum DnsPrivate = new("DNS_PRIVATE");

    public static readonly TypeEnum Http = new("HTTP");

    public TResult Match<TResult>(Func<TResult> onDnsPublic,
        Func<TResult> onDnsPrivate,
        Func<TResult> onHttp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DnsPublic => onDnsPublic(),
            _ when this == DnsPrivate => onDnsPrivate(),
            _ when this == Http => onHttp(),
            _ => otherwise(Value)
        };

    public void Match(Action onDnsPublic, Action onDnsPrivate, Action onHttp, Action<string> otherwise)
    {
        if (this == DnsPublic) onDnsPublic();
        else if (this == DnsPrivate) onDnsPrivate();
        else if (this == Http) onHttp();
        else otherwise(Value);
    }
}
