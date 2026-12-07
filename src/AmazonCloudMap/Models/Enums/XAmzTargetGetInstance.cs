using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInstance>))]
public sealed class XAmzTargetGetInstance : OpenStringEnum<XAmzTargetGetInstance>
{
    private XAmzTargetGetInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInstance Route53AutoNamingV20170314GetInstance = new(
        "Route53AutoNaming_v20170314.GetInstance");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314GetInstance => onRoute53AutoNamingV20170314GetInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetInstance, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314GetInstance) onRoute53AutoNamingV20170314GetInstance();
        else otherwise(Value);
    }
}
