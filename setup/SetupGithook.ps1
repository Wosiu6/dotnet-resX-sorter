try {
    dotnet tool restore --interactive --verbosity minimal --configfile $PSScriptRoot/NuGet.Config
}
catch {
    Write-Host "Error restoring dotnet tool: $_" -ForegroundColor Red
}

try {
    $ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
    $SourcePath = Join-Path -Path $ScriptDir -ChildPath "..\git\hooks\pre-commit"
    $DestinationPath = Join-Path -Path $ScriptDir -ChildPath "..\.git\hooks\pre-commit"

    Copy-Item -Path $SourcePath -Destination $DestinationPath -Force
    icacls $DestinationPath /grant Everyone:F

    Write-Host "Git hook setup completed successfully" -ForegroundColor Green
}
catch {
    Write-Host "Error moving git hook: $_" -ForegroundColor Red
}