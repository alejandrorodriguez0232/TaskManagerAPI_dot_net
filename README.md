# TaskManager API - .NET con Azure Functions

API de gestión de tareas construida con .NET 8 y Azure Functions, lista para ejecutar localmente.

## 🚀 Comenzando

### Requisitos Mínimos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Azure Functions Core Tools](https://docs.microsoft.com/azure/azure-functions/functions-run-local)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) (viene con Visual Studio)

### 📦 Instalación en 3 Pasos

#### Paso 1: Clonar y preparar
```bash
cd TaskManagerAPI
```

#### Paso 2: Configurar proyecto
```powershell
# Windows PowerShell (ejecutar como administrador)
.\setup.ps1

# Si falla, instala el módulo SqlServer:
# Install-Module -Name SqlServer -Force -AllowClobber
```

#### Paso 3: Ejecutar aplicación
```bash
# Opción 1: Usar el script de ejecución
.\run.ps1

# Opción 2: Manual
cd TaskManagerAPI
func start
```

## 📡 Endpoints de la API

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET    | /api/tasks | Obtener todas las tareas |
| GET    | /api/tasks/{id} | Obtener tarea por ID |
| POST   | /api/tasks | Crear nueva tarea |
| PUT    | /api/tasks/{id} | Actualizar tarea |
| DELETE | /api/tasks/{id} | Eliminar tarea |
| PATCH  | /api/tasks/{id}/toggle | Cambiar estado de completado |

## 🧪 Ejemplos de Uso

### Crear tarea
```bash
curl -X POST http://localhost:7071/api/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Reunión de equipo",
    "description": "Planificación del sprint",
    "priority": "High"
  }'
```

### Obtener todas las tareas
```bash
curl http://localhost:7071/api/tasks
```

### Actualizar tarea
```bash
curl -X PUT http://localhost:7071/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Reunión actualizada",
    "description": "Nueva agenda",
    "priority": "Medium"
  }'
```

## 🗄️ Base de Datos
El proyecto usa Entity Framework Core con SQL Server LocalDB por defecto:

- **Cadena de conexión**: `Server=(localdb)\mssqllocaldb;Database=TaskManagerDB`
- **ORM**: Entity Framework Core 8
- **Datos iniciales**: Se insertan automáticamente 4 tareas de ejemplo

## 🚨 Solución de Problemas

### Error: "Cannot find functions project"
```bash
# Asegúrate de estar en la carpeta correcta
cd TaskManagerAPI

# Verifica que exista host.json
dir host.json
```

### Error: "SQL Server not found"
1. Asegúrate de tener SQL Server LocalDB instalado
2. O cambia a SQLite modificando Program.cs

### Error: "Port already in use"
```bash
# Cambia el puerto
func start --port 7071
```

## 📄 Licencia
Este proyecto es para fines educativos y demostrativos.
