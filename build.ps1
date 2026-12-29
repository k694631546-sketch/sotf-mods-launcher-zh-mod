param(
    [string]$GamePath = "F:\SteamLibrary\steamapps\common\Sons Of The Forest",
    [string]$ProjectAlias = "_Redloader",
    [string]$Configuration = "Release",
    [string]$Dotnet = "dotnet"
)

$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "SotfModsLauncherZh\SotfModsLauncherZh.csproj"

if (-not (Test-Path (Join-Path $GamePath "$ProjectAlias\net6\RedLoader.dll"))) {
    throw "找不到 RedLoader.dll。请通过 -GamePath 指定已安装 RedLoader 0.8.6 的 Sons Of The Forest 游戏目录。"
}

& $Dotnet build $project -c $Configuration `
    "-p:GamePath=$GamePath" `
    "-p:ProjectAlias=$ProjectAlias"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host ""
Write-Host "构建完成："
Write-Host "  DLL: SotfModsLauncherZh\bin\$Configuration\net6.0\SotfModsLauncherZh.dll"
Write-Host "  ZIP: ReleaseBuild\SotfModsLauncherZh-1.0.0.zip"
