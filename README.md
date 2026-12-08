# Velopack MCP demo (.NET 11)

A native AOT, self-contained **stdio** MCP server. Agents launch the published
executable and communicate over stdin/stdout; there is no HTTP port or service
to start. Logs go to stderr. End users do not need .NET installed.

The project is `Velopack.McpDemo.CSharp`; its Velopack **package ID** is
`Velopack.McpDemo`. The package ID does not change the executable's name.

## Publish and test locally

Development requires the **.NET 11 SDK**. The root `global.json` selects .NET 11.
Because this project enables Native AOT, Windows also needs the Visual Studio
**Desktop development with C++** workload and a Windows SDK; macOS needs Xcode
Command Line Tools. Publish on the matching OS: Native AOT cannot cross-compile
from Windows to macOS.

### Windows x64 (PowerShell)

Run from the requested working folder:

```powershell
Set-Location E:\Velopack\velopack.mcp
dotnet tool restore
dotnet publish .\Velopack.McpDemo.CSharp\Velopack.McpDemo.CSharp.csproj -c Release --self-contained -r win-x64 -p:Version=0.1.0 -o .\artifacts\publish\win-x64
```

Open **this folder** in VS Code. Its `.vscode\mcp.json` launches
`artifacts\publish\win-x64\Velopack.McpDemo.CSharp.exe` directly. Run **MCP: List
Servers**, start `Velopack.McpDemo.CSharp`, and approve its tools in Copilot Chat.
After editing code, repeat `dotnet publish` and restart the MCP server. Stop the
running server before publishing again so it does not lock the executable.

### macOS Apple Silicon (Terminal)

From your checkout's root directory:

```bash
dotnet tool restore
dotnet publish ./Velopack.McpDemo.CSharp/Velopack.McpDemo.CSharp.csproj -c Release --self-contained -r osx-arm64 -p:Version=0.1.0 -o ./artifacts/publish/osx-arm64
```

For local VS Code testing on macOS, set the server's `command` in
`.vscode/mcp.json` to the absolute path of
`artifacts/publish/osx-arm64/Velopack.McpDemo.CSharp`. Keep `"args": []`.
The macOS build targets Apple Silicon, not Intel or a universal binary.

### Test without configuring an agent

The optional [MCP Inspector](https://modelcontextprotocol.io/docs/tools/inspector)
requires a supported Node.js version and npm. After publishing, list the tools
and make a deterministic smoke-test call on Windows:

```powershell
npx -y @modelcontextprotocol/inspector --cli .\artifacts\publish\win-x64\Velopack.McpDemo.CSharp.exe --method tools/list
npx -y @modelcontextprotocol/inspector --cli .\artifacts\publish\win-x64\Velopack.McpDemo.CSharp.exe --method tools/call --tool-name get_random_number --tool-arg min=7 --tool-arg max=8
```

Expect the random-number call to return `7`. On macOS, use
`./artifacts/publish/osx-arm64/Velopack.McpDemo.CSharp` as the executable argument.
Omit `--cli` and the `--method`/`--tool-*` arguments to open the browser Inspector.
The same commands can test an installed app by substituting its executable path.

In an agent, ask **"Use the Velopack MCP demo to generate 3 random numbers between
1 and 100."** Available tools include:

| Tool | Purpose |
| --- | --- |
| `get_random_number` | Offline MCP smoke test; requires no account. |
| `get_current_version` | Shows the installed Velopack version, or `Not Installed` for an unpackaged publish. |
| `is_update_available` | Checks Flow for an update when running as an installed app. |
| `install_update` | Downloads/applies an available update and exits the server; reconnect the agent afterward. |

Use the random-number tool first. Running the executable alone appears to wait:
it is waiting for MCP messages, not ordinary terminal input.

## Connect an agent after installing

Install the matching platform's Velopack installer, then merge the appropriate
configuration below into your agent settings. The installer does not register
MCP settings automatically. Restart/reconnect the agent and approve its tools.

Default executable locations:

| Platform | Executable to put in `command` |
| --- | --- |
| Windows | `C:\Users\alice\AppData\Local\Velopack.McpDemo\current\Velopack.McpDemo.CSharp.exe` |
| macOS, all users | `/Applications/Velopack.McpDemo.app/Contents/MacOS/Velopack.McpDemo.CSharp` |
| macOS, current user | `/Users/alice/Applications/Velopack.McpDemo.app/Contents/MacOS/Velopack.McpDemo.CSharp` |

Replace `alice` and any custom install location. Resolve the Windows path with
`Join-Path $env:LOCALAPPDATA 'Velopack.McpDemo\current\Velopack.McpDemo.CSharp.exe'`.
Use an absolute path: clients do not uniformly expand `%LOCALAPPDATA%`, `$HOME`,
or `~` in JSON. Double backslashes in JSON strings.

Point directly at the executable, not an installer, shortcut, `Update.exe`,
`open`, or `start`, so the agent keeps the stdio connection. End users need no
arguments, .NET SDK, `vpk`, or Flow publisher API key.

All Windows examples below work on macOS after replacing `command` with the
appropriate macOS path above. For example:

```json
{
  "command": "/Applications/Velopack.McpDemo.app/Contents/MacOS/Velopack.McpDemo.CSharp",
  "args": []
}
```

### GitHub Copilot in VS Code

Merge into `.vscode\mcp.json`, replacing the local-publish entry, or use **MCP:
Open User Configuration** for user-wide configuration. VS Code uses `servers`,
not `mcpServers`.

```json
{
  "servers": {
    "Velopack.McpDemo.CSharp": {
      "type": "stdio",
      "command": "C:\\Users\\alice\\AppData\\Local\\Velopack.McpDemo\\current\\Velopack.McpDemo.CSharp.exe",
      "args": []
    }
  }
}
```

### GitHub Copilot CLI

Merge into `~/.copilot/mcp-config.json` (on Windows,
`%USERPROFILE%\.copilot\mcp-config.json`). This is not VS Code's configuration.

```json
{
  "mcpServers": {
    "velopack": {
      "type": "local",
      "command": "C:\\Users\\alice\\AppData\\Local\\Velopack.McpDemo\\current\\Velopack.McpDemo.CSharp.exe",
      "args": [],
      "tools": ["*"]
    }
  }
}
```

### Claude Code and Claude Desktop

For **Claude Code**, merge into the project's `.mcp.json` and accept the
project-server approval prompt. Use `/mcp` to check the connection.

For **Claude Desktop**, merge the same JSON into
`%APPDATA%\Claude\claude_desktop_config.json` on Windows or
`~/Library/Application Support/Claude/claude_desktop_config.json` on macOS.

```json
{
  "mcpServers": {
    "velopack": {
      "type": "stdio",
      "command": "C:\\Users\\alice\\AppData\\Local\\Velopack.McpDemo\\current\\Velopack.McpDemo.CSharp.exe",
      "args": []
    }
  }
}
```

### Codex CLI and IDE extension

Codex uses **TOML, not MCP JSON**. Add this to `~/.codex/config.toml` or the
trusted project's `.codex/config.toml`. Single-quoted TOML strings preserve
Windows backslashes without doubling them.

```toml
[mcp_servers.velopack]
command = 'C:\Users\alice\AppData\Local\Velopack.McpDemo\current\Velopack.McpDemo.CSharp.exe'
args = []
```

On macOS, use
`command = '/Applications/Velopack.McpDemo.app/Contents/MacOS/Velopack.McpDemo.CSharp'`.
Check the connection with `codex mcp list` or `/mcp`.

### Cursor

Merge into `.cursor/mcp.json` for a project or `~/.cursor/mcp.json` globally:

```json
{
  "mcpServers": {
    "velopack": {
      "type": "stdio",
      "command": "C:\\Users\\alice\\AppData\\Local\\Velopack.McpDemo\\current\\Velopack.McpDemo.CSharp.exe",
      "args": []
    }
  }
}
```

Enable the server in Cursor's MCP settings. These settings are for local agents;
cloud-hosted agents cannot launch an app installed on your workstation.

## Publish and pack Velopack installers

The local `vpk` tool is pinned to **1.2.161** in `.config/dotnet-tools.json`,
matching the project's Velopack SDK. Restore it with `dotnet tool restore`;
invoke it with `dotnet vpk`, not a potentially different global installation.
The tool manifest allows runtime roll-forward so this pinned tool can run with
the .NET 11 runtime rather than requiring an older runtime alongside it.
`VelopackApp.Build().Run()` runs synchronously before the MCP host so installer
hooks can exit without starting an MCP session.

`dotnet publish` creates the native executable; `dotnet vpk pack` makes the
installer and update packages. `dotnet pack` is the unrelated NuGet packaging
command and is not needed for this installer.

| Platform | RID | Channel | Package ID |
| --- | --- | --- | --- |
| Windows x64 | `win-x64` | `csharp-windows` | `Velopack.McpDemo` |
| macOS Apple Silicon | `osx-arm64` | `csharp-macos` | `Velopack.McpDemo` |

Use the same SemVer version on both platforms and increment it for each release.
An output directory containing an equal/newer version cannot be repacked with
an older version.

### Windows (PowerShell, on Windows)

```powershell
Set-Location E:\Velopack\velopack.mcp
$version = '0.1.0'
dotnet tool restore
dotnet publish .\Velopack.McpDemo.CSharp\Velopack.McpDemo.CSharp.csproj -c Release --self-contained -r win-x64 "-p:Version=$version" -o .\artifacts\publish\win-x64
dotnet vpk pack --packId Velopack.McpDemo --packTitle Velopack.McpDemo --packVersion $version --packDir .\artifacts\publish\win-x64 --mainExe Velopack.McpDemo.CSharp.exe --channel csharp-windows --runtime win-x64 --outputDir .\artifacts\releases\csharp-windows
```

### macOS (Terminal, on macOS)

From the checkout's root directory:

```bash
version='0.1.0'
dotnet tool restore
dotnet publish ./Velopack.McpDemo.CSharp/Velopack.McpDemo.CSharp.csproj -c Release --self-contained -r osx-arm64 "-p:Version=$version" -o ./artifacts/publish/osx-arm64
dotnet vpk pack --packId Velopack.McpDemo --packTitle Velopack.McpDemo --packVersion "$version" --packDir ./artifacts/publish/osx-arm64 --mainExe Velopack.McpDemo.CSharp --channel csharp-macos --runtime osx-arm64 --outputDir ./artifacts/releases/csharp-macos
```

Outputs are under the ignored `artifacts` directory: Windows `Setup.exe` and
portable ZIP, or macOS `.pkg` and portable app ZIP, plus update packages and
channel metadata. The generated macOS bundle is `Velopack.McpDemo.app`.

These are **unsigned development installers**. Windows may show SmartScreen
warnings. For distribution, configure
[code signing](https://docs.velopack.io/packaging/signing); normal macOS
Gatekeeper-approved installation requires Developer ID application/installer
signing and notarization. On a configured Mac, append `--signAppIdentity`,
`--signInstallIdentity`, and `--notaryProfile` with your certificate/profile
names. No signing certificates are stored here.

An installer may launch the app once. Agents should still launch their own
stdio process rather than trying to connect to that instance.

## Publish to Velopack Flow

Use the Flow project with package ID **`Velopack.McpDemo`** and its existing
**`csharp-windows`** and **`csharp-macos`** channels, not the default `win`/`osx`
channels.

The Flow API key is a **publisher credential**, not an MCP setting or part of
the app. Supply it only in the publishing shell or as the GitHub Actions secret
`VPK_API_KEY`. Never commit it, put it in agent settings, or ship it in a package.
Ignored `.env` files are not automatically loaded by these commands.

After packing, publish from PowerShell without putting the literal key in shell
history:

```powershell
$env:VPK_API_KEY = Read-Host 'Velopack Flow API key' -MaskInput
dotnet vpk publish --outputDir .\artifacts\releases\csharp-windows --channel csharp-windows --api-key $env:VPK_API_KEY --waitForLive
Remove-Item Env:\VPK_API_KEY
```

On macOS's default zsh:

```zsh
read -rs 'VPK_API_KEY?Velopack Flow API key: '; echo
export VPK_API_KEY
dotnet vpk publish --outputDir ./artifacts/releases/csharp-macos --channel csharp-macos --api-key "$VPK_API_KEY" --waitForLive
unset VPK_API_KEY
```

Publishing changes the releases users can download. `--waitForLive` waits for
Flow to finish processing. Do not republish the same version to a channel.

### GitHub Actions

Once this folder is hosted in a GitHub repository, the manual **Package MCP
server** workflow (`.github/workflows/package.yml`) restores .NET 11 and local
tools, publishes native executables on matching Windows/macOS runners, packs
both requested channels, and uploads downloadable workflow artifacts.

Enter a SemVer version. Leave **Publish both channels to Velopack Flow**
unchecked to build artifacts without publishing. To publish, configure the
repository secret `VPK_API_KEY` and check that input. CI installers are unsigned;
configure signing before distributing trusted production installers.

## References

- [Example release workflow](https://github.com/thepinkmile/Enigma-NG/blob/main/.github/workflows/deploy-code-breakers.yml)
- [Velopack C# setup](https://docs.velopack.io/getting-started/csharp)
- [Velopack Flow](https://docs.velopack.io/distributing/flow)
- [VS Code MCP](https://code.visualstudio.com/docs/copilot/chat/mcp-servers)
- [Copilot CLI MCP](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-mcp-servers)
- [Claude Code MCP](https://code.claude.com/docs/en/mcp)
- [Codex MCP](https://developers.openai.com/codex/mcp/)
- [Cursor MCP](https://cursor.com/docs/context/mcp)
