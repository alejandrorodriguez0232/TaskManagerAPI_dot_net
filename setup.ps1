param([switch]$SkipDbSetup)

Write-Host "=== Configuración de Proyecto TaskManagerAPI ===" -ForegroundColor Green

# 1. Verificar .NET 8 SDK
Write-Host "1. Verificando .NET 8 SDK..." -ForegroundColor Cyan
$dotnetVersion = (dotnet --version)
if ($LASTEXITCODE -ne 0) {
    Write-Error "❌ .NET 8 SDK no está instalado. Por favor, instálalo desde: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
}
Write-Host "   .NET $dotnetVersion está instalado" -ForegroundColor Green

# 2. Verificar Azure Functions Core Tools
Write-Host "`n2. Verificando Azure Functions Core Tools..." -ForegroundColor Cyan
try {
    $funcVersion = (func --version)
    Write-Host "   Azure Functions Core Tools $funcVersion está instalado" -ForegroundColor Green
} catch {
    Write-Warning "⚠️ Azure Functions Core Tools no está instalado o no está en el PATH."
    Write-Host "   Instalación recomendada:"
    Write-Host "   - Opción 1 (recomendada): Instalar desde el instalador de Microsoft"
    Write-Host "     https://aka.ms/install-azure-functions-core-tools"
    Write-Host "   - Opción 2: Instalar vía npm: npm install -g azure-functions-core-tools@4 --unsafe-perm true"
    Write-Host "   - Opción 3: Instalar vía Chocolatey: choco install azure-functions-core-tools-4"
    exit 1
}

# 3. Restaurar paquetes NuGet
Write-Host "`n3. Restaurando paquetes NuGet..." -ForegroundColor Cyan
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Error "❌ Error al restaurar los paquetes NuGet"
    exit 1
}

# 4. Compilar el proyecto
Write-Host "`n4. Compilando proyecto..." -ForegroundColor Cyan
dotnet build --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Error "❌ Error al compilar el proyecto"
    exit 1
}

# 5. Configurar base de datos SQLite
if (-not $SkipDbSetup) {
    Write-Host "`n5. Configurando base de datos SQLite..." -ForegroundColor Cyan
    
    # Verificar si el archivo de base de datos ya existe
    $dbFile = "taskmanager.db"
    if (Test-Path $dbFile) {
        Write-Host "   La base de datos SQLite ya existe. Se eliminará y se creará una nueva." -ForegroundColor Yellow
        Remove-Item $dbFile -Force -ErrorAction SilentlyContinue
    }
    
    # Aplicar migraciones
    Write-Host "   Aplicando migraciones..." -ForegroundColor Cyan
    dotnet ef database update --configuration Release
    
    if ($LASTEXITCODE -ne 0) {
        Write-Error "❌ Error al aplicar migraciones"
        exit 1    }
    
    Write-Host "   Base de datos SQLite configurada correctamente" -ForegroundColor Green
} else {
    Write-Host "`n5. Configuración de base de datos omitida (usando -SkipDbSetup)" -ForegroundColor Yellow
}

Write-Host "`n=== Configuración completada ===" -ForegroundColor Green
Write-Host "`nPara ejecutar la aplicación:" -ForegroundColor Cyan
Write-Host "1. Navega a la carpeta del proyecto: cd $PSScriptRoot"
Write-Host "2. Ejecuta: .\run.ps1"
Write-Host "   La API estará disponible en: http://localhost:7071/api" -ForegroundColor Green