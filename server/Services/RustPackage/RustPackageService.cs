using System.Globalization;
using System.Text.Json;
using server.Services.RustPackage.Models;

namespace server.Services.RustPackage;

public interface IRustPackageService
{
    Task<IEnumerable<RustPackageInfo>> GetPackages(string crateName);
}

public class RustPackageServiceService : IRustPackageService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly int _pageNum;
    private readonly int _numPerPage;


    public RustPackageServiceService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _pageNum = 1;
        _numPerPage = 10;
    }

    public async Task<IEnumerable<RustPackageInfo>> GetPackages(string crateName)
    {
        var client = _httpClientFactory.CreateClient("Crates.IO");
        var packagesUri = CreateUri(crateName);
        Console.WriteLine($"Package Search URI = {packagesUri}");
        
        var response = await client.GetAsync(packagesUri);
        response.EnsureSuccessStatusCode();
        var jsonDocument = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        
        var jsonMeta = jsonDocument.RootElement.GetProperty("meta");
        var packagesMeta = ExtractMeta(jsonMeta);

        var jsonPackages = jsonDocument.RootElement.GetProperty("crates").EnumerateArray();
        return jsonPackages.Select(ExtractPackageInfo);
    }
    
    private string CreateUri(string crateName)
        => string.Create(CultureInfo.InvariantCulture, $"crates?page={_pageNum}&per_page={_numPerPage}&q={crateName}");
    
    private PackagesMeta ExtractMeta(JsonElement json)
    {
        var total = json.GetProperty("total").GetInt32();
        var next = json.GetProperty("next_page").GetString();
        var prev = json.GetProperty("prev_page").GetString();
        var meta = new PackagesMeta(total, next, prev);
        Console.WriteLine($"{meta}");
        return meta;
    }
    
    private RustPackageInfo ExtractPackageInfo(JsonElement json)
    {
        var id = json.GetProperty("id").GetString();
        var name = json.GetProperty("name").GetString();
        var updatedAt = json.GetProperty("updated_at").GetString();
        var createdAt = json.GetProperty("created_at").GetString();
        var downloads = json.GetProperty("downloads").GetInt32();
        var recentDownloads = json.GetProperty("recent_downloads").GetInt32();
        var description = json.GetProperty("description").GetString();
        var homepage = json.GetProperty("homepage").GetString();
        var documentation = json.GetProperty("documentation").GetString();
        var repository = json.GetProperty("repository").GetString();
        var packageInfo = new RustPackageInfo()
        {
            Id = id!,
            Name = name!,
            UpdatedAt = updatedAt ?? string.Empty,
            CreatedAt = createdAt ?? string.Empty,
            Downloads = downloads,
            RecentDownloads = recentDownloads,
            Description = description ?? string.Empty,
            Homepage = homepage ?? string.Empty,
            Documentation = documentation ?? string.Empty,
            Repository = repository ?? string.Empty
        };
        return packageInfo;
    }
}
