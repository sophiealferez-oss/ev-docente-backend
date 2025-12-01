# Infrastructure

Capa de infraestructura del sistema de evaluación docente. Contiene las implementaciones técnicas para persistencia de datos, servicios externos y configuración del sistema de evaluación docente. Esta capa implementa las interfaces definidas en la capa de dominio y proporciona la conectividad con recursos externos como la base de datos y servicios de IA.

## Descripción General

La capa de infraestructura es responsable de proporcionar implementaciones concretas para las abstracciones definidas en la capa de dominio. Implementa interfaces de repositorio, conectividad con la base de datos, servicios externos como OpenAI, y toda la configuración relacionada con recursos técnicos.

Esta capa contiene:
- Implementaciones de repositorios
- Configuración de Entity Framework Core
- Servicios de integración con IA
- Configuración de inyección de dependencias
- Migraciones de base de datos
- Configuración de seguridad y autenticación

## Arquitectura Interna

### @Infrastructure/Persistence/

Directorio principal que contiene toda la lógica relacionada con la persistencia de datos:

#### Configurations/
Contiene las configuraciones de mapeo de Entity Framework para cada entidad del dominio:
- `BaseQuestionConfiguration.cs`: Configura el mapeo de BaseQuestion a la tabla base_questions
- `BaseQuestionAnswerConfiguration.cs`: Configura el mapeo de BaseQuestionAnswer
- `CustomQuestionConfiguration.cs`: Configura el mapeo de CustomQuestion
- `CustomQuestionAnswerConfiguration.cs`: Configura el mapeo de CustomQuestionAnswer
- `EvaluationSessionConfiguration.cs`: Configura el mapeo de EvaluationSession
- `CutConfiguration.cs`: Configura el mapeo de Cut
- `ModuleConfiguration.cs`: Configura el mapeo de Module
- `PeriodConfiguration.cs`: Configura el mapeo de Period
- `ProfessorConfiguration.cs`: Configura el mapeo de Professor
- `StudentConfiguration.cs`: Configura el mapeo de Student
- `SubjectConfiguration.cs`: Configura el mapeo de Subject
- `ProgramConfiguration.cs`: Configura el mapeo de Program
- `ProgramTypeConfiguration.cs`: Configura el mapeo de ProgramType
- `ShiftConfiguration.cs`: Configura el mapeo de Shift
- `AiUsageLogConfiguration.cs`: Configura el mapeo de AiUsageLog

Cada configuración define:
- Relaciones entre entidades
- Restricciones de base de datos
- Configuraciones específicas de columnas
- Propiedades de auditoría

#### Repositories/
Contiene las implementaciones concretas de los repositorios definidos en la capa de dominio:

- `Common/Repository.cs`: Implementación base genérica de repositorio con operaciones CRUD básicas
- `BaseQuestionRepository.cs`: Implementación del repositorio para preguntas base
- `BaseQuestionAnswerRepository.cs`: Implementación del repositorio para respuestas a preguntas base
- `CustomQuestionRepository.cs`: Implementación del repositorio para preguntas personalizadas
- `CustomQuestionAnswerRepository.cs`: Implementación del repositorio para respuestas a preguntas personalizadas
- `EvaluationSessionRepository.cs`: Implementación del repositorio para sesiones de evaluación
- `CutRepository.cs`: Implementación del repositorio para cortes
- `ModuleRepository.cs`: Implementación del repositorio para módulos
- `PeriodRepository.cs`: Implementación del repositorio para períodos
- `ProfessorRepository.cs`: Implementación del repositorio para profesores
- `StudentRepository.cs`: Implementación del repositorio para estudiantes
- `SubjectRepository.cs`: Implementación del repositorio para asignaturas
- `ProgramRepository.cs`: Implementación del repositorio para programas
- `ProgramTypeRepository.cs`: Implementación del repositorio para tipos de programa
- `ShiftRepository.cs`: Implementación del repositorio para turnos
- `AiUsageLogRepository.cs`: Repositorio para registros de uso de IA
- `UnitOfWork.cs`: Implementación del patrón Unit of Work para coordinar transacciones

#### ValueConverters/
Contiene convertidores personalizados para tipos de valor del dominio:
- `BaseQuestionTextConverter.cs`: Convierte BaseQuestionText para almacenamiento
- `CustomQuestionTextConverter.cs`: Convierte CustomQuestionText para almacenamiento
- `DocumentConverter.cs`: Convierte Document para almacenamiento
- `EvaluationSummaryConverter.cs`: Convierte EvaluationSummary para almacenamiento
- `FullNameConverter.cs`: Convierte FullName para almacenamiento
- `PhoneNumberConverter.cs`: Convierte PhoneNumber para almacenamiento
- `ProgramNameConverter.cs`: Convierte ProgramName para almacenamiento
- `ProgramTypeCodeConverter.cs`: Convierte ProgramTypeCode para almacenamiento
- `ScoreConverter.cs`: Convierte Score para almacenamiento
- `ShiftNameConverter.cs`: Convierte ShiftName para almacenamiento
- `StudentAnswerTextConverter.cs`: Convierte StudentAnswerText para almacenamiento
- `SubjectNameConverter.cs`: Convierte SubjectName para almacenamiento
- `StronglyTypedIdConverter.cs`: Convierte StronglyTypedId para almacenamiento
- `NullableStronglyTypedIdConverter.cs`: Convierte StronglyTypedId nullable para almacenamiento

#### DataSeeder.cs
Implementa la lógica de inicialización de datos para pruebas y desarrollo, creando:
- Preguntas base iniciales para los 3 cortes
- Profesores de ejemplo
- Programas académicos
- Estudiantes de ejemplo
- Asignaturas y módulos
- Turnos y tipos de programas

### @Infrastructure/Migrations/

Directorio que contiene todas las migraciones de base de datos generadas por Entity Framework Core:

- `20251107002153_InitialCreate.cs`: Migración inicial que crea todas las tablas básicas
- `20251107213126_AddStudentAnswerToBaseQuestionAnswer.cs`: Añade campo para respuestas de texto a preguntas base
- `20251107222045_AddOrderAndTypeToBaseQuestion.cs`: Añade campos de orden y tipo a preguntas base
- `20251110205344_AddSummaryToEvaluationSession.cs`: Añade campo de resumen a sesiones de evaluación
- `20251111184622_IncreaseSummaryMaxLength.cs`: Incrementa el tamaño máximo del campo de resumen
- `20251111185722_UpdateCascadeDelete.cs`: Actualiza configuraciones de eliminación en cascada
- `20251113183216_AddCutNumberToBaseQuestion.cs`: Añade campo de número de corte a preguntas base
- `20251118010811_UpdateSummaryColumnToAllowNulls.cs`: Permite valores nulos en el campo de resumen
- `20251118025059_SeedInitialData.cs`: Migración que inserta datos iniciales
- `20251118030816_AddRemainingSeedData.cs`: Migración que inserta datos restantes
- `20251118031632_FinalSeeding.cs`: Migración final de datos semilla
- `20251118033508_AddCut3ToSeeder.cs`: Migración para agregar el corte 3 faltante

Cada migración incluye:
- Operaciones de "Up" para aplicar cambios a la base de datos
- Operaciones de "Down" para revertir los cambios
- Archivos de diseñador generados automáticamente

### @Infrastructure/Services/

Contiene servicios de integración con recursos externos:

#### AIPrompts/
Directorio con todas las plantillas y prompts utilizados para interactuar con la IA:

- `EvaluationSummary/`: Prompts para generar resúmenes de evaluación
  - `EvaluationSummaryPrompts.cs`: Contiene prompts para resumir evaluaciones
- `JustificationAnalysis/`: Prompts para analizar justificaciones
  - `JustificationAnalysisPrompts.cs`: Contiene prompts para evaluar justificaciones
- `QuestionGeneration/`: Prompts para generar preguntas personalizadas
  - `QuestionGenerationPrompts.cs`: Contiene prompts para crear preguntas basadas en respuestas negativas
- `ScoreAnalysis/`: Prompts para análisis de puntuaciones
  - `ScoreAnalysisPrompts.cs`: Contiene prompts para interpretar puntuaciones

#### OpenAIService.cs
Implementación del servicio de integración con OpenAI que maneja:
- Llamadas a la API de OpenAI
- Gestión de tokens y costos
- Manejo de errores y reintentos
- Caché opcional para reducir costos
- Registro de métricas de uso

### @Infrastructure/Specifications/

Contiene evaluadores de especificaciones para consultas complejas:
- `SpecificationEvaluator.cs`: Evaluador básico de especificaciones
- `SpecificationEvaluatorWithProjection.cs`: Evaluador con proyección de datos

### @Infrastructure/Persistence/EvaluacionDocenteDbContext.cs

Contexto principal de Entity Framework Core que:
- Hereda de DbContext de EF Core
- Configura todas las entidades del dominio
- Aplica las configuraciones de mapeo
- Implementa patrones de auditoría (createdAt, updatedAt, etc.)
- Incluye la inicialización de datos (DataSeeder)
- Configura comportamientos de seguimiento y serialización

### @Infrastructure/Persistence/EvaluacionDocenteDbContextFactory.cs

Implementa IDbContextFactory para permitir:
- Creación de contexto para herramientas de migración
- Inyección de dependencias en aplicaciones de consola
- Pruebas unitarias del contexto

## Tecnologías Utilizadas

### Entity Framework Core
- ORM para .NET
- Soporte para PostgreSQL a través de Npgsql
- Migraciones de base de datos
- Patrón Repository
- Configuraciones de mapeo
- Consultas LINQ

### PostgreSQL
- Base de datos relacional
- Soporte para UUIDs
- Características de integridad referencial
- Índices para optimización de consultas
- Soporte para JSON (usado en logs de IA)

### OpenAI API
- Integración con modelos GPT-4o-mini
- Gestión de tokens
- Prompts especializados
- Registro de interacciones
- Manejo de errores y reintentos

### Polly
- Gestión de reintentos para operaciones de red
- Timeouts y circuit breakers
- Políticas de resiliencia para servicios externos

## Configuración de Inyección de Dependencias

### DependencyInjection.cs
Módulo principal que registra todos los servicios de infraestructura:

- Registra todos los repositorios con su implementación concreta
- Configura Entity Framework Core con PostgreSQL
- Registra el DbContext principal
- Configura servicios de IA con políticas de resiliencia
- Registra convertidores de tipo
- Configura servicios de logging

## Patrones de Diseño Implementados

### Repository Pattern
Implementa repositorios concretos para cada entidad del dominio, proporcionando métodos para operaciones CRUD y consultas específicas.

### Unit of Work
Implementa el patrón Unit of Work a través de la clase UnitOfWork para coordinar múltiples operaciones de repositorio en una sola transacción.

### Strongly Typed IDs
Utiliza IDs fuertemente tipados para prevenir errores de asignación incorrecta de identificadores entre diferentes entidades.

### Value Objects
Implementa objetos de valor como tipos personalizados que encapsulan lógica de validación.

### Specification Pattern
Implementa el patrón Specification para encapsular criterios de consulta complejos.

## Seguridad y Protección de Datos

- Validación de entrada en todos los puntos de acceso
- Uso de conexiones seguras a la base de datos
- Protección contra inyección SQL
- Registro de auditoría para operaciones críticas
- Cifrado de credenciales en variables de entorno

## Rendimiento y Optimización

- Uso de conexiones a la base de datos con pooling
- Implementación de consultas específicas para evitar carga innecesaria
- Configuración de índices para optimizar consultas
- Gestión eficiente de recursos de IA
- Caché opcional para reducir costos y latencia

## Escalabilidad

- Configuración de conexión con pooling para manejar múltiples conexiones
- Configuración de timeouts y reintentos para manejar sobrecarga temporal
- Uso de servicios externos (IA) con políticas de resiliencia
- Arquitectura modular que permite escalado horizontal

## Manejo de Errores

- Políticas de reintentos para operaciones de red
- Logging detallado de errores
- Manejo específico de errores de base de datos
- Registro de métricas de IA en caso de fallos

## Pruebas y Validación

- Configuración para pruebas con bases de datos en memoria
- Implementación de repositorios que facilitan el mocking
- Validación de configuraciones de mapeo
- Pruebas de migraciones

## Configuración de Entorno

- Soporte para diferentes entornos (desarrollo, pruebas, producción)
- Configuración externa a través de appsettings
- Variables de entorno para credenciales
- Configuración de cadena de conexión

## Documentación Relacionada

Para comprender mejor cómo esta capa se integra con el resto del sistema, consulta estos documentos:

- [README Principal](../README.md) - Documentación general del proyecto
- [Domain/README.md](../Domain/README.md) - Documentación de la capa de dominio que esta capa implementa
- [Application/README.md](../Application/README.md) - Documentación de la capa de aplicación que utiliza estos servicios
- [WebAPI/README.md](../WebAPI/README.md) - Documentación de la capa de presentación que consume esta infraestructura
- [docs/Infrastructure/GUIA_MIGRACION_DB.md](GUIA_MIGRACION_DB.md) - Guía detallada sobre migraciones de base de datos
- [docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md](GUIA_PRUEBAS_POSTMAN.md) - Guía sobre pruebas de la infraestructura
- [docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md](ESCALABILIDAD_PRODUCCION.md) - Análisis de cómo la infraestructura soporta escalabilidad
- [docs/Infrastructure/evaluacion_rendimiento.md](evaluacion_rendimiento.md) - Evaluación de rendimiento de la infraestructura
- [docs/Infrastructure/Evaluation.md](Evaluation.md) - Evaluación detallada de la capa de infraestructura
- [docs/Application/RECOMENDACIONES_MEJORA.md](../docs/Application/RECOMENDACIONES_MEJORA.md) - Recomendaciones específicas sobre optimizaciones de infraestructura
- [docs/Application/ImprovementsSummary.md](../docs/Application/ImprovementsSummary.md) - Resumen de mejoras implementadas en la infraestructura

## Consideraciones Especiales

El corte 3 en la entidad Cuts es especialmente importante ya que representa la fase de cierre del módulo, donde se evalúa la experiencia general del estudiante con el profesor. La correcta implementación de este corte asegura que el flujo de evaluación esté completo para las tres fases del módulo: inicio, desarrollo y cierre.