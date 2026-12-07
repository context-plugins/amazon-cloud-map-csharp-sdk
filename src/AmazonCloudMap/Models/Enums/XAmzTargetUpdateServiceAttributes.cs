using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateServiceAttributes>))]
public sealed class XAmzTargetUpdateServiceAttributes : OpenStringEnum<XAmzTargetUpdateServiceAttributes>
{
    private XAmzTargetUpdateServiceAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateServiceAttributes Route53AutoNamingV20170314UpdateServiceAttributes = new(
        "Route53AutoNaming_v20170314.UpdateServiceAttributes");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314UpdateServiceAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314UpdateServiceAttributes => onRoute53AutoNamingV20170314UpdateServiceAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314UpdateServiceAttributes, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314UpdateServiceAttributes) onRoute53AutoNamingV20170314UpdateServiceAttributes();
        else otherwise(Value);
    }
}
