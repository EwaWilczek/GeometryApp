# ===================================================
# Skrypt do wypchniecia projektu na GitHub
# ===================================================

$git = "C:\Program Files\Git\bin\git.exe"

Write-Host "Resource Management System - Push do GitHub" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Sprawdź czy mamy commity
$hasCommits = & $git log --oneline 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "Brak commitów! Tworzę pierwszy commit..." -ForegroundColor Yellow
    & $git add .
    & $git commit -m "Initial commit: Complete Resource Management System"
}

Write-Host "Wypychanie kodu na GitHub..." -ForegroundColor Green
Write-Host ""
Write-Host "UWAGA: Gdy pojawi się zapytanie o hasło, wklej swój Personal Access Token!" -ForegroundColor Yellow
Write-Host ""

# Push
& $git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "✓ SUKCES! Projekt został wysłany na GitHub!" -ForegroundColor Green
    Write-Host "Sprawdź: https://github.com/EwaWilczek/ResourceManagementSystem" -ForegroundColor Cyan
} else {
    Write-Host ""
    Write-Host "✗ Wystąpił błąd podczas push." -ForegroundColor Red
    Write-Host "Upewnij się, że:"
    Write-Host "  1. Repozytorium istnieje na GitHub"
    Write-Host "  2. Używasz poprawnego tokena dostępu"
    Write-Host "  3. Token ma uprawnienia 'repo'"
}
