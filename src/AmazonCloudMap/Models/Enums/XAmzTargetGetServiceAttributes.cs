using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetServiceAttributes>))]
public sealed class XAmzTargetGetServiceAttributes : OpenStringEnum<XAmzTargetGetServiceAttributes>
{
    private XAmzTargetGetServiceAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetServiceAttributes Route53AutoNamingV20170314GetServiceAttributes = new(
        "Route53AutoNaming_v20170314.GetServiceAttributes");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetServiceAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314GetServiceAttributes => onRoute53AutoNamingV20170314GetServiceAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetServiceAttributes, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314GetServiceAttributes) onRoute53AutoNamingV20170314GetServiceAttributes();
        else otherwise(Value);
    }
}
