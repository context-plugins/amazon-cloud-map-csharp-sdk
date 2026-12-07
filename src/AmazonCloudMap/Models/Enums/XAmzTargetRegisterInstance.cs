using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterInstance>))]
public sealed class XAmzTargetRegisterInstance : OpenStringEnum<XAmzTargetRegisterInstance>
{
    private XAmzTargetRegisterInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterInstance Route53AutoNamingV20170314RegisterInstance = new(
        "Route53AutoNaming_v20170314.RegisterInstance");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314RegisterInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314RegisterInstance => onRoute53AutoNamingV20170314RegisterInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314RegisterInstance, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314RegisterInstance) onRoute53AutoNamingV20170314RegisterInstance();
        else otherwise(Value);
    }
}
