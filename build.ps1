$ErrorActionPreference = 'Stop'
& dotnet build (Join-Path $PSScriptRoot 'LiveSkillsMenu.csproj') -c Release -o (Join-Path $PSScriptRoot 'dist')
if ($LASTEXITCODE) { throw 'Build failed.' }
