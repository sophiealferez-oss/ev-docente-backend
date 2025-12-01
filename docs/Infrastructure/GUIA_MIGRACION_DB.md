# Guía de Migración de Base de Datos - PowerShell

## 🔧 Paso 1: Restaurar las Herramientas de .NET

El error indica que necesitas restaurar las herramientas de dotnet, específicamente `dotnet-ef`.

**Ejecuta en PowerShell:**

```powershell
dotnet tool restore
```

Esto instalará todas las herramientas necesarias, incluyendo `dotnet-ef`.

---

## 📝 Paso 2: Verificar la Cadena de Conexión

Antes de migrar, asegúrate de tener configurada la cadena de conexión en `WebAPI/appsettings.Development.json`:

**Abre el archivo:** `WebAPI/appsettings.Development.json`

**Debe tener esta estructura:**

```json
{
  "ConnectionStrings": {
    "Database": "Host=localhost;Port=5432;Database=nombre_base_datos;Username=tu_usuario;Password=tu_contraseña"
  }
}
```

**Ejemplo con valores reales:**

```json
{
  "ConnectionStrings": {
    "Database": "Host=localhost;Port=5432;Database=EvaluacionDocente;Username=postgres;Password=mi_password"
  }
}
```

---

## 🗄️ Paso 3: Aplicar las Migraciones

Una vez que tengas la cadena de conexión configurada, aplica las migraciones:

**Ejecuta en PowerShell (desde la raíz del proyecto):**

```powershell
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

Este comando:

- ✅ Lee la cadena de conexión de `appsettings.Development.json`
- ✅ Aplica todas las migraciones pendientes
- ✅ Crea/actualiza las tablas en la base de datos
- ✅ Incluye la tabla `AiUsageLogs` que creamos

---

## 🔍 Verificar que Funcionó

Después de ejecutar la migración, verifica en tu base de datos PostgreSQL:

**Conecta a PostgreSQL y ejecuta:**

```sql
-- Ver todas las tablas
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
ORDER BY table_name;

-- Verificar que existe la tabla AiUsageLogs
SELECT * FROM "AiUsageLogs" LIMIT 1;

-- Ver todas las migraciones aplicadas
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
```

---

## 🚨 Solución de Problemas

### Error: "Connection string 'Database' not found"

**Solución:**

1. Verifica que `appsettings.Development.json` existe en la carpeta `WebAPI`
2. Verifica que tiene la sección `ConnectionStrings` con la clave `Database`
3. Asegúrate de que el formato JSON es válido

### Error: "Unable to connect to database"

**Solución:**

1. Verifica que PostgreSQL está corriendo:

   ```powershell
   # En Windows, verifica el servicio
   Get-Service -Name postgresql*
   ```

2. Verifica la cadena de conexión:

   - Host correcto (localhost o IP)
   - Puerto correcto (5432 por defecto)
   - Nombre de base de datos existe
   - Usuario y contraseña correctos

3. Crea la base de datos si no existe:
   ```sql
   CREATE DATABASE "EvaluacionDocente";
   ```

### Error: "dotnet-ef command not found"

**Solución:**

```powershell
# Instalar dotnet-ef globalmente
dotnet tool install --global dotnet-ef

# O restaurar herramientas del proyecto
dotnet tool restore
```

---

## 📋 Comandos Completos (Copia y Pega)

**Secuencia completa en PowerShell:**

```powershell
# 1. Navegar a la raíz del proyecto
cd C:\Users\otros\INNOVACION\DOCENTES\MicroServicio-Evaluacion-Docente

# 2. Restaurar herramientas
dotnet tool restore

# 3. Verificar que dotnet-ef está disponible
dotnet ef --version

# 4. Aplicar migraciones
dotnet ef database update --project Infrastructure --startup-project WebAPI

# 5. (Opcional) Ver el estado de las migraciones
dotnet ef migrations list --project Infrastructure --startup-project WebAPI
```

---

## 🎯 Comandos Útiles Adicionales

### Ver todas las migraciones disponibles:

```powershell
dotnet ef migrations list --project Infrastructure --startup-project WebAPI
```

### Crear una nueva migración:

```powershell
dotnet ef migrations add NombreMigracion --project Infrastructure --startup-project WebAPI
```

### Eliminar la última migración (si no se ha aplicado):

```powershell
dotnet ef migrations remove --project Infrastructure --startup-project WebAPI
```

### Eliminar la base de datos (¡CUIDADO!):

```powershell
dotnet ef database drop --project Infrastructure --startup-project WebAPI
```

---

## ✅ Checklist de Verificación

- [ ] PostgreSQL está corriendo
- [ ] Base de datos creada
- [ ] `appsettings.Development.json` configurado con cadena de conexión
- [ ] `dotnet tool restore` ejecutado exitosamente
- [ ] `dotnet ef database update` ejecutado sin errores
- [ ] Tablas creadas en la base de datos
- [ ] Tabla `AiUsageLogs` existe

---

## 📝 Notas Importantes

1. **Siempre usa `--startup-project WebAPI`** porque es donde está el `appsettings.Development.json`

2. **El proyecto de migraciones es `Infrastructure`** porque ahí están las migraciones

3. **La cadena de conexión se lee de `appsettings.Development.json`** en modo desarrollo

4. **Si cambias la cadena de conexión**, no necesitas recrear migraciones, solo ejecutar `database update` de nuevo

---

¡Listo! Con estos pasos deberías poder migrar tu base de datos correctamente.
