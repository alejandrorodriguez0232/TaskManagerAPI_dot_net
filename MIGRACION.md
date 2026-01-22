# Guía de Migración e Instalación de TaskManager API

Este documento proporciona una guía paso a paso para la migración de datos y la instalación de la aplicación TaskManager API.

## 📋 Requisitos Previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Azure Functions Core Tools](https://docs.microsoft.com/azure/azure-functions/functions-run-local)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Git](https://git-scm.com/downloads)

## 🚀 Proceso de Migración e Instalación

### 1. Clonación del Repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
cd crud_c_sharp_dot_net
```

### 2. Restauración de Paquetes

```bash
cd TaskManagerAPI
dotnet restore
```

### 3. Configuración de la Base de Datos

#### Opción A: Usando migraciones de Entity Framework

1. Asegúrate de que SQL Server LocalDB esté instalado y en ejecución
2. Ejecuta las migraciones para crear la base de datos:

```bash
# En la carpeta del proyecto TaskManagerAPI
dotnet ef database update
```

#### Opción B: Usando scripts SQL

1. Ejecuta el script de base de datos ubicado en `Database/Scripts/`
2. Asegúrate de actualizar la cadena de conexión en `local.settings.json` si es necesario

### 4. Configuración del Entorno

1. Copia el archivo `local.settings.example.json` a `local.settings.json`
2. Configura las cadenas de conexión y otras configuraciones según sea necesario

### 5. Ejecución de la Aplicación

#### Desarrollo Local

```bash
# En la carpeta TaskManagerAPI
func start
```

#### Producción

1. Publica la aplicación:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
2. Despliega los archivos en tu servidor de producción

## 🔄 Migración de Datos

### 1. Exportación de Datos (Origen)

Si estás migrando desde otro sistema, exporta los datos a un formato compatible (CSV, JSON, SQL).

### 2. Transformación de Datos

1. Prepara los datos para que coincidan con el esquema de la base de datos
2. Crea scripts o utilidades para la transformación si es necesario

### 3. Importación de Datos

1. Usa herramientas como SQL Server Management Studio o `sqlcmd` para importar datos:
   ```bash
   sqlcmd -S (localdb)\\mssqllocaldb -d TaskManagerDB -i ruta/al/archivo.sql
   ```
2. O usa la API para importar datos mediante scripts o herramientas como Postman

## 🧪 Verificación

1. Verifica que la aplicación se inicia correctamente
2. Realiza pruebas en los endpoints para confirmar que los datos se han migrado correctamente
3. Verifica la integridad de los datos

## 📊 Resolución de Problemas Comunes

### Error: "No se puede conectar a la base de datos"
- Verifica que SQL Server LocalDB esté en ejecución
- Comprueba la cadena de conexión en `local.settings.json`

### Error: "Las migraciones están pendientes"
```bash
dotnet ef database update
```

### Error: "Puerto en uso"
```bash
# Encuentra el proceso que usa el puerto
netstat -ano | findstr :7071

# Luego termina el proceso o cambia el puerto en local.settings.json
```

## 🔄 Actualizaciones Futuras

1. Realiza copias de seguridad regulares de la base de datos
2. Documenta cualquier cambio en el esquema de la base de datos
3. Actualiza esta guía según sea necesario para futuras versiones

---

📌 **Nota:** Asegúrate de probar todo el proceso en un entorno de desarrollo antes de ejecutarlo en producción.
