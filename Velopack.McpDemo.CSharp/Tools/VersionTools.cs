using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Velopack.McpDemo.CSharp.Tools;

internal class VersionTools
{
    [McpServerTool]
    [Description("Gets the current version of the application.")]
    public static string GetCurrentVersion()
    {
        UpdateManager? updateManager = UpdateManager.Current;
        return updateManager?.CurrentVersion?.ToFullString() ?? "Not Installed";
    }

    [McpServerTool]
    [Description("Check if there is an update for this MCP server")]
    public static async Task<bool> IsUpdateAvailable()
    {
        UpdateManager? updateManager = UpdateManager.Current;
        if (updateManager is null) return false;

        var update = await updateManager.CheckForUpdatesAsync();
        return update is not null;
    }

    [McpServerTool]
    [Description("Install the latest update for this MCP server if it available. It will download and apply the update, and terminate this process.")]
    public static async Task<bool> InstallUpdate()
    {
        UpdateManager? updateManager = UpdateManager.Current;
        if (updateManager is null) return false;

        var update = await updateManager.CheckForUpdatesAsync();
        if (update is null) return false;

        await updateManager.DownloadUpdatesAsync(update);

        // We don't restart teh 
        updateManager.ApplyUpdatesAndExit(update);
        return true;
    }
}
