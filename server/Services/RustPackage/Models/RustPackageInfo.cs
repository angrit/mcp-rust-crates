using System.Text.Json.Serialization;

namespace server.Services.RustPackage.Models;

public class RustPackageInfo
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }
    [JsonPropertyName("name")]
    public required string Name { get; init; }
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
    [JsonPropertyName("downloads")]
    public required int Downloads { get; init; }
    [JsonPropertyName("recent_downloads")]
    public required int RecentDownloads { get; init; }
    [JsonPropertyName("description")]
    public required string Description { get; init; }
    [JsonPropertyName("homepage")]
    public required string Homepage { get; init; }
    [JsonPropertyName("documentation")]
    public required string Documentation { get; init; }
    [JsonPropertyName("repository")]
    public required string Repository { get; init; }
}
