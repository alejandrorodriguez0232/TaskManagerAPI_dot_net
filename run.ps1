# Cambiar al directorio del proyecto (donde está el .csproj)
Set-Location ".\TaskManagerAPI"

Write-Host "Iniciando TaskManager API..." -ForegroundColor Cyan
Write-Host "Restaurando dependencias..." -ForegroundColor Cyan
dotnet restore

Write-Host "Compilando proyecto..." -ForegroundColor Cyan
dotnet build --configuration Release --no-restore

Write-Host "Aplicando migraciones de base de datos..." -ForegroundColor Cyan
dotnet ef database update --configuration Release

Write-Host "`nIniciando Azure Functions..." -ForegroundColor Cyan
Write-Host "La API estará disponible en: http://localhost:7071/api" -ForegroundColor Green
Write-Host "Presiona Ctrl+C para detener" -ForegroundColor Yellow

# Iniciar Azure Functions
func start --port 7071