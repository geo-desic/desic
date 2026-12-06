Push-Location "$PSScriptRoot/.." # so this can be run from any directory
try {
    dotnet format Desic.slnx --verify-no-changes
}
finally {
    Pop-Location
}
