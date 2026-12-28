# Builds the netstandard2.1 libraries into the Unity package.
$ErrorActionPreference = 'Stop'

$solution = Join-Path $PSScriptRoot '..\DotNet\NetPlayLibStandard\NetPlayLibStandard.slnx'
dotnet build $solution -c Release
if ($LASTEXITCODE -ne 0) { throw 'The build failed.' }

$output = Join-Path $PSScriptRoot '..\DotNet\NetPlayLibStandard\GameRelayClientStandard\bin\Release\netstandard2.1'
$core = Join-Path $PSScriptRoot '..\DotNet\NetPlayLibStandard\NetPlayLibStandard\bin\Release\netstandard2.1'
$plugins = Join-Path $PSScriptRoot 'com.kemservice.netplaylib\Runtime\Plugins'

# Newtonsoft.Json is not copied: the package depends on Unity's own.
foreach ($name in 'NetPlayLibStandard.dll', 'NetPlayLibStandard.xml', 'System.Threading.Channels.dll') {
    Copy-Item (Join-Path $core $name) $plugins
}
foreach ($name in 'GameRelayClientStandard.dll', 'GameRelayClientStandard.xml') {
    Copy-Item (Join-Path $output $name) $plugins
}
