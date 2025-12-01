# Guía de Pruebas - CutSummary y SubjectSummary

## 📋 Pasos para Testear los Cambios

### 1. Crear la Migración de Base de Datos

Primero, necesitas crear una migración para las nuevas entidades `CutSummary` y `SubjectSummary`.

**Ejecuta en PowerShell (desde la raíz del proyecto):**

```powershell
dotnet ef migrations add AddCutSummaryAndSubjectSummary --project Infrastructure --startup-project WebAPI
```

Este comando:
- ✅ Analiza los cambios en las entidades
- ✅ Genera el código SQL necesario para crear las tablas
- ✅ Crea los archivos de migración en `Infrastructure/Migrations/`

### 2. Revisar la Migración Generada

Antes de aplicar, revisa el archivo de migración generado:

**Ubicación:** `Infrastructure/Migrations/[Fecha]_AddCutSummaryAndSubjectSummary.cs`

Verifica que incluya:
- ✅ Creación de tabla `cut_summaries`
- ✅ Creación de tabla `subject_summaries`
- ✅ Creación de tabla de relación `cut_summary_evaluation_sessions`
- ✅ Índices únicos correctos
- ✅ Foreign keys correctas

### 3. Aplicar la Migración

**Ejecuta en PowerShell:**

```powershell
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

Este comando:
- ✅ Aplica la migración a la base de datos
- ✅ Crea las tablas en PostgreSQL
- ✅ Configura todas las relaciones y restricciones

### 4. Verificar en la Base de Datos

**Conecta a PostgreSQL y ejecuta:**

```sql
-- Ver las nuevas tablas
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN ('cut_summaries', 'subject_summaries', 'cut_summary_evaluation_sessions')
ORDER BY table_name;

-- Ver la estructura de cut_summaries
SELECT 
    column_name,
    data_type,
    is_nullable,
    column_default
FROM information_schema.columns
WHERE table_name = 'cut_summaries'
ORDER BY ordinal_position;

-- Ver la estructura de subject_summaries
SELECT 
    column_name,
    data_type,
    is_nullable,
    column_default
FROM information_schema.columns
WHERE table_name = 'subject_summaries'
ORDER BY ordinal_position;

-- Verificar índices únicos
SELECT 
    indexname,
    tablename,
    indexdef
FROM pg_indexes
WHERE tablename IN ('cut_summaries', 'subject_summaries');
```

### 5. Compilar el Proyecto

**Verifica que todo compile correctamente:**

```powershell
dotnet build
```

### 6. Ejecutar el Proyecto

**Inicia la API:**

```powershell
cd WebAPI
dotnet run
```

Verifica que:
- ✅ La aplicación inicia sin errores
- ✅ No hay errores de dependencias
- ✅ Los repositorios están registrados correctamente

### 7. Pruebas Manuales (Opcional)

Puedes crear endpoints de prueba o usar herramientas como Postman para verificar:

#### 7.1. Verificar que los Repositorios Funcionan

Puedes crear un endpoint temporal en `WebAPI/Controllers/` para probar:

```csharp
[HttpGet("test-cut-summary")]
public async Task<IActionResult> TestCutSummary()
{
    // Obtener un CutSummaryId de prueba
    var cutSummaryId = new CutSummaryId(Guid.NewGuid());
    var result = await _cutSummaryRepository.GetByIdAsync(cutSummaryId);
    return Ok(result);
}
```

#### 7.2. Verificar Creación de Entidades

Puedes probar crear un `CutSummary` manualmente desde la base de datos:

```sql
-- Primero, obtener IDs válidos de las tablas relacionadas
SELECT id_cut, id_professor, id_subject, id_module, id_program, id_period
FROM evaluation_sessions
LIMIT 1;

-- Crear un CutSummary de prueba (reemplaza los IDs con valores reales)
INSERT INTO cut_summaries (
    id_cut_summary,
    id_cut,
    id_professor,
    id_subject,
    id_module,
    id_program,
    id_period,
    summary,
    created_at
) VALUES (
    gen_random_uuid(),
    'ID_CUT_AQUI',
    'ID_PROFESSOR_AQUI',
    'ID_SUBJECT_AQUI',
    'ID_MODULE_AQUI',
    'ID_PROGRAM_AQUI',
    'ID_PERIOD_AQUI',
    'Resumen de prueba del corte',
    NOW()
);

-- Verificar que se creó
SELECT * FROM cut_summaries;
```

## 🔍 Verificación de Integridad

### Verificar Relaciones

```sql
-- Verificar que las foreign keys funcionan
SELECT 
    cs.id_cut_summary,
    cs.summary,
    c.cut_number,
    p.full_name as professor_name,
    s.name as subject_name
FROM cut_summaries cs
JOIN cuts c ON cs.id_cut = c.id_cut
JOIN professors p ON cs.id_professor = p.id_professor
JOIN subjects s ON cs.id_subject = s.id_subject
LIMIT 5;
```

### Verificar Restricciones Únicas

```sql
-- Intentar crear un duplicado (debe fallar)
-- Esto verifica que el índice único funciona
INSERT INTO cut_summaries (
    id_cut_summary,
    id_cut,
    id_professor,
    id_subject,
    id_module,
    id_program,
    id_period,
    summary,
    created_at
) 
SELECT 
    gen_random_uuid(),
    id_cut,
    id_professor,
    id_subject,
    id_module,
    id_program,
    id_period,
    'Duplicado',
    NOW()
FROM cut_summaries
LIMIT 1;
-- Esto debería dar error de violación de índice único
```

## 🚨 Solución de Problemas

### Error: "Table already exists"

**Solución:**
```powershell
# Eliminar la migración si no se ha aplicado
dotnet ef migrations remove --project Infrastructure --startup-project WebAPI

# O eliminar manualmente las tablas en PostgreSQL
DROP TABLE IF EXISTS cut_summary_evaluation_sessions;
DROP TABLE IF EXISTS subject_summaries;
DROP TABLE IF EXISTS cut_summaries;
```

### Error: "Foreign key constraint violation"

**Solución:**
- Verifica que los IDs que usas existen en las tablas relacionadas
- Asegúrate de que las tablas base (cuts, professors, subjects, etc.) tengan datos

### Error: "Column does not exist"

**Solución:**
- Verifica que la migración se aplicó correctamente
- Revisa el archivo de migración generado
- Asegúrate de que el nombre de las columnas coincide con la configuración

## ✅ Checklist de Verificación

- [ ] Migración creada exitosamente
- [ ] Migración aplicada sin errores
- [ ] Tablas `cut_summaries` y `subject_summaries` existen
- [ ] Tabla de relación `cut_summary_evaluation_sessions` existe
- [ ] Índices únicos creados correctamente
- [ ] Foreign keys funcionan
- [ ] Proyecto compila sin errores
- [ ] API inicia sin errores
- [ ] Repositorios registrados en DependencyInjection

## 📝 Próximos Pasos

Una vez verificados los cambios:

1. **Crear servicios** que detecten cuándo se completa un corte
2. **Crear servicios** que generen automáticamente los resúmenes
3. **Crear endpoints** para consultar los resúmenes
4. **Crear casos de uso** (UseCases) para la lógica de negocio

---

¡Listo! Con estos pasos deberías poder testear completamente los cambios realizados.











