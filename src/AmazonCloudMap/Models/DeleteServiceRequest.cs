using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record DeleteServiceRequest
{
    /// <summary>
    /// The ID or Amazon Resource Name (ARN) of the service that you want to delete. If the namespace associated with the service is shared with your Amazon Web Services account, specify the service ARN. For more information about shared namespaces, see Cross-account Cloud Map namespace sharing.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
