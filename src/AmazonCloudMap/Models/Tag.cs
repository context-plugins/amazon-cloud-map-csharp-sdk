using System;
using System.Text.Json.Serialization;
using AmazonCloudMap.Core.Models;

namespace AmazonCloudMap.Models;

public record Tag
{
    /// <summary>
    /// The key identifier, or name, of the tag.
    /// </summary>
    [JsonPropertyName("Key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The string value that's associated with the key of the tag. You can set the value of a tag to an empty string, but you can't set the value of a tag to null.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
