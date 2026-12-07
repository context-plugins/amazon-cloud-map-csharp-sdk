using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource Route53AutoNamingV20170314ListTagsForResource = new(
        "Route53AutoNaming_v20170314.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onRoute53AutoNamingV20170314ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Route53AutoNamingV20170314ListTagsForResource => onRoute53AutoNamingV20170314ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoute53AutoNamingV20170314ListTagsForResource, Action<string> otherwise)
    {
        if (this == Route53AutoNamingV20170314ListTagsForResource) onRoute53AutoNamingV20170314ListTagsForResource();
        else otherwise(Value);
    }
}
