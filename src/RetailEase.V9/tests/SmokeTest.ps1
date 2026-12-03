param(
    [string]$BaseUrl = "http://127.0.0.1:5187"
)

$response = Invoke-RestMethod -Uri "$($BaseUrl.TrimEnd('/'))/health/live" -Method Get -TimeoutSec 10
if ($response.status -ne "Healthy") {
    throw "Unexpected liveness response."
}

Write-Output "Liveness endpoint returned Healthy."
