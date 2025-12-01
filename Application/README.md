# Application

Capa de aplicación del sistema de evaluación docente. Contiene la lógica de aplicación y orquesta los casos de uso del sistema de evaluación docente. Esta capa implementa el patrón CQRS (Command Query Responsibility Segregation) y actúa como intermediario entre la capa de presentación y la capa de dominio.

## Descripción General

La capa de aplicación es donde se define la lógica de procesamiento de los casos de uso específicos del sistema de evaluación docente. Actúa como un intermediario entre la capa de presentación (WebAPI) y la capa de dominio, coordinando las operaciones y asegurando que las reglas de negocio se apliquen correctamente.

Esta capa contiene:
- Comandos y manejadores de comandos para operaciones de modificación
- Consultas y manejadores de consultas para operaciones de lectura
- Validadores para asegurar la integridad de los datos entrantes
- Servicios de aplicación que coordinan múltiples entidades
- DTOs (Data Transfer Objects) para la comunicación con las capas externas
- Comportamientos de manejo de comandos/consultas

## Arquitectura Interna

### @Application/Abstractions/

Directorio que contiene las abstracciones y contratos que definen cómo se deben implementar los comandos y consultas. Incluye interfaces para:

- `ICommand.cs`: Define un comando que modifica el estado del sistema
- `ICommandHandler.cs`: Define el manejador para un comando específico
- `IQuery.cs`: Define una consulta que obtiene datos del sistema
- `IQueryHandler.cs`: Define el manejador para una consulta específica

Estas interfaces forman parte del patrón CQRS y se implementan utilizando la biblioteca MediatR para facilitar la comunicación entre comandos y sus manejadores.

### @Application/Common/

Contiene componentes compartidos que son utilizados en toda la capa de aplicación:

- `Behaviors/`: Comportamientos que se aplican de forma transversal a todos los comandos y consultas, como validación y manejo de transacciones
- `Queries/`: Extensiones y utilidades para construir consultas paginadas
- `QuestionOptionsService.cs`: Servicio que proporciona opciones de preguntas para mejorar la experiencia de usuario
- `Mappings/`: Configuraciones de mapeo entre objetos de dominio y DTOs

**UnitOfWorkBehavior**: Implementa el patrón Unit of Work para asegurar que todas las operaciones dentro de un comando se ejecuten como una unidad atómica. Si alguna operación falla, todas las operaciones se revierten.

**ValidationBehavior**: Aplica automáticamente la validación definida en los validadores de FluentValidation antes de ejecutar un comando o consulta.

### @Application/UseCase/

Contiene todos los casos de uso organizados por entidad/agregado del dominio:

#### BaseQuestionAnswers/
Casos de uso relacionados con las respuestas a preguntas base:
- `Commands/`: Funcionalidades para crear, actualizar y eliminar respuestas a preguntas base
- `Queries/`: Funcionalidades para obtener respuestas a preguntas base
- `Events/`: Manejadores de eventos de dominio relacionados con respuestas a preguntas base

#### BaseQuestions/
Casos de uso relacionados con las preguntas base:
- `Commands/`: Funcionalidades CRUD para preguntas base
- `Queries/`: Funcionalidades para obtener preguntas base
- `Events/`: Manejadores de eventos de dominio relacionados con preguntas base

#### CustomQuestionAnswers/
Casos de uso para respuestas a preguntas personalizadas:
- `Commands/`: Funcionalidades CRUD para respuestas a preguntas personalizadas
- `Queries/`: Funcionalidades para obtener respuestas a preguntas personalizadas
- `Events/`: Manejadores de eventos para respuestas a preguntas personalizadas

#### CustomQuestions/
Casos de uso para preguntas personalizadas:
- `Commands/`: Funcionalidades CRUD para preguntas personalizadas
- `Queries/`: Funcionalidades para obtener preguntas personalizadas
- `Events/`: Manejadores de eventos para preguntas personalizadas

#### Cuts/
Casos de uso para los cortes de evaluación:
- `Commands/`: Funcionalidades CRUD para cortes (1, 2, 3: inicio, desarrollo, cierre)
- `Queries/`: Funcionalidades para obtener cortes
- `Events/`: Manejadores de eventos para cortes

#### EvaluationSessions/
Casos de uso para sesiones de evaluación:
- `Commands/`: Funcionalidades CRUD para sesiones de evaluación
- `GetNextStep/`: Caso de uso especial para obtener el siguiente paso en la evaluación
- `Queries/`: Funcionalidades para obtener sesiones de evaluación
- `Events/`: Manejadores de eventos para sesiones de evaluación

#### Modules/
Casos de uso para módulos académicos:
- `Commands/`: Funcionalidades CRUD para módulos
- `Queries/`: Funcionalidades para obtener módulos
- `Events/`: Manejadores de eventos para módulos

#### Periods/
Casos de uso para períodos académicos:
- `Commands/`: Funcionalidades CRUD para períodos
- `Queries/`: Funcionalidades para obtener períodos
- `Events/`: Manejadores de eventos para períodos

#### Professors/
Casos de uso para profesores:
- `Commands/`: Funcionalidades CRUD para profesores
- `Queries/`: Funcionalidades para obtener profesores
- `Events/`: Manejadores de eventos para profesores

#### Programs/
Casos de uso para programas académicos:
- `Commands/`: Funcionalidades CRUD para programas
- `Queries/`: Funcionalidades para obtener programas
- `Events/`: Manejadores de eventos para programas

#### Students/
Casos de uso para estudiantes:
- `Commands/`: Funcionalidades CRUD para estudiantes
- `Queries/`: Funcionalidades para obtener estudiantes
- `Events/`: Manejadores de eventos para estudiantes

#### Subjects/
Casos de uso para asignaturas:
- `Commands/`: Funcionalidades CRUD para asignaturas
- `Queries/`: Funcionalidades para obtener asignaturas
- `Events/`: Manejadores de eventos para asignaturas

#### Evaluations/
Subdirectorio especializado en el flujo principal de evaluación:
- `AnswerBaseQuestion/`: Caso de uso para responder preguntas base
- `AnswerCustomQuestion/`: Caso de uso para responder preguntas personalizadas
- `GetNextEvaluationStep/`: Caso de uso para determinar el siguiente paso en la evaluación

### @Application/Validators/

Contiene todos los validadores que utilizan FluentValidation para validar objetos de comando y consulta antes de ser procesados:

- Validadores para cada tipo de comando (Create, Update, Delete)
- Validadores específicos para los casos de uso de evaluación
- Validadores que aseguran la integridad de los datos según las reglas de negocio

Por ejemplo:
- `BaseQuestionAnswerCommandValidator`: Valida que las respuestas a preguntas base estén en el rango correcto (1-5)
- `EvaluationValidator`: Valida la lógica de evaluación antes de procesarla

### @Application/DependencyInjection.cs

Contiene la lógica de registro de servicios necesarios para la capa de aplicación, incluyendo:

- Registro de todos los manejadores de comandos y consultas
- Configuración de comportamientos (Validation, UnitOfWork)
- Registro de servicios de aplicación
- Configuración de mapeadores de objetos
- Configuración de validadores

## Patrones de Diseño Implementados

### CQRS (Command Query Responsibility Segregation)

La capa implementa el patrón CQRS donde las operaciones de escritura (comandos) están separadas de las operaciones de lectura (consultas). Esto permite optimizar cada operación de forma independiente y mejorar el rendimiento del sistema.

### Mediator

Utiliza la biblioteca MediatR para implementar el patrón Mediator, lo que permite desacoplar los objetos que envían los mensajes de los objetos que los reciben. Esto facilita la extensibilidad y mantenimiento del código.

### Repository Pattern

Aunque las implementaciones concretas están en la capa de infraestructura, la capa de aplicación define las interfaces de repositorio que se utilizan para interactuar con las entidades del dominio.

### Factory Pattern

Se utilizan factories para la creación de entidades complejas con lógica de validación interna.

### Specification Pattern

Se utiliza en combinación con repositorios para encapsular condiciones de consulta complejas.

## Flujos de Evaluación Implementados

### Flujo de Evaluación Completo

1. Creación de sesión de evaluación
2. Obtención de la siguiente pregunta base o personalizada
3. Procesamiento de la respuesta del estudiante
4. Posible generación de preguntas personalizadas basadas en respuestas negativas
5. Evaluación continua hasta completar todas las preguntas
6. Generación de resumen final

### Flujo de Preguntas Personalizadas

1. Análisis de puntuaciones bajas a preguntas base
2. Generación de preguntas personalizadas mediante IA
3. Solicitud de justificaciones al estudiante
4. Análisis de justificaciones para posibles preguntas de seguimiento
5. Registro de todas las interacciones con IA

## Integración con IA

La capa de aplicación coordina la interacción con la IA para:
- Generar preguntas personalizadas basadas en respuestas negativas
- Analizar justificaciones de los estudiantes
- Generar resúmenes de evaluación
- Evaluar la coherencia de las respuestas

## Validaciones Implementadas

Cada comando y consulta puede tener asociados uno o más validadores que aseguran:
- Validez de los datos de entrada
- Cumplimiento de reglas de negocio
- Integridad referencial
- Restricciones de dominio

## Configuración de Inyección de Dependencias

La capa expone un método `DependencyInjection.AddApplicationServices()` que registra todos los servicios necesarios:

- Todos los manejadores de comandos y consultas
- Comportamientos transversales
- Validadores
- Servicios de aplicación
- Mapeadores de objetos

## Seguridad y Autorización

Aunque la autenticación y autorización se implementan principalmente en la capa de presentación, la capa de aplicación puede incluir validaciones de seguridad específicas de dominio como:
- Verificación de permisos para acceder a ciertos recursos
- Validación de que las operaciones se realicen en contextos adecuados
- Protección contra operaciones no autorizadas

## Manejo de Errores

La capa utiliza la biblioteca ErrorOr para manejar errores de forma funcional, lo que permite:
- Devolver múltiples errores de forma estructurada
- Facilitar el manejo de errores en capas superiores
- Proporcionar mensajes de error detallados

## Aspectos de Rendimiento

- Uso de consultas específicas para evitar la carga de datos innecesarios
- Implementación de paginación para listados grandes
- Caché de resultados cuando sea apropiado
- Uso eficiente de recursos mediante el patrón Unit of Work

## Escalabilidad

- Diseño modular que permite añadir nuevos casos de uso sin afectar los existentes
- Separación clara de responsabilidades que facilita el mantenimiento
- Uso de interfaces que permiten diferentes implementaciones según sea necesario
- Configuración flexible mediante inyección de dependencias

## Pruebas

La capa está diseñada para ser fácilmente testeable:
- Separación de lógica de infraestructura
- Uso de interfaces para facilitar el mocking
- Casos de uso bien definidos y aislados
- Validadores independientes que se pueden testear por separado

## Documentación Relacionada

Para comprender mejor cómo esta capa se integra con el resto del sistema, consulta estos documentos:

- [README Principal](../README.md) - Documentación general del proyecto
- [Domain/README.md](../Domain/README.md) - Documentación de la capa de dominio que esta capa coordina
- [docs/Domain/README.md](../docs/Domain/README.md) - Documentación más detallada de la capa de dominio
- [WebAPI/README.md](../WebAPI/README.md) - Documentación de la capa de presentación que consume estos servicios
- [docs/Infrastructure/README.md](../docs/Infrastructure/README.md) - Documentación de la capa de infraestructura que implementa los repositorios
- [docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md](../docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md) - Análisis de escalabilidad que incluye consideraciones sobre la lógica de aplicación
- [docs/Infrastructure/evaluacion_rendimiento.md](../docs/Infrastructure/evaluacion_rendimiento.md) - Evaluación de rendimiento que incluye métricas de los casos de uso
- [docs/Application/RECOMENDACIONES_MEJORA.md](../docs/Application/RECOMENDACIONES_MEJORA.md) - Recomendaciones específicas sobre optimizaciones de la lógica de aplicación
- [docs/Application/ImprovementsSummary.md](../docs/Application/ImprovementsSummary.md) - Resumen de mejoras implementadas en la capa de aplicación
- [docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md](../docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md) - Guía de pruebas que incluye casos de uso de la capa de aplicación