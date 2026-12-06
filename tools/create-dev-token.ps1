# creates an access token that only a locally running api accepts and stores it in the user secrets for use by src/Api/Api.http
# the same name always identifies the same user, so use different names to test with multiple users
param([string]$Name = "dev")

$project = "$PSScriptRoot/../src/Api"
$token = dotnet user-jwts create --project $project --name $Name --audience desic-api --output token
if ($LASTEXITCODE -ne 0) { throw "The token could not be created: $token" }
dotnet user-secrets set "HttpFile:AccessToken" $token --project $project | Out-Null
if ($LASTEXITCODE -ne 0) { throw "The token could not be stored in the user secrets" }
$token
