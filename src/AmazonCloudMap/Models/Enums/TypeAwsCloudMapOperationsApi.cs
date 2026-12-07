using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Enum;

namespace AmazonCloudMap.Models.Enums;

/// <summary>
/// The name of the operation that's associated with the specified ID.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudMapOperationsApi>))]
public sealed class TypeAwsCloudMapOperationsApi : OpenStringEnum<TypeAwsCloudMapOperationsApi>
{
    private TypeAwsCloudMapOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudMapOperationsApi CreateNamespace = new("CREATE_NAMESPACE");

    public static readonly TypeAwsCloudMapOperationsApi DeleteNamespace = new("DELETE_NAMESPACE");

    public static readonly TypeAwsCloudMapOperationsApi UpdateNamespace = new("UPDATE_NAMESPACE");

    public static readonly TypeAwsCloudMapOperationsApi UpdateService = new("UPDATE_SERVICE");

    public static readonly TypeAwsCloudMapOperationsApi RegisterInstance = new("REGISTER_INSTANCE");

    public static readonly TypeAwsCloudMapOperationsApi DeregisterInstance = new("DEREGISTER_INSTANCE");

    public TResult Match<TResult>(Func<TResult> onCreateNamespace,
        Func<TResult> onDeleteNamespace,
        Func<TResult> onUpdateNamespace,
        Func<TResult> onUpdateService,
        Func<TResult> onRegisterInstance,
        Func<TResult> onDeregisterInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateNamespace => onCreateNamespace(),
            _ when this == DeleteNamespace => onDeleteNamespace(),
            _ when this == UpdateNamespace => onUpdateNamespace(),
            _ when this == UpdateService => onUpdateService(),
            _ when this == RegisterInstance => onRegisterInstance(),
            _ when this == DeregisterInstance => onDeregisterInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateNamespace,
        Action onDeleteNamespace,
        Action onUpdateNamespace,
        Action onUpdateService,
        Action onRegisterInstance,
        Action onDeregisterInstance,
        Action<string> otherwise)
    {
        if (this == CreateNamespace) onCreateNamespace();
        else if (this == DeleteNamespace) onDeleteNamespace();
        else if (this == UpdateNamespace) onUpdateNamespace();
        else if (this == UpdateService) onUpdateService();
        else if (this == RegisterInstance) onRegisterInstance();
        else if (this == DeregisterInstance) onDeregisterInstance();
        else otherwise(Value);
    }
}
