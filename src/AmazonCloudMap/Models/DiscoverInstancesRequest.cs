using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Extensions;
using AmazonCloudMap.Core.Models;
using AmazonCloudMap.Models.Enums;

namespace AmazonCloudMap.Models;

public record DiscoverInstancesRequest
{
    /// <summary>
    /// The HttpName name of the namespace. The HttpName is found in the HttpProperties member of the Properties member of the namespace. In most cases, Name and HttpName match. However, if you reuse Name for namespace creation, a generated hash is added to HttpName to distinguish the two.
    /// </summary>
    [JsonPropertyName("NamespaceName")]
    public required string NamespaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the service that you specified when you registered the instance.
    /// </summary>
    [JsonPropertyName("ServiceName")]
    public required string ServiceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of instances that you want Cloud Map to return in the response to a DiscoverInstances request. If you don't specify a value for MaxResults, Cloud Map returns up to 100 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Filters to scope the results based on custom attributes for the instance (for example, {version=v1, az=1a}). Only instances that match all the specified key-value pairs are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryParameters")]
    public IReadOnlyDictionary<string, string>? QueryParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Opportunistic filters to scope the results based on custom attributes. If there are instances that match both the filters specified in both the QueryParameters parameter and this parameter, all of these instances are returned. Otherwise, the filters are ignored, and only instances that match the filters that are specified in the QueryParameters parameter are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionalParameters")]
    public IReadOnlyDictionary<string, string>? OptionalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The health status of the instances that you want to discover. This parameter is ignored for services that don't have a health check configured, and all instances are returned. HEALTHY Returns healthy instances. UNHEALTHY Returns unhealthy instances. ALL Returns all instances. HEALTHY_OR_ELSE_ALL Returns healthy instances, unless none are reporting a healthy state. In that case, return all instances. This is also called failing open.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthStatus")]
    public HealthStatus? HealthStatus { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the namespace associated with the instance, as specified in the namespace ResourceOwner field. For instances associated with namespaces that are shared with your account, you must specify an OwnerAccount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccount")]
    public string? OwnerAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiscoverInstancesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NamespaceName.ValueEquals(other.NamespaceName)
            && ServiceName.ValueEquals(other.ServiceName)
            && MaxResults.ValueEquals(other.MaxResults)
            && QueryParameters.ValueEquals(other.QueryParameters)
            && OptionalParameters.ValueEquals(other.OptionalParameters)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && OwnerAccount.ValueEquals(other.OwnerAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NamespaceName);
        hash.AddValue(ServiceName);
        hash.AddValue(MaxResults);
        hash.AddValue(QueryParameters);
        hash.AddValue(OptionalParameters);
        hash.AddValue(HealthStatus);
        hash.AddValue(OwnerAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
