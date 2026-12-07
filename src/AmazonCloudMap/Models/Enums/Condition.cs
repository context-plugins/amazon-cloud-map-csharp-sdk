using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// Specify the operator that you want to use to determine whether a namespace matches the specified value. Valid values for Condition are one of the following. EQ: When you specify EQ for Condition, you can specify only one value. EQ is supported for TYPE, NAME, RESOURCE_OWNER and HTTP_NAME. EQ is the default condition and can be omitted. BEGINS_WITH: When you specify BEGINS_WITH for Condition, you can specify only one value. BEGINS_WITH is supported for TYPE, NAME, and HTTP_NAME.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Condition>))]
public sealed class Condition : OpenStringEnum<Condition>
{
    private Condition(string value) : base(value)
    {
    }

    public static readonly Condition Eq = new("EQ");

    public static readonly Condition In = new("IN");

    public static readonly Condition Between = new("BETWEEN");

    public static readonly Condition BeginsWith = new("BEGINS_WITH");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onIn,
        Func<TResult> onBetween,
        Func<TResult> onBeginsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == In => onIn(),
            _ when this == Between => onBetween(),
            _ when this == BeginsWith => onBeginsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq, Action onIn, Action onBetween, Action onBeginsWith, Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == In) onIn();
        else if (this == Between) onBetween();
        else if (this == BeginsWith) onBeginsWith();
        else otherwise(Value);
    }
}
