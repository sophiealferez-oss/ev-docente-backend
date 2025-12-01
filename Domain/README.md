# Domain

Capa de dominio del sistema de evaluación docente. Contiene la lógica de negocio principal, entidades, objetos de valor y eventos de dominio que representan el corazón del sistema.

Esta capa es independiente de tecnologías externas y frameworks, siguiendo los principios de Arquitectura Limpia.

## Descripción General

La capa de dominio es el núcleo del sistema de evaluación docente. Define las entidades, objetos de valor, reglas de negocio y eventos que representan la lógica del negocio de evaluación de profesores. Esta capa no depende de capas externas, lo que permite mantenerla pura y fácilmente testeable.

El dominio representa un sistema de evaluación docente estructurado en módulos académicos, donde cada módulo tiene tres fases de evaluación: inicio, desarrollo y cierre. El sistema evalúa aspectos como la claridad en la enseñanza, el ambiente de clase, la disponibilidad del profesor, la retroalimentación y la motivación del estudiante, entre otros.

## Arquitectura Interna

### @Domain/Entities/

Directorio principal que contiene todas las entidades del dominio organizadas por agregados:

#### BaseQuestions/
Contiene las entidades relacionadas con las preguntas base del sistema:
- `BaseQuestion.cs`: Entidad principal que representa una pregunta base del sistema de evaluación
  - Tiene un texto descriptivo
  - Tiene un número de orden
  - Tiene un tipo (calificación o texto)
  - Pertenece a un número de corte específico (1, 2 o 3)
  - Puede tener múltiples respuestas de estudiantes
- `BaseQuestionId.cs`: Tipo especializado para el ID de la pregunta base, implementando StronglyTypedId

#### BaseQuestionAnswers/
Contiene las entidades relacionadas con las respuestas a preguntas base:
- `BaseQuestionAnswer.cs`: Representa la respuesta de un estudiante a una pregunta base
  - Tiene una puntuación (1-5) para preguntas de tipo calificación
  - Puede tener un texto adicional para preguntas de tipo texto
  - Referencia a la pregunta base
  - Referencia al estudiante que dio la respuesta
- `BaseQuestionAnswerId.cs`: Tipo especializado para el ID de la respuesta a pregunta base

#### CustomQuestions/
Contiene las entidades relacionadas con las preguntas personalizadas generadas por IA:
- `CustomQuestion.cs`: Representa preguntas generadas dinámicamente por IA basadas en respuestas negativas a las preguntas base
  - Texto de la pregunta generado por IA
  - Justificación del estudiante
  - Puntuación de la respuesta
  - Fecha de generación
  - Referencia a la pregunta base que originó esta pregunta
  - Referencia a la sesión de evaluación
- `CustomQuestionId.cs`: Tipo especializado para el ID de la pregunta personalizada

#### CustomQuestionAnswers/
Contiene las entidades relacionadas con las respuestas a preguntas personalizadas:
- `CustomQuestionAnswer.cs`: Representa la respuesta de un estudiante a una pregunta personalizada
  - Justificación del estudiante
  - Puntuación de la respuesta
  - Referencia a la pregunta personalizada
  - Referencia a la pregunta base que originó la pregunta personalizada
- `CustomQuestionAnswerId.cs`: Tipo especializado para el ID de la respuesta a pregunta personalizada

#### EvaluationSessions/
Contiene las entidades relacionadas con las sesiones de evaluación:
- `EvaluationSession.cs`: Representa una sesión de evaluación activa para un estudiante evaluando a un profesor
  - Estado actual de la evaluación (en curso, completada)
  - Referencia al estudiante, profesor, asignatura, módulo, corte
  - Puntuación resumida de la evaluación
  - Fecha y hora de registro
  - Referencia a todas las respuestas dadas en esta sesión
- `EvaluationSessionId.cs`: Tipo especializado para el ID de la sesión de evaluación

#### Cuts/
Contiene las entidades relacionadas con los cortes de evaluación:
- `Cut.cs`: Representa un corte de evaluación (inicio, desarrollo, cierre del módulo)
  - Número de corte (1, 2 o 3)
  - Referencia a la asignatura
  - Colección de preguntas base asociadas
- `CutId.cs`: Tipo especializado para el ID del corte

#### Modules/
Contiene las entidades relacionadas con los módulos académicos:
- `Module.cs`: Representa un módulo académico
  - Número del módulo
  - Referencia al período académico
  - Colección de asignaturas
  - Colección de cortes de evaluación
- `ModuleId.cs`: Tipo especializado para el ID del módulo

#### Periods/
Contiene las entidades relacionadas con los períodos académicos:
- `Period.cs`: Representa un período académico
  - Número del período
  - Referencia al programa académico
  - Colección de módulos
- `PeriodId.cs`: Tipo especializado para el ID del período

#### Programs/
Contiene las entidades relacionadas con los programas académicos:
- `Program.cs`: Representa un programa académico (Técnico, Pregrado, Postgrado)
  - Nombre del programa
  - Cantidad total de períodos
  - Referencia al tipo de programa
  - Colección de períodos
- `ProgramId.cs`: Tipo especializado para el ID del programa

#### ProgramTypes/
Contiene las entidades relacionadas con los tipos de programas:
- `ProgramType.cs`: Representa el tipo de programa académico
  - Código del tipo (TÉCNICOS LABORALES, PREGRADOS, POSTGRADOS)
  - Colección de programas
- `ProgramTypeId.cs`: Tipo especializado para el ID del tipo de programa

#### Professors/
Contiene las entidades relacionadas con los profesores:
- `Professor.cs`: Representa al profesor evaluado
  - Nombre completo
  - Documento de identidad
  - Referencia al turno
  - Colección de asignaturas que imparte
- `ProfessorId.cs`: Tipo especializado para el ID del profesor

#### ProfessorSubjects/
Contiene las entidades relacionadas con la relación entre profesores y asignaturas:
- `ProfessorSubject.cs`: Representa la relación entre un profesor y una asignatura
  - Referencia al profesor
  - Referencia a la asignatura
- `ProfessorSubjectId.cs`: Tipo especializado para el ID de la relación profesor-asignatura

#### Students/
Contiene las entidades relacionadas con los estudiantes:
- `Student.cs`: Representa al estudiante que realiza la evaluación
  - Documento de identidad
  - Número de teléfono
  - Estado de conversación activa
  - Referencia al turno
- `StudentId.cs`: Tipo especializado para el ID del estudiante

#### StudentEnrollments/
Contiene las entidades relacionadas con las inscripciones de estudiantes:
- `StudentEnrollment.cs`: Representa la inscripción de un estudiante en un programa, período, módulo y asignatura
  - Referencia al estudiante
  - Referencia al programa
  - Referencia al período
  - Referencia al módulo
  - Referencia a la asignatura
  - Fecha de inscripción
- `StudentEnrollmentId.cs`: Tipo especializado para el ID de la inscripción

#### Subjects/
Contiene las entidades relacionadas con las asignaturas:
- `Subject.cs`: Representa la asignatura específica que se evalúa
  - Nombre de la asignatura
  - Número de la asignatura
  - Referencia al módulo
  - Colección de sesiones de evaluación
- `SubjectId.cs`: Tipo especializado para el ID de la asignatura

#### Shifts/
Contiene las entidades relacionadas con los turnos:
- `Shift.cs`: Representa un turno (diurno, nocturno, fines de semana)
  - Nombre del turno
  - Colección de profesores
  - Colección de estudiantes
- `ShiftId.cs`: Tipo especializado para el ID del turno

#### OpenAI/
Contiene las entidades relacionadas con el uso de IA:
- `AiUsageLog.cs`: Registra el uso de servicios de IA para auditoría
  - Tokens de entrada y salida
  - Costo estimado
  - Fecha de uso
  - Tipo de operación
- `CustomOpenAIRequest.cs`: Representa una solicitud personalizada a la API de OpenAI
- `CustomOpenAIResponse.cs`: Representa una respuesta personalizada de la API de OpenAI
- `CustomMessage.cs`: Representa un mensaje dentro de una conversación con OpenAI
- `EvaluationResult.cs`: Resultado de una evaluación realizada por IA

### @Domain/ValueObjects/

Directorio que contiene todos los objetos de valor del dominio:

- `BaseQuestionText.cs`: Texto de la pregunta base, validado para cumplir con restricciones de formato y longitud
- `CustomQuestionText.cs`: Texto de la pregunta personalizada generada por IA
- `EvaluationSummary.cs`: Resumen de la evaluación generado por IA basado en las respuestas
- `Document.cs`: Documento de identidad de estudiante o profesor, validado para formato numérico
- `FullName.cs`: Nombre completo, validado para formato de texto
- `PhoneNumber.cs`: Número de teléfono del estudiante
- `ProgramName.cs`: Nombre del programa académico
- `ProgramTypeCode.cs`: Código que identifica el tipo de programa (TÉCNICOS LABORALES, PREGRADOS, POSTGRADOS)
- `Score.cs`: Puntuación numérica entre 1 y 5 para respuestas a preguntas base
- `StudentAnswerText.cs`: Texto de respuesta adicional del estudiante a preguntas base de tipo texto
- `ShiftName.cs`: Nombre del turno (Diurna, Nocturna, Fines de semana)
- `SubjectName.cs`: Nombre de la asignatura
- `CutNumber.cs`: Número del corte de evaluación (1, 2, 3)
- `ModuleNumber.cs`: Número del módulo académico
- `PeriodNumber.cs`: Número del período académico
- `SubjectNumber.cs`: Número de la asignatura
- `TotalPeriods.cs`: Cantidad total de períodos en un programa académico
- `ConversationState.cs`: Estado actual de la conversación con el estudiante

Cada objeto de valor:
- Es inmutable
- Contiene lógica de validación en su constructor
- Implementa validación de reglas de negocio
- Proporciona métodos de creación fábrica que devuelven ErrorOr para manejar errores

### @Domain/Abstractions/

Directorio que contiene interfaces que definen contratos para capas externas:

- `IRepository.cs`: Interfaz base para repositorios genéricos
- `IBaseQuestionRepository.cs`: Contrato para el repositorio de preguntas base
- `IBaseQuestionAnswerRepository.cs`: Contrato para el repositorio de respuestas a preguntas base
- `ICustomQuestionRepository.cs`: Contrato para el repositorio de preguntas personalizadas
- `ICustomQuestionAnswerRepository.cs`: Contrato para el repositorio de respuestas a preguntas personalizadas
- `IEvaluationSessionRepository.cs`: Contrato para el repositorio de sesiones de evaluación
- `ICutRepository.cs`: Contrato para el repositorio de cortes
- `IModuleRepository.cs`: Contrato para el repositorio de módulos
- `IPeriodRepository.cs`: Contrato para el repositorio de períodos
- `IProfessorRepository.cs`: Contrato para el repositorio de profesores
- `IStudentRepository.cs`: Contrato para el repositorio de estudiantes
- `ISubjectRepository.cs`: Contrato para el repositorio de asignaturas
- `IProgramRepository.cs`: Contrato para el repositorio de programas
- `IProgramTypeRepository.cs`: Contrato para el repositorio de tipos de programas
- `IShiftRepository.cs`: Contrato para el repositorio de turnos
- `IStudentEnrollmentRepository.cs`: Contrato para el repositorio de inscripciones
- `IProfessorSubjectRepository.cs`: Contrato para el repositorio de relaciones profesor-asignatura
- `IAiUsageLogRepository.cs`: Contrato para el repositorio de logs de uso de IA
- `IOpenAIService.cs`: Contrato para el servicio de integración con OpenAI
- `IUnitOfWork.cs`: Contrato para el patrón Unit of Work

### @Domain/DomainEvents/

Directorio que contiene eventos de dominio para comunicación entre agregados:

#### BaseQuestion/
- `BaseQuestionCreatedDomainEvent.cs`: Evento emitido cuando se crea una pregunta base
- `BaseQuestionUpdatedDomainEvent.cs`: Evento emitido cuando se actualiza una pregunta base
- `BaseQuestionDeletedDomainEvent.cs`: Evento emitido cuando se elimina una pregunta base

#### BaseQuestionAnswer/
- `BaseQuestionAnswerCreatedDomainEvent.cs`: Evento emitido cuando se crea una respuesta a pregunta base
- `BaseQuestionAnswerUpdatedDomainEvent.cs`: Evento emitido cuando se actualiza una respuesta a pregunta base
- `BaseQuestionAnswerDeletedDomainEvent.cs`: Evento emitido cuando se elimina una respuesta a pregunta base

#### CustomQuestion/
- `CustomQuestionCreatedDomainEvent.cs`: Evento emitido cuando se crea una pregunta personalizada
- `CustomQuestionUpdatedDomainEvent.cs`: Evento emitido cuando se actualiza una pregunta personalizada
- `CustomQuestionDeletedDomainEvent.cs`: Evento emitido cuando se elimina una pregunta personalizada

#### CustomQuestionAnswer/
- `CustomQuestionAnswerCreatedDomainEvent.cs`: Evento emitido cuando se crea una respuesta a pregunta personalizada
- `CustomQuestionAnswerUpdatedDomainEvent.cs`: Evento emitido cuando se actualiza una respuesta a pregunta personalizada
- `CustomQuestionAnswerDeletedDomainEvent.cs`: Evento emitido cuando se elimina una respuesta a pregunta personalizada

#### EvaluationSession/
- `EvaluationSessionCreatedDomainEvent.cs`: Evento emitido cuando se crea una sesión de evaluación
- `EvaluationSessionUpdatedDomainEvent.cs`: Evento emitido cuando se actualiza una sesión de evaluación
- `EvaluationSessionDeletedDomainEvent.cs`: Evento emitido cuando se elimina una sesión de evaluación

#### Otros directorios de eventos/
Cada agregado tiene sus eventos correspondientes para notificar cambios importantes en su estado.

### @Domain/DomainErrors/

Directorio que contiene definiciones de errores específicos del dominio:

- `Errors.BaseQuestion.cs`: Definiciones de errores relacionados con preguntas base
- `Errors.BaseQuestionAnswer.cs`: Definiciones de errores relacionados con respuestas a preguntas base
- `Errors.CustomQuestion.cs`: Definiciones de errores relacionados con preguntas personalizadas
- `Errors.CustomQuestionAnswer.cs`: Definiciones de errores relacionados con respuestas a preguntas personalizadas
- `Errors.EvaluationSession.cs`: Definiciones de errores relacionados con sesiones de evaluación
- `Errors.Cut.cs`: Definiciones de errores relacionados con cortes
- `Errors.Module.cs`: Definiciones de errores relacionados con módulos
- `Errors.Period.cs`: Definiciones de errores relacionados con períodos
- `Errors.Professor.cs`: Definiciones de errores relacionados con profesores
- `Errors.Student.cs`: Definiciones de errores relacionados con estudiantes
- `Errors.Subject.cs`: Definiciones de errores relacionados con asignaturas
- `Errors.Program.cs`: Definiciones de errores relacionados con programas
- `Errors.ProgramType.cs`: Definiciones de errores relacionados con tipos de programa
- `Errors.Shift.cs`: Definiciones de errores relacionados con turnos
- `Errors.StudentEnrollment.cs`: Definiciones de errores relacionados con inscripciones
- `Errors.ProfessorSubject.cs`: Definiciones de errores relacionados con relaciones profesor-asignatura
- `Errors.AiUsageLog.cs`: Definiciones de errores relacionados con logs de IA

### @Domain/Primitives/

Directorio que contiene primitivas fundamentales del dominio:

- `Entity.cs`: Clase base para entidades con identidad única
- `ValueObject.cs`: Clase base para objetos de valor inmutables
- `AggregateRoot.cs`: Clase base para raíces de agregado
- `DomainEvent.cs`: Clase base para eventos de dominio
- `StronglyTypedId.cs`: Implementación base para IDs fuertemente tipados

### @Domain/Specifications/

Directorio que contiene implementaciones del patrón Specification:

- `BaseSpecification.cs`: Implementación base del patrón Specification
- `ISpecification.cs`: Interfaz para el patrón Specification
- `Modules/ModuleByPeriodIdAndModuleNumberSpecification.cs`: Especificación para encontrar módulos por período y número
- `Periods/PeriodByProgramIdAndPeriodNumberSpecification.cs`: Especificación para encontrar períodos por programa y número
- `Subjects/SubjectByModuleIdAndNameSpecification.cs`: Especificación para encontrar asignaturas por módulo y nombre
- `Subjects/SubjectsByModuleIdSpecification.cs`: Especificación para encontrar todas las asignaturas de un módulo

### @Domain/Common/

Directorio con componentes comunes del dominio:

#### Querying/
- `QueryParameters.cs`: Parámetros base para consultas
- `PaginationParameters.cs`: Parámetros para consultas con paginación
- `PaginatedList.cs`: Resultado paginado de una consulta

## Diagrama de Dominio

```
                    EvaluationSession
                   ┌─────────────────┐
                   │   Evaluation    │───→ Professor
                   │   Session       │
                   └─────────────────┘
                          │
                          │ (contiene múltiples)
                          ▼
    ┌─────────────────┐  BaseQuestion   ┌─────────────────┐
    │   Professor     │  Answer         │  BaseQuestion   │
    │                 │◄────────────────│                 │
    └─────────────────┘                 └─────────────────┘
           │                                        ▲
           │                                        │
           │                                        │ (pertenece a)
           ▼                                        │
    ┌─────────────────┐                    ┌─────────────────┐
    │   Subject       │                    │      Cut        │
    │                 │                    │                 │
    └─────────────────┘                    └─────────────────┘
           │                                        │
           │                                        │
           ▼                                        ▼
    ┌─────────────────┐                    ┌─────────────────┐
    │    Module       │                    │      Cut        │
    │                 │                    │                 │
    └─────────────────┘                    └─────────────────┘
           │                                        │
           │                                        │
           ▼                                        ▼
    ┌─────────────────┐                    ┌─────────────────┐
    │    Period       │                    │      Cut        │
    │                 │                    │                 │
    └─────────────────┘                    └─────────────────┘
           │
           │
           ▼
    ┌─────────────────┐
    │    Program      │
    │                 │
    └─────────────────┘
           │
           │
           ▼
    ┌─────────────────┐
    │  ProgramType    │
    │                 │
    └─────────────────┘

                     Student
                   ┌─────────────────┐
                   │    Student      │
                   │                 │
                   └─────────────────┘
                          │
                          │ (realiza múltiples)
                          ▼
    ┌─────────────────┐  Evaluation   ┌─────────────────┐
    │ StudentEnroll-  │    Session    │ CustomQuestion  │
    │   ment          │◄─────────────→│    Answer       │
    └─────────────────┘               └─────────────────┘
           │                                        ▲
           │                                        │
           │                                        │ (responde)
           ▼                                        │
    ┌─────────────────┐                    ┌─────────────────┐
    │    Program      │                    │ CustomQuestion  │
    │                 │                    │                 │
    └─────────────────┘           │                                        │ (generada de)
           │                                        ▼
    ┌─────────────────┐                    ┌─────────────────┐
    │    Period       │                    │  BaseQuestion   │
    │                 │                    │                 │
    └─────────────────┘                    └─────────────────┘
           │
           │
           ▼
    ┌─────────────────┐
    │    Module       │
    │                 │
    └─────────────────┘
           │
           │
           ▼
    ┌─────────────────┐
    │    Subject      │
    │                 │
    └─────────────────┘
```

## Reglas de Negocio

1. **Validación de Puntuaciones**: Las respuestas a preguntas base deben tener una puntuación entre 1 y 5.
2. **Flujo de Evaluación por Cortes**: Las preguntas se presentan en orden según el número de corte (1: inicio, 2: desarrollo, 3: cierre).
3. **Unicidad de Sesiones**: No se permiten múltiples sesiones activas para el mismo estudiante, profesor, materia y corte.
4. **Generación de Preguntas Personalizadas**: Las preguntas personalizadas solo se generan si las respuestas a preguntas base son inferiores a un umbral (menos de 3.6).
5. **Integridad de Datos**: Todas las entidades tienen identificadores únicos y validaciones de integridad.
6. **Relación Profesor-Asignatura**: Un profesor puede impartir múltiples asignaturas, pero una asignatura solo está asociada a un profesor por sesión de evaluación.
7. **Inscripción de Estudiantes**: Los estudiantes deben estar inscritos en un programa, período, módulo y asignatura para poder participar en la evaluación.

## Patrones de Diseño Implementados

1. **Entity**: Cada entidad tiene un ID único y comportamiento específico inherente a ella.
2. **Value Object**: Implementado en objetos como BaseQuestionText, Score, Document, etc., para encapsular atributos con lógica de validación.
3. **Aggregate Root**: Determinadas entidades actúan como raíces de agregado para mantener la coherencia del modelo.
4. **Domain Event**: Eventos que representan algo importante que ocurrió en el dominio, usados para comunicación entre agregados.
5. **Factory**: Para crear entidades complejas con lógica de validación en la creación.
6. **Specification**: Para encapsular lógica de consulta compleja.
7. **Strongly Typed ID**: Para prevenir errores de asignación incorrecta de identificadores entre diferentes entidades.

## Validaciones y Reglas de Negocio

- Cada entidad implementa validaciones en su constructor o métodos de creación.
- Las entidades utilizan el patrón ErrorOr para manejar errores de validación.
- Las reglas de negocio están encapsuladas dentro de las entidades mismas.
- Los objetos de valor validan inmediatamente su estado en la creación.

## Estado de las Entidades

Todas las entidades implementan un patrón de seguimiento de estado (deleted_at, created_at, updated_at) para soportar soft deletes y auditoría de cambios.

## Relaciones entre Entidades

- **EvaluationSession** tiene relaciones con Student, Professor, Subject, Module, Period, Program y Cut
- **BaseQuestion** puede tener múltiples BaseQuestionAnswer
- **CustomQuestion** puede tener múltiples CustomQuestionAnswer
- **Student** tiene relaciones con Program, Period, Module, Subject y EvaluationSession
- **Professor** tiene relaciones con Subject y EvaluationSession
- **Subject** pertenece a un Module y puede tener múltiples EvaluationSession
- **Module** pertenece a un Period y puede tener múltiples Subject
- **Period** pertenece a un Program y puede tener múltiples Module
- **Cut** está asociado con Subject y EvaluationSession

## Casos de Uso del Dominio

- Creación de una nueva sesión de evaluación
- Responder preguntas base (puntuación 1-5 con justificación opcional)
- Generar preguntas personalizadas basadas en respuestas negativas
- Responder preguntas personalizadas con justificación
- Finalizar sesión de evaluación
- Generar resumen de la evaluación
- Validar unicidad de sesiones de evaluación
- Gestionar el flujo de evaluación a través de los 3 cortes

## Responsabilidades de la Capa de Dominio

1. Definir las entidades centrales del sistema
2. Implementar las reglas de negocio fundamentales
3. Validar la integridad de los datos del dominio
4. Definir los objetos de valor que encapsulan atributos complejos
5. Proveer interfaces que las capas superiores deben implementar
6. Mantener la independencia de frameworks y capas externas
7. Definir los eventos que ocurren en el dominio
8. Asegurar la consistencia de los agregados del dominio

## Consideraciones de Seguridad

- Las entidades no contienen lógica de autenticación, pero sí validaciones de negocio relacionadas con seguridad lógica
- Se validan restricciones de negocio para prevenir estados inválidos
- Se implementan mecanismos para evitar accesos no autorizados según la lógica de negocio

## Escalabilidad

- La estructura de dominio permite escalar horizontalmente ya que no depende de recursos externos
- Se pueden añadir nuevas entidades sin afectar el funcionamiento existente
- La lógica de negocio está claramente separada de la lógica de persistencia
- El uso de interfaces permite diferentes implementaciones según sea necesario

## Integración con IA

- Registro de interacciones con servicios de IA
- Validación de respuestas generadas por IA
- Seguimiento de métricas de uso de IA

## Documentación Relacionada

Para comprender mejor cómo esta capa se integra con el resto del sistema, consulta estos documentos:

- [README Principal](../README.md) - Documentación general del proyecto
- [Application/README.md](../Application/README.md) - Documentación de la capa de aplicación que interactúa con este dominio
- [docs/Application/README.md](../docs/Application/README.md) - Documentación más detallada de la capa de aplicación
- [docs/Infrastructure/README.md](../docs/Infrastructure/README.md) - Documentación de la capa de infraestructura que implementa las interfaces del dominio
- [docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md](../docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md) - Análisis de escalabilidad que incluye consideraciones sobre el modelo de dominio
- [docs/Infrastructure/evaluacion_rendimiento.md](../docs/Infrastructure/evaluacion_rendimiento.md) - Evaluación de rendimiento que incluye métricas del modelo de dominio
- [docs/Application/RECOMENDACIONES_MEJORA.md](../docs/Application/RECOMENDACIONES_MEJORA.md) - Recomendaciones específicas sobre mejoras al modelo de dominio

Esta capa forma la base sólida sobre la cual se construyen las demás capas del sistema, garantizando que la lógica de negocio se mantenga pura y sin contaminación de detalles técnicos externos. El sistema está diseñado para evaluar profesores a lo largo de tres fases del módulo: inicio (corte 1), desarrollo (corte 2) y cierre (corte 3), lo que permite una evaluación completa y progresiva del desempeño docente.