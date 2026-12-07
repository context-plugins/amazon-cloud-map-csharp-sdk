using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// If present, specifies that the service instances are only discoverable using the DiscoverInstances API operation. No DNS records is registered for the service instances. The only valid value is HTTP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCreateServiceRequest>))]
public sealed class TypeCreateServiceRequest : OpenStringEnum<TypeCreateServiceRequest>
{
    private TypeCreateServiceRequest(string value) : base(value)
    {
    }

    public static readonly TypeCreateServiceRequest Http = new("HTTP");

    public TResult Match<TResult>(Func<TResult> onHttp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else otherwise(Value);
    }
}
