$root = $PSScriptRoot

$projects = @(
    @{ Name = "MigrationService"; Path = "src\MigrationService\TrueCode.MigrationService" },
    @{ Name = "UserService.Api";  Path = "src\UserService\TrueCode.UserService.Api" },
    @{ Name = "FinanceService.Api"; Path = "src\FinanceService\TrueCode.FinanceService.Api" },
    @{ Name = "CurrencyWorker";   Path = "src\CurrencyWorker\TrueCode.CurrencyWorker" },
    @{ Name = "ApiGateway";       Path = "src\ApiGateway\TrueCode.ApiGateway" }
)

foreach ($p in $projects) {
    $fullPath = Join-Path $root $p.Path
    Write-Host "Starting $($p.Name)..." -ForegroundColor Cyan
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$fullPath'; dotnet run" -WindowStyle Normal
    if ($p.Name -eq "MigrationService") {
        Write-Host "Waiting 5s for migrations to apply..." -ForegroundColor Yellow
        Start-Sleep -Seconds 5
    }
}

Write-Host ""
Write-Host "All services started!" -ForegroundColor Green
Write-Host "  ApiGateway:       https://localhost:9552"  -ForegroundColor White
Write-Host "  UserService:      https://localhost:9556/swagger" -ForegroundColor White
Write-Host "  FinanceService:   https://localhost:9554/swagger" -ForegroundColor White
Write-Host "  CurrencyWorker:   (background worker, no HTTP)" -ForegroundColor White
