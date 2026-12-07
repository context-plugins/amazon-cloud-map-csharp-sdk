using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudMapServiceAttributeApi>))]
public sealed class XAmzTargetAwsCloudMapServiceAttributeApi : OpenStringEnum<XAmzTargetAwsCloudMapServiceAttributeApi>
{
    private XAmzTargetAwsCloudMapServiceAttributeApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudMapServiceAttributeApi Route53AutoNamingV20170314DeleteServiceAttributes = new(
        "Route53AutoNaming_v20170314.DeleteServiceAttributes");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314DeleteServiceAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314DeleteServiceAttributes => onRoute53AutoNamingV20170314DeleteServiceAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314DeleteServiceAttributes, Action<string> otherwise)
    {
        if (this ==
            Route53AutoNamingV20170314DeleteServiceAttributes) onRoute53AutoNamingV20170314DeleteServiceAttributes();
        else otherwise(Value);
    }
}
