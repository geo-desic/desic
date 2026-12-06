Push-Location "$PSScriptRoot/.." # so this can be run from any directory (also needed for global.json, which configures the test runner)
try {
    dotnet test --solution Desic.slnx -- --coverage --coverage-output-format cobertura --coverage-settings code-coverage.runsettings --report-xunit-trx --results-directory TestResults
    ReportGenerator -targetdir:coverage-report -reports:"TestResults/**.cobertura.xml"
}
finally {
    Pop-Location
}
