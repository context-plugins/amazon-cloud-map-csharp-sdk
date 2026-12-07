using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// Specify the operations that you want to get: NAMESPACE_ID: Gets operations related to specified namespaces. SERVICE_ID: Gets operations related to specified services. STATUS: Gets operations based on the status of the operations: SUBMITTED, PENDING, SUCCEED, or FAIL. TYPE: Gets specified types of operation. UPDATE_DATE: Gets operations that changed status during a specified date/time range.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsCloudMapOperationsApi>))]
public sealed class NameAwsCloudMapOperationsApi : OpenStringEnum<NameAwsCloudMapOperationsApi>
{
    private NameAwsCloudMapOperationsApi(string value) : base(value)
    {
    }

    public static readonly NameAwsCloudMapOperationsApi NamespaceId = new("NAMESPACE_ID");

    public static readonly NameAwsCloudMapOperationsApi ServiceId = new("SERVICE_ID");

    public static readonly NameAwsCloudMapOperationsApi Status = new("STATUS");

    public static readonly NameAwsCloudMapOperationsApi Type = new("TYPE");

    public static readonly NameAwsCloudMapOperationsApi UpdateDate = new("UPDATE_DATE");

    public TResult Match<TResult>(Func<TResult> onNamespaceId,
        Func<TResult> onServiceId,
        Func<TResult> onStatus,
        Func<TResult> onType,
        Func<TResult> onUpdateDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NamespaceId => onNamespaceId(),
            _ when this == ServiceId => onServiceId(),
            _ when this == Status => onStatus(),
            _ when this == Type => onType(),
            _ when this == UpdateDate => onUpdateDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onNamespaceId,
        Action onServiceId,
        Action onStatus,
        Action onType,
        Action onUpdateDate,
        Action<string> otherwise)
    {
        if (this == NamespaceId) onNamespaceId();
        else if (this == ServiceId) onServiceId();
        else if (this == Status) onStatus();
        else if (this == Type) onType();
        else if (this == UpdateDate) onUpdateDate();
        else otherwise(Value);
    }
}
