using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetNamespace>))]
public sealed class XAmzTargetGetNamespace : OpenStringEnum<XAmzTargetGetNamespace>
{
    private XAmzTargetGetNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetNamespace Route53AutoNamingV20170314GetNamespace = new(
        "Route53AutoNaming_v20170314.GetNamespace");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314GetNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Route53AutoNamingV20170314GetNamespace => onRoute53AutoNamingV20170314GetNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314GetNamespace, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314GetNamespace) onRoute53AutoNamingV20170314GetNamespace();
        else otherwise(Value);
    }
}
