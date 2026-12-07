using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// Describes the systems that can be used to discover the service instances. DNS_HTTP The service instances can be discovered using either DNS queries or the DiscoverInstances API operation. HTTP The service instances can only be discovered using the DiscoverInstances API operation. DNS Reserved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHttp>))]
public sealed class TypeHttp : OpenStringEnum<TypeHttp>
{
    private TypeHttp(string value) : base(value)
    {
    }

    public static readonly TypeHttp Http = new("HTTP");

    public static readonly TypeHttp DnsHttp = new("DNS_HTTP");

    public static readonly TypeHttp Dns = new("DNS");

    public TResult Match<TResult>(Func<TResult> onHttp,
        Func<TResult> onDnsHttp,
        Func<TResult> onDns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == DnsHttp => onDnsHttp(),
            _ when this == Dns => onDns(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onDnsHttp, Action onDns, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == DnsHttp) onDnsHttp();
        else if (this == Dns) onDns();
        else otherwise(Value);
    }
}
