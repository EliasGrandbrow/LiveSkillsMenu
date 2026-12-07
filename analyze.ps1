param([switch]$Check)
$ErrorActionPreference = 'Stop'
& dotnet build (Join-Path $PSScriptRoot 'LiveSkillsMenu.csproj') -c Release -warnaserror
if ($LASTEXITCODE) { throw 'Analysis failed.' }
