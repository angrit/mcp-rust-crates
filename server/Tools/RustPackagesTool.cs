using System.ComponentModel;
using ModelContextProtocol.Server;
using server.Services.RustPackage;
using server.Services.RustPackage.Models;

namespace server.Tools;

[McpServerToolType]
public class RustPackagesTool
{
    private readonly IRustPackageService _packageService;

    public RustPackagesTool(IRustPackageService packageService)
    {
        _packageService = packageService;
    }

    [McpServerTool, Description("Get list of Rust packages from Crates.IO")]
    public async Task<IEnumerable<RustPackageInfo>>
        GetCrates([Description("Crate Name.")] string crateName) 
            => await _packageService.GetPackages(crateName);
}
