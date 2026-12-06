Push-Location "$PSScriptRoot/.." # so this can be run from any directory
try {
    $fileToKeep = ".editorconfig"
    foreach ($project in "./src/Infrastructure.Data.Sqlite", "./src/Infrastructure.Data.SqlServer") {
        Get-ChildItem -Path "$project/Migrations" -File | Where-Object { $_.Name -ne $fileToKeep } | Remove-Item -Force
        dotnet ef migrations add Initial --context ApplicationDbContext --project $project
    }
}
finally {
    Pop-Location
}
