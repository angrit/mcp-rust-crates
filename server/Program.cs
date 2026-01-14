using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using server.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddServices()
    .AddMcpServer()
    .WithStdioServerTransport()
    // Tools registered through this method can be discovered by clients 
    // using the list_tools request and invoked using the call_tool request.
    .WithToolsFromAssembly();

var app = builder.Build();

// Test
// await app.Services.GetRequiredService<IRustPackageService>().GetPackages("reqwest");

await app.RunAsync();