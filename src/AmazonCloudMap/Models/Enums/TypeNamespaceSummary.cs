using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The type of the namespace, either public or private.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNamespaceSummary>))]
public sealed class TypeNamespaceSummary : OpenStringEnum<TypeNamespaceSummary>
{
    private TypeNamespaceSummary(string value) : base(value)
    {
    }

    public static readonly TypeNamespaceSummary DnsPublic = new("DNS_PUBLIC");

    public static readonly TypeNamespaceSummary DnsPrivate = new("DNS_PRIVATE");

    public static readonly TypeNamespaceSummary Http = new("HTTP");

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
