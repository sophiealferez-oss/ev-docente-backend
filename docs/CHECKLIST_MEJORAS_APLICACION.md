# CHECKLIST DE MEJORAS - MicroServicio Evaluación Docente

## Información del Proyecto

| Campo | Valor |
|-------|-------|
| Fecha de Análisis | Diciembre 2024 |
| Carga Esperada | ~9,000 estudiantes, 72,000 requests en 4 horas |
| Infraestructura | Railway (32GB RAM, 32 CPU) + PostgreSQL externo |
| Enfoque | Moderado (Fixes + Optimizaciones importantes) |

---

## Resumen de Problemas Identificados

| Severidad | Cantidad | Descripción |
|-----------|----------|-------------|
| ALTA | 48 | Bugs potenciales, violación de invariantes, datos inconsistentes |
| MEDIA | 81 | Mantenibilidad reducida, comportamiento inesperado |
| BAJA | 36 | Mejoras de código, consistencia, documentación |
| **TOTAL** | **165** | |

---

## ✅ TAREAS COMPLETADAS (Diciembre 2024)

Las siguientes tareas han sido implementadas:

| # | Tarea | Estado |
|---|-------|--------|
| 1 | Índices de BD faltantes | ✅ COMPLETADO |
| 2 | Constraints únicos (race conditions) | ✅ COMPLETADO |
| 3 | Corregir N+1 Queries | ✅ COMPLETADO |
| 4 | Thread-Safety OpenAIService | ✅ COMPLETADO |
| 5 | Transacciones y SaveChanges | ✅ COMPLETADO |
| 6 | Encapsulamiento Domain | ✅ COMPLETADO |
| 7 | Validaciones en constructores | ✅ COMPLETADO |
| 8 | Manejo de errores UnitOfWork | ✅ COMPLETADO |
| 9 | Dividir GetNextEvaluationStepQueryHandler | ✅ COMPLETADO |
| 10 | Extraer Lógica Duplicada a Servicios | ✅ COMPLETADO |
| 11 | Completar validadores FluentValidation | ✅ COMPLETADO |
| 12 | Habilitar Retry en PostgreSQL | ✅ COMPLETADO |
| 13 | Mejorar manejo de errores en handlers | ✅ COMPLETADO |
| 14 | Agregar Rate Limiting básico | ✅ COMPLETADO |
| 15 | Proteger Controller de Debug | ✅ COMPLETADO |
| 16 | Corregir configuración CORS | ✅ COMPLETADO |
| 17 | Agregar límites a paginación | ✅ COMPLETADO |
| 18 | Agregar filtros IsDeleted a especificaciones | ✅ COMPLETADO |
| 20 | Agregar Domain Events a entidades críticas | ✅ COMPLETADO |
| 21 | Eliminar handler incompleto | ✅ COMPLETADO |

### Tarea 9 y 10: Refactorización de GetNextEvaluationStepQueryHandler

Se crearon los siguientes servicios para dividir las responsabilidades del handler original (685 líneas -> 110 líneas):

- **IEvaluationFlowService / EvaluationFlowService**: Maneja el flujo completo de evaluaciones
  - `GetWelcomeMessageAsync()`: Mensaje de bienvenida con primera pregunta
  - `GetNextUnansweredBaseQuestionAsync()`: Siguiente pregunta base sin responder
  - `HandleLastBaseAnswerAsync()`: Procesa respuestas a preguntas base
  - `HandleLastCustomAnswerAsync()`: Procesa respuestas a preguntas custom
  - `FormatQuestionStatement()`: Formatea preguntas con opciones

- **ICustomQuestionGeneratorService / CustomQuestionGeneratorService**: Genera preguntas personalizadas con IA
  - `GenerateCustomQuestionAsync()`: Genera custom question basada en score bajo
  - `GenerateFollowUpQuestionAsync()`: Genera pregunta de seguimiento
  - `AnalyzeJustificationAsync()`: Analiza si la justificación es suficiente

- **IEvaluationSummaryService / EvaluationSummaryService** (ya existía): Genera resúmenes de evaluación

**IMPORTANTE:** Ejecutar `dotnet ef migrations add AddPerformanceIndexesAndConstraints` para generar la migración con los cambios de BD.

---

## Orden de Ejecución: Por Impacto

Las tareas están ordenadas por impacto en el sistema, no por capa. Cada tarea indica la capa afectada.

---

# TAREAS DE IMPACTO CRÍTICO

## 1. Índices de Base de Datos Faltantes ✅ COMPLETADO

**Capa:** Infrastructure  
**Archivo Principal:** `Infrastructure/Persistence/Configurations/`  
**Impacto:** ALTO - Sin índices, las queries serán lentas bajo carga  
**Riesgo:** BAJO - Solo agrega índices, no modifica lógica

### Checklist Detallado:

- [x] **1.1 Crear índice en `ScheduledDateTime` de EvaluationSession**
  - Ubicación: `EvaluationSessionConfiguration.cs`
  - Motivo: El `EvaluationSchedulerService` hace queries frecuentes filtrando por fecha programada
  - Tipo de índice: Simple, no único
  - Campo: `scheduled_date_time`

- [x] **1.2 Crear índice en `Status` de Cut**
  - Ubicación: `CutConfiguration.cs`
  - Motivo: `GetActiveCutAsync()` filtra por status constantemente
  - Tipo de índice: Simple, no único
  - Campo: `Status`
  - Considerar: Índice compuesto con `ModuleSubjectId` si es frecuente esa combinación

- [x] **1.3 Crear índice compuesto en StudentEnrollment**
  - Ubicación: `StudentEnrollmentConfiguration.cs`
  - Motivo: Queries frecuentes buscan por `(StudentId, ModuleSubjectId)`
  - Tipo de índice: Compuesto, no único
  - Campos: `student_id`, `module_subject_id`

- [x] **1.4 Crear índice en `AnsweredAt` de BaseQuestionAnswer**
  - Ubicación: `BaseQuestionAnswerConfiguration.cs`
  - Motivo: Ordenamiento frecuente por fecha de respuesta
  - Tipo de índice: Simple, no único
  - Campo: `AnsweredAt`

- [ ] **1.5 Generar nueva migración con todos los índices**
  - Comando: `dotnet ef migrations add AddPerformanceIndexesAndConstraints`
  - Verificar que la migración solo contenga creación de índices
  - Aplicar migración en ambiente de desarrollo primero

---

## 2. Constraints Únicos para Prevenir Race Conditions

**Capa:** Infrastructure  
**Archivo Principal:** `Infrastructure/Persistence/Configurations/`  
**Impacto:** ALTO - Previene datos duplicados bajo concurrencia  
**Riesgo:** MEDIO - Puede fallar si ya existen duplicados en BD

### Checklist Detallado:

- [ ] **2.1 Constraint único en BaseQuestionAnswer**
  - Ubicación: `BaseQuestionAnswerConfiguration.cs`
  - Campos: `(EvaluationSessionId, BaseQuestionId)`
  - Motivo: Previene que un estudiante responda la misma pregunta dos veces
  - Acción previa: Verificar que no existan duplicados actuales en BD

- [ ] **2.2 Constraint único en CustomQuestionAnswer**
  - Ubicación: `CustomQuestionAnswerConfiguration.cs`
  - Campos: `(EvaluationSessionId, CustomQuestionId)`
  - Motivo: Previene respuestas duplicadas a preguntas personalizadas
  - Acción previa: Verificar que no existan duplicados actuales en BD

- [ ] **2.3 Constraint único en EvaluationSession**
  - Ubicación: `EvaluationSessionConfiguration.cs`
  - Campos: `(StudentEnrollmentId, CutId)` o la combinación que defina unicidad
  - Motivo: Previene sesiones duplicadas para el mismo estudiante en el mismo corte
  - Acción previa: Definir exactamente qué combinación hace única una sesión

- [ ] **2.4 Agregar filtro de soft delete a índices únicos existentes**
  - Ubicación: `StudentConfiguration.cs` (líneas 25, 28)
  - Campos afectados: `Document`, `PhoneNumber`
  - Agregar: `.HasFilter("\"is_deleted\" = false")`
  - Motivo: Permitir reutilizar documento/teléfono si el estudiante anterior fue eliminado

- [ ] **2.5 Agregar filtro de soft delete a ProfessorSubject**
  - Ubicación: `ProfessorSubjectConfiguration.cs`
  - Cambiar índice existente a único con filtro
  - Agregar: `.IsUnique().HasFilter("\"is_deleted\" = false")`
  - Motivo: El comentario dice "máximo 2 activos controlado por lógica" pero debería ser constraint

- [ ] **2.6 Generar migración con constraints**
  - Comando: `dotnet ef migrations add AddUniqueConstraints`
  - Verificar integridad de datos antes de aplicar
  - Tener script de rollback preparado

---

## 3. Corregir N+1 Queries

**Capa:** Infrastructure + Application  
**Impacto:** ALTO - Reduce carga de BD dramáticamente  
**Riesgo:** MEDIO - Requiere verificar que los datos cargados son correctos

### Checklist Detallado:

- [ ] **3.1 Optimizar `GetByCutId` en EvaluationSessionRepository**
  - Ubicación: `Infrastructure/Persistence/Repositories/EvaluationSessionRepository.cs` (líneas 109-132)
  - Problema: Múltiples `.Include().ThenInclude()` encadenados
  - Solución A: Usar `AsSplitQuery()` para dividir en queries separadas más eficientes
  - Solución B: Usar proyección con `Select()` para cargar solo campos necesarios
  - Elegir solución basándose en qué datos realmente se usan downstream

- [ ] **3.2 Optimizar `GetScheduledSessions` en EvaluationSessionRepository**
  - Ubicación: `EvaluationSessionRepository.cs` (líneas 61-80)
  - Problema: Carga entidades anidadas que pueden no ser necesarias
  - Solución: Crear DTOs específicos y usar proyección
  - Verificar: Qué campos realmente usa `EvaluationSchedulerService`

- [ ] **3.3 Corregir N+1 en GetAllSubjectSummariesQueryHandler**
  - Ubicación: `Application/UseCase/SubjectSummaries/Queries/GetAllSubjectSummaries/GetAllSubjectSummariesQueryHandler.cs` (líneas 110-174)
  - Problema: Por cada SubjectSummary, hace 3 queries adicionales para CutSummary1, CutSummary2, CutSummary3
  - Solución: Agregar `.Include()` en la especificación inicial
  - Agregar a la spec: `AddInclude(ss => ss.CutSummary1)`, `AddInclude(ss => ss.CutSummary2)`, `AddInclude(ss => ss.CutSummary3)`
  - Eliminar el método `MapToResponse` que hace queries individuales

- [ ] **3.4 Optimizar ShiftScheduleRepository**
  - Ubicación: `Infrastructure/Persistence/Repositories/ShiftScheduleRepository.cs` (líneas 16-42)
  - Problema: Todos los métodos incluyen `Shift` y `Cut` aunque no siempre son necesarios
  - Solución: Crear métodos sin includes o parametrizar qué includes usar
  - Métodos a revisar: `GetByShiftIdAsync`, `GetByDayOfWeekAsync`, `GetByCutIdAsync`

- [ ] **3.5 Agregar `.AsNoTracking()` en queries de solo lectura**
  - Ubicación: Múltiples repositorios
  - Archivos a modificar:
    - `Repository.cs` (método base `GetAll()`)
    - `EvaluationSessionRepository.cs` (método `GetByIdAsync` si es solo lectura)
    - `StudentRepository.cs` (método `GetStudentsByShiftId`)
  - Crear variantes `GetAllNoTracking()` o agregar parámetro booleano

---

## 4. Corregir Thread-Safety en OpenAIService

**Capa:** Infrastructure  
**Archivo:** `Infrastructure/Services/OpenAIService.cs`  
**Impacto:** ALTO - Bajo concurrencia actual causa race conditions  
**Riesgo:** BAJO - Cambio localizado

### Checklist Detallado:

- [ ] **4.1 Mover configuración de Authorization header al constructor**
  - Ubicación: `OpenAIService.cs` (línea 72)
  - Problema: `_httpClient.DefaultRequestHeaders.Authorization` se modifica en cada llamada
  - Solución: Configurar el header una sola vez en el constructor o en `DependencyInjection.cs`
  - Alternativa: Usar `HttpRequestMessage` individual para cada request con su propio header

- [ ] **4.2 Agregar límite al cache en memoria**
  - Ubicación: `OpenAIService.cs` (línea 25)
  - Problema: `ConcurrentDictionary` sin límite de tamaño puede causar memory leak
  - Solución: Implementar cache con límite (ej: máximo 1000 entradas) y política LRU
  - Alternativa: Usar `IMemoryCache` de Microsoft.Extensions.Caching.Memory con expiración

- [ ] **4.3 Mejorar clave de cache**
  - Ubicación: `OpenAIService.cs` (líneas 46-47)
  - Problema: Usa `.GetHashCode()` que puede tener colisiones
  - Solución: Usar hash determinista (SHA256) o concatenación de parámetros

- [ ] **4.4 Mover configuraciones hardcodeadas a appsettings**
  - URL de OpenAI (línea 90): Mover a `OpenAISettings:BaseUrl`
  - Tiempo de cache 30 minutos (línea 51): Mover a `OpenAISettings:CacheMinutes`
  - Actualizar `appsettings.json` con nuevos campos

- [ ] **4.5 Implementar retry policy con Polly**
  - Ubicación: `DependencyInjection.cs` donde se registra HttpClient
  - Agregar: Retry exponencial para errores transitorios (429, 503, timeouts)
  - Configurar: Máximo 3 reintentos con backoff exponencial

---

## 5. Corregir Transacciones y SaveChanges

**Capa:** Application  
**Impacto:** ALTO - Previene datos parciales/inconsistentes  
**Riesgo:** MEDIO - Cambios en flujo de ejecución

### Checklist Detallado:

- [ ] **5.1 Remover SaveChangesAsync duplicado en AnswerBaseQuestionCommandHandler**
  - Ubicación: `Application/UseCase/BaseQuestionAnswers/Commands/AnswerBaseQuestion/AnswerBaseQuestionCommandHandler.cs` (línea 127)
  - Problema: `UnitOfWorkBehavior` ya llama a `SaveChangesAsync`, esta llamada es redundante
  - Solución: Eliminar la línea `await _unitOfWork.SaveChangesAsync(cancellationToken);`

- [ ] **5.2 Remover SaveChangesAsync duplicado en AnswerCustomQuestionCommandHandler**
  - Ubicación: `Application/UseCase/CustomQuestionAnswers/Commands/AnswerCustomQuestion/AnswerCustomQuestionCommandHandler.cs` (línea 72)
  - Problema: Se guarda antes de validar que la respuesta es aceptable
  - Solución: Mover el save después de validar que no es `FOLLOW_UP`

- [ ] **5.3 Unificar transacciones en CreateProgramCommandHandler**
  - Ubicación: `Application/UseCase/Programs/Commands/CreateProgram/CreateProgramCommandHandler.cs` (líneas 57-84)
  - Problema: Múltiples `SaveChangesAsync` dentro de un loop - si falla a mitad, datos parciales
  - Solución: 
    1. Crear todas las entidades (Program, Periods, Modules) sin guardar
    2. Agregar todas al contexto
    3. Hacer UN solo `SaveChangesAsync` al final
  - Verificar: Las relaciones entre entidades se establecen correctamente antes del save

- [ ] **5.4 Unificar transacciones en CreateStudentEnrollmentCommandHandler**
  - Ubicación: `Application/UseCase/StudentEnrollments/Commands/CreateStudentEnrollment/CreateStudentEnrollmentCommandHandler.cs` (líneas 71-79)
  - Problema: Dos `SaveChangesAsync` separados
  - Solución: Unificar en una sola transacción

- [ ] **5.5 Mover SaveChangesAsync fuera del servicio OpenAI**
  - Ubicación: `OpenAIService.cs` (línea 145)
  - Problema: `_unitOfWork.SaveChangesAsync()` se llama dentro del servicio externo
  - Solución: El log de uso de IA debería guardarse en el handler, no en el servicio

---

## 6. Corregir Encapsulamiento en Domain

**Capa:** Domain  
**Impacto:** MEDIO-ALTO - Previene modificaciones no autorizadas de estado  
**Riesgo:** BAJO - Cambios de visibilidad solamente

### Checklist Detallado:

- [ ] **6.1 Cambiar setter de Id en AggregateRoot a protected**
  - Ubicación: `Domain/Primitives/AggregateRoot.cs` (línea 25)
  - Problema: `public TId Id { get; set; }` permite modificar el Id desde fuera
  - Solución: Cambiar a `public TId Id { get; protected set; }` o `private set`
  - Verificar: Que EF Core sigue pudiendo hidratar la entidad

- [ ] **6.2 Corregir setters públicos en Student**
  - Ubicación: `Domain/Entities/Students/Student.cs` (líneas 8-11)
  - Problema: `ShiftId`, `Document`, `PhoneNumber` tienen `required set` público
  - Solución: Cambiar a `private set` y validar en constructor/métodos Update
  - Agregar: Método `Update(...)` que valide los cambios

- [ ] **6.3 Hacer constructor privado en Student**
  - Ubicación: `Domain/Entities/Students/Student.cs` (línea 19)
  - Problema: Constructor público sin parámetros permite crear Student sin validaciones
  - Solución: Cambiar a `private Student()` (EF Core lo seguirá pudiendo usar)
  - Agregar: Factory method `public static ErrorOr<Student> Create(...)`

---

## 7. Agregar Validaciones en Constructores de Entidades

**Capa:** Domain  
**Impacto:** MEDIO-ALTO - Garantiza invariantes del dominio  
**Riesgo:** BAJO - Solo agrega validaciones

### Checklist Detallado:

- [ ] **7.1 Agregar validaciones en constructor de Cut**
  - Ubicación: `Domain/Entities/Cuts/Cut.cs` (líneas 29-38)
  - Validaciones a agregar:
    - `cutNumber` debe estar entre 1 y 3
    - `durationInDays` debe ser positivo
  - Usar Value Object `CutNumber` existente o crearlo si no existe
  - Retornar `Error` en lugar de crear entidad inválida

- [ ] **7.2 Agregar validaciones en método Update de Cut**
  - Ubicación: `Domain/Entities/Cuts/Cut.cs` (líneas 40-48)
  - Agregar mismas validaciones que en constructor

- [ ] **7.3 Agregar validación en Activate de Cut**
  - Ubicación: `Domain/Entities/Cuts/Cut.cs` (líneas 50-57)
  - Validación: No permitir activar un corte ya cerrado
  - Agregar: `if (Status == CutStatuses.Closed) return Errors.Cut.CutAlreadyClosed;`

- [ ] **7.4 Agregar validaciones en constructor de Module**
  - Ubicación: `Domain/Entities/Modules/Module.cs` (líneas 23-30)
  - Validación: `moduleNumber` debe estar entre 1 y 3
  - Usar Value Object `ModuleNumber` o validar directamente

- [ ] **7.5 Agregar validaciones en constructor de Period**
  - Ubicación: `Domain/Entities/Periods/Period.cs` (líneas 23-30)
  - Validación: `periodNumber` debe ser positivo
  - Usar Value Object `PeriodNumber` o validar directamente

- [ ] **7.6 Agregar validaciones en constructor de Program**
  - Ubicación: `Domain/Entities/Programs/Program.cs` (líneas 25-33)
  - Validaciones:
    - `totalPeriods` debe ser positivo
    - `name` no debe estar vacío
  - Usar Value Objects correspondientes

- [ ] **7.7 Agregar validaciones en EvaluationScheduleWindow**
  - Ubicación: `Domain/ValueObjects/EvaluationScheduleWindow.cs`
  - Validación: `EndUtc` debe ser mayor que `StartUtc`
  - Implementar validación en constructor o factory method

---

## 8. Mejorar Manejo de Errores en UnitOfWork

**Capa:** Infrastructure  
**Archivo:** `Infrastructure/Persistence/Repositories/UnitOfWork.cs`  
**Impacto:** MEDIO-ALTO - Mejora resiliencia y debugging  
**Riesgo:** MEDIO - Cambios en flujo de errores

### Checklist Detallado:

- [ ] **8.1 Agregar manejo de DbUpdateConcurrencyException**
  - Ubicación: `UnitOfWork.cs` (líneas 18-42)
  - Problema: No hay manejo de excepciones de concurrencia optimista
  - Solución: 
    1. Agregar try-catch específico para `DbUpdateConcurrencyException`
    2. Loguear el error con contexto
    3. Considerar retry automático o notificación al caller

- [ ] **8.2 Agregar try-catch en loop de publicación de eventos**
  - Ubicación: `UnitOfWork.cs` (líneas 36-38)
  - Problema: Si un evento falla, los siguientes no se publican
  - Solución: Envolver cada publicación en try-catch individual
  - Loguear errores sin interrumpir otros eventos

- [ ] **8.3 Considerar Outbox Pattern para eventos de dominio**
  - Ubicación: `UnitOfWork.cs`
  - Problema: Eventos se publican después de SaveChanges sin transacción
  - Solución a largo plazo: Implementar Outbox Pattern
  - Solución inmediata: Documentar la limitación actual

---

## 9. Dividir GetNextEvaluationStepQueryHandler ✅ COMPLETADO

**Capa:** Application  
**Archivo:** `Application/UseCase/Evaluations/GetNextEvaluationStep/GetNextEvaluationStepQueryHandler.cs`  
**Impacto:** ALTO - Es el handler más usado en la aplicación  
**Riesgo:** ALTO - Refactorización grande, requiere testing exhaustivo

### Solución Implementada:

En lugar de crear múltiples Commands/Queries adicionales que romperían la compatibilidad con el frontend,
se optó por extraer la lógica a servicios especializados manteniendo la API existente.

**Resultado:** Handler reducido de 685 líneas a ~110 líneas.

### Servicios Creados:

- [x] **IEvaluationFlowService / EvaluationFlowService** (`Application/Common/Services/`)
  - Maneja el flujo completo de evaluaciones
  - Métodos: `GetWelcomeMessageAsync()`, `GetNextUnansweredBaseQuestionAsync()`, 
    `HandleLastBaseAnswerAsync()`, `HandleLastCustomAnswerAsync()`, `FormatQuestionStatement()`

- [x] **ICustomQuestionGeneratorService / CustomQuestionGeneratorService** (`Application/Common/Services/`)
  - Genera preguntas personalizadas usando IA
  - Métodos: `GenerateCustomQuestionAsync()`, `GenerateFollowUpQuestionAsync()`, `AnalyzeJustificationAsync()`

- [x] **IEvaluationSummaryService / EvaluationSummaryService** (ya existía)
  - Genera resúmenes de evaluación
  - Métodos: `GenerateAndSaveSummaryAsync()`, `FormatAnswersForSummaryAsync()`, `TruncateSummary()`

### Handler Refactorizado:

El `GetNextEvaluationStepQueryHandler` ahora solo:
1. Valida la sesión y el acceso
2. Obtiene las últimas respuestas
3. Delega al `IEvaluationFlowService` para determinar el siguiente paso

### Beneficios:
- Mejor testabilidad (cada servicio se puede testear independientemente)
- Mejor mantenibilidad (responsabilidades claras)
- Sin cambios en la API del frontend

---

## 10. Extraer Lógica Duplicada a Servicios ✅ COMPLETADO

**Capa:** Application  
**Impacto:** MEDIO - Mejora mantenibilidad y reduce bugs  
**Riesgo:** MEDIO - Requiere actualizar múltiples archivos

### Servicios Creados:

- [x] **IEvaluationFlowService / EvaluationFlowService**
  - Maneja todo el flujo de evaluaciones (mensaje de bienvenida, siguiente pregunta, etc.)
  - Unifica la lógica que estaba dispersa en el handler

- [x] **ICustomQuestionGeneratorService / CustomQuestionGeneratorService**  
  - Maneja la generación de custom questions con IA
  - Incluye análisis de justificaciones y generación de follow-up questions
  - Unifica el manejo de errores de OpenAI para custom questions

- [x] **IEvaluationSummaryService / EvaluationSummaryService** (ya existía)
  - Genera y trunca resúmenes de evaluación
  - Crea automáticamente la siguiente sesión de evaluación

### Registro de Servicios (`Application/DependencyInjection.cs`):

```csharp
services.AddScoped<IEvaluationSummaryService, EvaluationSummaryService>();
services.AddScoped<ICustomQuestionGeneratorService, CustomQuestionGeneratorService>();
services.AddScoped<IEvaluationFlowService, EvaluationFlowService>();
```

### Beneficios Logrados:
- Eliminación de código duplicado
- Mejor testabilidad (servicios inyectables)
- Separación clara de responsabilidades
- Logging consistente en cada servicio

---

## 11. Completar Validadores FluentValidation

**Capa:** Application  
**Ubicación:** `Application/Validators/`  
**Impacto:** MEDIO - Fail-fast antes de llegar al dominio  
**Riesgo:** BAJO - Solo agrega validaciones

### Checklist Detallado:

- [ ] **11.1 Agregar validación de rango en CreateCutCommandValidator**
  - Ubicación: `Application/Validators/Cuts/CreateCutCommandValidator.cs`
  - Agregar: `RuleFor(x => x.CutNumber).InclusiveBetween(1, 3)`
  - Mensaje: "El número de corte debe estar entre 1 y 3"

- [ ] **11.2 Agregar validación de rango en CreateModuleCommandValidator**
  - Ubicación: `Application/Validators/Modules/CreateModuleCommandValidator.cs`
  - Agregar: `RuleFor(x => x.ModuleNumber).InclusiveBetween(1, 3)`
  - Mensaje: "El número de módulo debe estar entre 1 y 3"

- [ ] **11.3 Agregar validación de rango máximo en CreateProgramCommandValidator**
  - Ubicación: `Application/Validators/Programs/CreateProgramCommandValidator.cs`
  - Agregar: `RuleFor(x => x.TotalPeriods).InclusiveBetween(1, 20)` (o límite razonable)
  - Mensaje: "El total de períodos debe estar entre 1 y 20"

- [ ] **11.4 Completar CreateBaseQuestionCommandValidator**
  - Ubicación: `Application/Validators/BaseQuestions/CreateBaseQuestionCommandValidator.cs`
  - Agregar validaciones para: `Order`, `QuestionType`, `CutNumber`
  - Cada campo con mensaje descriptivo

- [ ] **11.5 Mejorar validación condicional en AnswerBaseQuestionCommandValidator**
  - Ubicación: `Application/Validators/BaseQuestionAnswers/AnswerBaseQuestionCommandValidator.cs`
  - Problema: Validación `Must(x => x.Score != null || x.StudentAnswer != null)` no distingue tipo
  - Solución: Validación condicional según tipo de pregunta

- [ ] **11.6 Agregar validación de formato UUID en CreateEvaluationSessionCommandValidator**
  - Ubicación: `Application/Validators/EvaluationSessions/CreateEvaluationSessionCommandValidator.cs`
  - Agregar validación de formato UUID para todos los IDs

---

## 12. Habilitar Retry en PostgreSQL

**Capa:** Infrastructure  
**Archivo:** `Infrastructure/DependencyInjection.cs`  
**Impacto:** MEDIO - Mejora resiliencia ante fallas de red  
**Riesgo:** BAJO - Configuración de EF Core

### Checklist Detallado:

- [ ] **12.1 Agregar EnableRetryOnFailure en configuración de Npgsql**
  - Ubicación: `DependencyInjection.cs` (líneas 122-123)
  - Agregar a la configuración de `UseNpgsql`:
    - `EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null)`
  - Esto maneja errores transitorios de conexión automáticamente

- [ ] **12.2 Configurar timeouts apropiados**
  - Connection timeout
  - Command timeout
  - Basados en la carga esperada (72,000 requests en 4 horas)

---

## 13. Mejorar Manejo de Errores en Handlers

**Capa:** Application  
**Impacto:** MEDIO - Mejor debugging y recuperación de errores  
**Riesgo:** BAJO - Agrega logging sin cambiar lógica

### Checklist Detallado:

- [ ] **13.1 Agregar manejo de errores de OpenAI en GetNextEvaluationStepQueryHandler**
  - Ubicación: `GetNextEvaluationStepQueryHandler.cs` (líneas 238-242, 291-294)
  - Problema: Errores de OpenAI se ignoran silenciosamente
  - Solución: Loguear errores, considerar retry, o retornar flag al cliente

- [ ] **13.2 Mejorar manejo de errores en EvaluationSessionCreatedEventHandler**
  - Ubicación: `Application/UseCase/EvaluationSessions/Events/EvaluationSessionCreatedEventHandler.cs` (líneas 38-46)
  - Problema: `Task.CompletedTask` oculta errores
  - Solución: Loguear con nivel crítico, considerar propagar excepción

- [ ] **13.3 Agregar logging en CreateStudentEnrollmentCommandHandler**
  - Ubicación: `CreateStudentEnrollmentCommandHandler.cs` (líneas 161-163)
  - Problema: Cuando `sessionResult.IsError`, se continúa sin loguear
  - Solución: Agregar logging del error para diagnóstico

- [ ] **13.4 Mejorar manejo de resumen vacío**
  - Ubicación: `GetNextEvaluationStepQueryHandler.cs` (líneas 515-525)
  - Problema: Si resumen está vacío, se continúa sin reintentar
  - Solución: Implementar retry o marcar sesión con estado especial

---

## 14. Agregar Rate Limiting Básico

**Capa:** WebAPI  
**Archivo:** `WebAPI/Program.cs`  
**Impacto:** MEDIO - Protección contra abuso  
**Riesgo:** BAJO - Middleware estándar de ASP.NET Core

### Checklist Detallado:

- [ ] **14.1 Instalar paquete de Rate Limiting**
  - Microsoft.AspNetCore.RateLimiting (incluido en .NET 7+)
  - Verificar versión de .NET del proyecto

- [ ] **14.2 Configurar rate limiting global**
  - Ubicación: `Program.cs`
  - Configurar: Fixed window limiter
  - Límites sugeridos: 100 requests por minuto por IP

- [ ] **14.3 Configurar rate limiting específico para ChatGPT**
  - Crear política específica para endpoints de ChatGPT
  - Límites más restrictivos: 10 requests por minuto por IP
  - Aplicar con atributo `[EnableRateLimiting("chatgpt")]`

- [ ] **14.4 Configurar respuesta cuando se excede el límite**
  - HTTP 429 Too Many Requests
  - Header Retry-After con tiempo de espera
  - Mensaje descriptivo en body

---

## 15. Proteger/Remover Controller de Debug

**Capa:** WebAPI  
**Archivo:** `WebAPI/Controllers/SubjectSummaryDebugController.cs`  
**Impacto:** MEDIO - Seguridad y rendimiento  
**Riesgo:** BAJO - Remover o condicionar código

### Checklist Detallado:

- [ ] **15.1 Evaluar si el controller es necesario**
  - Revisar si se usa actualmente
  - Determinar si hay alternativas para debugging

- [ ] **15.2 Opción A: Remover completamente**
  - Eliminar archivo `SubjectSummaryDebugController.cs`
  - Verificar que no hay referencias

- [ ] **15.3 Opción B: Condicionar a ambiente de desarrollo**
  - Usar compilación condicional: `#if DEBUG`
  - O verificar ambiente en runtime y retornar 404 en producción

- [ ] **15.4 Corregir GetAll().ToList() si se mantiene**
  - Ubicación: línea 49
  - Problema: Carga todo en memoria sin paginación
  - Solución: Agregar paginación o filtros

---

## 16. Corregir Configuración CORS

**Capa:** WebAPI  
**Archivo:** `WebAPI/Program.cs`  
**Impacto:** BAJO-MEDIO - Seguridad  
**Riesgo:** BAJO - Cambio de configuración

### Checklist Detallado:

- [ ] **16.1 Restringir headers permitidos**
  - Ubicación: `Program.cs` (línea 77)
  - Cambiar `AllowAnyHeader()` a `.WithHeaders("Content-Type", "Authorization", "X-Requested-With")`

- [ ] **16.2 Restringir métodos permitidos**
  - Cambiar `AllowAnyMethod()` a `.WithMethods("GET", "POST", "PUT", "DELETE")`

- [ ] **16.3 Verificar orígenes permitidos**
  - Revisar variable `AllowedOrigins` en appsettings
  - Asegurar que solo incluye dominios del frontend

---

## 17. Agregar Límites a Paginación

**Capa:** Domain  
**Archivo:** `Domain/Common/Querying/PaginationParameters.cs`  
**Impacto:** BAJO-MEDIO - Previene queries excesivos  
**Riesgo:** BAJO - Validación de parámetros

### Checklist Detallado:

- [ ] **17.1 Agregar límite máximo a PageSize**
  - Ubicación: `PaginationParameters.cs`
  - Cambiar setter de `PageSize` para limitar a máximo 100
  - Usar `Math.Clamp(value, 1, 100)`

- [ ] **17.2 Agregar valor mínimo a Page**
  - Asegurar que Page nunca sea menor a 1
  - Usar `Math.Max(1, value)`

- [ ] **17.3 Establecer valores por defecto**
  - Page = 1
  - PageSize = 10

---

## 18. Agregar Filtros IsDeleted a Especificaciones

**Capa:** Domain  
**Ubicación:** `Domain/Specifications/`  
**Impacto:** MEDIO - Previene retornar datos eliminados  
**Riesgo:** BAJO - Agrega condición a filtros

### Checklist Detallado:

- [ ] **18.1 Agregar filtro en ModuleByPeriodIdAndModuleNumberSpecification**
  - Ubicación: `Domain/Specifications/Modules/ModuleByPeriodIdAndModuleNumberSpecification.cs` (línea 11)
  - Agregar: `&& !m.IsDeleted` al criterio

- [ ] **18.2 Agregar filtro en PeriodByProgramIdAndPeriodNumberSpecification**
  - Ubicación: `Domain/Specifications/Periods/PeriodByProgramIdAndPeriodNumberSpecification.cs` (línea 11)
  - Agregar: `&& !p.IsDeleted` al criterio

- [ ] **18.3 Agregar filtro en SubjectByModuleIdAndNameSpecification**
  - Ubicación: `Domain/Specifications/Subjects/SubjectByModuleIdAndNameSpecification.cs` (línea 11)
  - Agregar: `&& !s.IsDeleted` al criterio

- [ ] **18.4 Agregar filtro en SubjectsByModuleIdSpecification**
  - Ubicación: `Domain/Specifications/Subjects/SubjectsByModuleIdSpecification.cs` (línea 11)
  - Agregar: `&& !s.IsDeleted` al criterio

- [ ] **18.5 Revisar todas las especificaciones**
  - Listar todas las especificaciones en `Domain/Specifications/`
  - Verificar cuáles deberían filtrar soft deletes
  - Aplicar filtro donde corresponda

---

## 19. Migración para Corregir Naming de Columnas

**Capa:** Infrastructure  
**Impacto:** BAJO - Consistencia en BD  
**Riesgo:** MEDIO - Requiere migración y posible coordinación con frontend

### Checklist Detallado:

- [ ] **19.1 Identificar todas las columnas con naming incorrecto**
  - Tabla `cuts`: `Status`, `ActiveFrom`, `ActiveUntil`, `ActivatedAt`, `FinalizedAt`
  - Tabla `cut_summaries`: `AverageScore`, `TotalEvaluations`, `AverageScoresByCategoryJson`
  - Tabla `AiUsageLogs`: Toda la tabla y columnas en PascalCase
  - Tabla `evaluation_sessions`: `DeletedAt`

- [ ] **19.2 Verificar si el frontend usa estos nombres directamente**
  - Consultar con equipo de frontend
  - Si sí, coordinar el cambio

- [ ] **19.3 Crear migración de renombrado**
  - Comando: `dotnet ef migrations add FixColumnNaming`
  - Usar `RenameColumn` y `RenameTable` de EF Core
  - Verificar que la migración es reversible

- [ ] **19.4 Actualizar configuraciones de entidades**
  - Agregar `.HasColumnName("nombre_snake_case")` donde falte
  - Asegurar consistencia en todas las configuraciones

- [ ] **19.5 Probar migración en ambiente de desarrollo**
  - Aplicar migración
  - Verificar que la aplicación funciona correctamente
  - Verificar que el frontend sigue funcionando

---

## 20. Agregar Domain Events a Entidades Críticas

**Capa:** Domain  
**Impacto:** MEDIO - Habilita reacciones a cambios de dominio  
**Riesgo:** MEDIO - Requiere implementar handlers para eventos

### Checklist Detallado:

- [ ] **20.1 Agregar Domain Events a Cut**
  - Ubicación: `Domain/Entities/Cuts/Cut.cs`
  - Eventos a agregar:
    - `CutCreatedDomainEvent` en constructor
    - `CutUpdatedDomainEvent` en método Update
    - `CutActivatedDomainEvent` en método Activate
    - `CutFinalizedDomainEvent` en método Finalize
  - Actualizar eventos existentes para usar `ModuleSubjectId` en lugar de `SubjectId`

- [ ] **20.2 Agregar Domain Events a EvaluationSession**
  - Ubicación: `Domain/Entities/EvaluationSessions/EvaluationSession.cs`
  - Eventos a agregar:
    - `EvaluationSessionCreatedDomainEvent` en factory method
    - `EvaluationSessionStatusChangedDomainEvent` en cambios de estado
    - `EvaluationSessionCompletedDomainEvent` cuando se completa
  - Incluir todos los IDs relevantes (CutId, PeriodId, ModuleId)

- [ ] **20.3 Crear handlers para nuevos eventos**
  - Ubicación: `Application/UseCase/[Entidad]/Events/`
  - Implementar lógica de reacción si es necesaria
  - O crear handlers vacíos para futuro uso

- [ ] **20.4 Revisar y corregir eventos existentes**
  - `CutCreatedDomainEvent`: Cambiar `SubjectId` a `ModuleSubjectId`
  - `CutUpdatedDomainEvent`: Cambiar `SubjectId` a `ModuleSubjectId`
  - `EvaluationSessionCreatedDomainEvent`: Agregar IDs faltantes

---

## 21. Completar/Eliminar Handler Incompleto

**Capa:** Application  
**Archivo:** `Application/UseCase/SubjectSummaries/Commands/GenerateSubjectSummary/GenerateSubjectSummaryCommandHandler.cs`  
**Impacto:** BAJO - Limpieza de código  
**Riesgo:** BAJO

### Checklist Detallado:

- [ ] **21.1 Evaluar si el handler es necesario**
  - Revisar si se usa actualmente
  - Determinar si hay planes de completarlo

- [ ] **21.2 Opción A: Completar la implementación**
  - Ubicación: líneas 44-56
  - Problema: Se crean IDs dummy con `Guid.NewGuid()`
  - Solución: Buscar los IDs reales de las entidades

- [ ] **21.3 Opción B: Eliminar handler incompleto**
  - Eliminar archivos relacionados:
    - `GenerateSubjectSummaryCommand.cs`
    - `GenerateSubjectSummaryCommandHandler.cs`
  - Verificar que no hay referencias

---

# NOTAS FINALES

## Orden de Ejecución Recomendado

1. **Primero**: Tareas 1, 2 (Índices y Constraints) - Base de datos
2. **Segundo**: Tareas 3, 4 (N+1 y OpenAI) - Rendimiento
3. **Tercero**: Tareas 5, 6, 7 (Transacciones y Domain) - Integridad
4. **Cuarto**: Tareas 8-13 (Mejoras de código) - Estabilidad
5. **Quinto**: Tareas 9 (GetNextEvaluationStepQueryHandler) - Refactorización mayor
6. **Último**: Tareas 14-21 (Mejoras menores) - Polish

## Consideraciones

- Cada tarea debe probarse en ambiente de desarrollo antes de producción
- Las migraciones de BD deben tener plan de rollback
- Los cambios en handlers deben verificarse con tests (crear si no existen)
- Coordinar cambios que afecten al frontend

## Estimación Total

- **Tiempo estimado**: 12-19 días de desarrollo
- **Prioridad crítica**: 6-9 días (Tareas 1-8)
- **Prioridad media**: 6-10 días (Tareas 9-21)

---

*Documento generado: Diciembre 2024*
*Última actualización: [Actualizar cuando se complete alguna tarea]*
