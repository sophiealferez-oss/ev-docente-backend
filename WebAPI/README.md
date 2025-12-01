# WebAPI

Capa de presentación del sistema de evaluación docente. Expone la funcionalidad del sistema a través de una API RESTful siguiendo principios de arquitectura limpia y buenas prácticas de desarrollo web. Esta capa actúa como punto de entrada para clientes externos y coordina las interacciones con la capa de aplicación.

## Descripción General

La capa de presentación (WebAPI) es el punto de entrada principal del sistema de evaluación docente. Proporciona una API RESTful que expone los casos de uso implementados en la capa de aplicación. Se encarga de recibir solicitudes HTTP, autenticar usuarios, validar entradas, coordinar con la capa de aplicación y devolver respuestas adecuadas.

Esta capa contiene:
- Controladores MVC para cada recurso
- Configuración de la aplicación
- Configuración de Swagger para documentación de API
- Configuración de inyección de dependencias
- Configuración de serialización JSON
- Configuración de seguridad y autenticación

## Arquitectura Interna

### @WebAPI/Controllers/

Directorio que contiene todos los controladores MVC que exponen los endpoints de la API:

#### BaseController.cs
Clase base abstracta que proporciona funcionalidades comunes a todos los controladores:
- Configuración estándar para devolución de resultados
- Integración con MediatR para enviar comandos y consultas
- Configuración de formatos de respuesta

#### BaseQuestionsController.cs
Controlador para operaciones CRUD de preguntas base:
- `GET /api/basequestions`: Obtiene todas las preguntas base
- `GET /api/basequestions/{id}`: Obtiene una pregunta base específica
- `POST /api/basequestions`: Crea una nueva pregunta base
- `PUT /api/basequestions/{id}`: Actualiza una pregunta base existente
- `DELETE /api/basequestions/{id}`: Elimina una pregunta base

#### BaseQuestionAnswersController.cs
Controlador para operaciones CRUD de respuestas a preguntas base:
- `GET /api/basequestionanswers`: Obtiene todas las respuestas a preguntas base
- `GET /api/basequestionanswers/{id}`: Obtiene una respuesta específica
- `POST /api/basequestionanswers`: Crea una nueva respuesta
- `PUT /api/basequestionanswers/{id}`: Actualiza una respuesta existente
- `DELETE /api/basequestionanswers/{id}`: Elimina una respuesta

#### CustomQuestionsController.cs
Controlador para operaciones CRUD de preguntas personalizadas:
- `GET /api/customquestions`: Obtiene todas las preguntas personalizadas
- `GET /api/customquestions/{id}`: Obtiene una pregunta personalizada específica
- `POST /api/customquestions`: Crea una nueva pregunta personalizada
- `PUT /api/customquestions/{id}`: Actualiza una pregunta personalizada existente
- `DELETE /api/customquestions/{id}`: Elimina una pregunta personalizada

#### CustomQuestionAnswersController.cs
Controlador para operaciones CRUD de respuestas a preguntas personalizadas:
- `GET /api/customquestionanswers`: Obtiene todas las respuestas a preguntas personalizadas
- `GET /api/customquestionanswers/{id}`: Obtiene una respuesta específica
- `POST /api/customquestionanswers`: Crea una nueva respuesta
- `PUT /api/customquestionanswers/{id}`: Actualiza una respuesta existente
- `DELETE /api/customquestionanswers/{id}`: Elimina una respuesta

#### CutsController.cs
Controlador para operaciones CRUD de cortes:
- `GET /api/cuts`: Obtiene todos los cortes
- `GET /api/cuts/{id}`: Obtiene un corte específico
- `POST /api/cuts`: Crea un nuevo corte
- `PUT /api/cuts/{id}`: Actualiza un corte existente
- `DELETE /api/cuts/{id}`: Elimina un corte

#### EvaluationSessionController.cs
Controlador para operaciones CRUD de sesiones de evaluación:
- `GET /api/evaluationsessions`: Obtiene todas las sesiones de evaluación
- `GET /api/evaluationsessions/{id}`: Obtiene una sesión específica
- `POST /api/evaluationsessions`: Crea una nueva sesión de evaluación
- `PUT /api/evaluationsessions/{id}`: Actualiza una sesión existente
- `DELETE /api/evaluationsessions/{id}`: Elimina una sesión

#### EvaluationsController.cs
Controlador específico para el flujo de evaluación:
- `POST /api/evaluations/answer-base-question`: Procesa la respuesta a una pregunta base
- `POST /api/evaluations/answer-custom-question`: Procesa la respuesta a una pregunta personalizada
- `GET /api/evaluations/next-step`: Obtiene el siguiente paso en la evaluación
- `GET /api/evaluations/{sessionId}/summary`: Obtiene el resumen de una evaluación

#### ModulesController.cs
Controlador para operaciones CRUD de módulos:
- `GET /api/modules`: Obtiene todos los módulos
- `GET /api/modules/{id}`: Obtiene un módulo específico
- `POST /api/modules`: Crea un nuevo módulo
- `PUT /api/modules/{id}`: Actualiza un módulo existente
- `DELETE /api/modules/{id}`: Elimina un módulo

#### PeriodsController.cs
Controlador para operaciones CRUD de períodos:
- `GET /api/periods`: Obtiene todos los períodos
- `GET /api/periods/{id}`: Obtiene un período específico
- `POST /api/periods`: Crea un nuevo período
- `PUT /api/periods/{id}`: Actualiza un período existente
- `DELETE /api/periods/{id}`: Elimina un período

#### ProfessorsController.cs
Controlador para operaciones CRUD de profesores:
- `GET /api/professors`: Obtiene todos los profesores
- `GET /api/professors/{id}`: Obtiene un profesor específico
- `POST /api/professors`: Crea un nuevo profesor
- `PUT /api/professors/{id}`: Actualiza un profesor existente
- `DELETE /api/professors/{id}`: Elimina un profesor

#### ProgramsController.cs
Controlador para operaciones CRUD de programas:
- `GET /api/programs`: Obtiene todos los programas
- `GET /api/programs/{id}`: Obtiene un programa específico
- `POST /api/programs`: Crea un nuevo programa
- `PUT /api/programs/{id}`: Actualiza un programa existente
- `DELETE /api/programs/{id}`: Elimina un programa

#### StudentsController.cs
Controlador para operaciones CRUD de estudiantes:
- `GET /api/students`: Obtiene todos los estudiantes
- `GET /api/students/{id}`: Obtiene un estudiante específico
- `POST /api/students`: Crea un nuevo estudiante
- `PUT /api/students/{id}`: Actualiza un estudiante existente
- `DELETE /api/students/{id}`: Elimina un estudiante

#### SubjectsController.cs
Controlador para operaciones CRUD de asignaturas:
- `GET /api/subjects`: Obtiene todas las asignaturas
- `GET /api/subjects/{id}`: Obtiene una asignatura específica
- `POST /api/subjects`: Crea una nueva asignatura
- `PUT /api/subjects/{id}`: Actualiza una asignatura existente
- `DELETE /api/subjects/{id}`: Elimina una asignatura

#### WhatsAppController.cs
Controlador para integración con WhatsApp Business API:
- `POST /api/whatsapp/webhook`: Recibe mensajes de WhatsApp

#### ChatGptController.cs
Controlador para operaciones directas con el servicio de IA:
- `POST /api/chatgpt/evaluate`: Evalúa una respuesta con IA
- `POST /api/chatgpt/generate-question`: Genera una pregunta personalizada

### @WebAPI/Json/

Directorio con convertidores personalizados para serialización JSON:

- `StronglyTypedIdJsonConverter.cs`: Convertidor personalizado para IDs fuertemente tipados

### @WebAPI/Properties/

Directorio con configuraciones específicas del proyecto:
- `launchSettings.json`: Configuración para diferentes entornos de ejecución

### @WebAPI/Program.cs

Punto de entrada principal de la aplicación que:
- Configura el host de la aplicación
- Registra servicios en el contenedor de inyección de dependencias
- Configura middleware de la aplicación
- Configura la API y enrutamiento
- Configura Swagger/OpenAPI
- Configura la base de datos
- Configura autenticación y autorización
- Configura CORS
- Configura políticas de seguridad

## Configuración de Seguridad

### Autenticación y Autorización
- Configuración de JWT para autenticación basada en tokens
- Políticas de autorización personalizadas
- Middleware de autenticación
- Controladores protegidos con atributos [Authorize]

### CORS
- Configuración de políticas CORS para permitir acceso desde dominios específicos
- Configuración diferente para entornos de desarrollo y producción

## Documentación de API

### Swagger/OpenAPI
- Configuración de Swagger UI para explorar endpoints
- Documentación automática de modelos y parámetros
- Soporte para pruebas directas de endpoints
- Versionado de API

## Configuración de Serialización

- Configuración personalizada de serialización JSON
- Manejo de fechas y formatos
- Manejo de objetos de valor
- Configuración de resolución de nombres de propiedades
- Manejo de referencias circulares

## Manejo de Errores

- Manejo de excepciones a través de filtros globales
- Respuestas de error estructuradas
- Logging detallado de errores
- Códigos de estado HTTP apropiados
- Mensajes de error amigables para el usuario

## Validación de Datos

- Validación de modelos de entrada usando Data Annotations
- Validación personalizada usando FluentValidation (configurada a través de la capa de aplicación)
- Respuestas de error estructuradas para validaciones fallidas
- Validación de parámetros de ruta y consulta

## Configuración de Inyección de Dependencias

### Extensiones de Configuración
- `DependencyInjection.cs`: Configura todos los servicios de la capa de presentación (importada desde Application)
- Registra controladores
- Configura MediatR para comunicación con capa de aplicación
- Configura AutoMapper para mapeo de objetos
- Configura servicios de terceros
- Configura servicios personalizados

## Patrones de Diseño Implementados

### RESTful API Design
- Seguimiento de convenciones REST para diseño de endpoints
- Uso apropiado de métodos HTTP
- Códigos de estado HTTP apropiados
- Estructura de URLs clara y consistente

### Dependency Injection
- Inyección de dependencias para todas las dependencias
- Configuración en Program.cs
- Uso de interfaces para desacoplamiento

### CQRS Integration
- Integración con MediatR para patrón CQRS
- Envío de comandos y consultas desde controladores
- Separación clara de operaciones de lectura y escritura

### DTO Pattern
- Uso de DTOs (Data Transfer Objects) para comunicación con clientes
- Mapeo entre objetos de dominio y DTOs
- DTOs específicos para cada operación

## Performance y Optimización

### Caching
- Configuración de caching HTTP
- Caching de respuestas para endpoints que lo requieran
- Caching en cliente y servidor

### Compression
- Configuración de compresión de respuestas (Gzip)
- Optimización de payloads de respuesta

### Pagination
- Soporte para paginación en endpoints de listado
- Parámetros estándar para control de paginación
- Links de navegación en respuesta si es necesario

## Escalabilidad

### Asynchronous Programming
- Uso extensivo de métodos asincrónicos
- Mejora del rendimiento bajo carga concurrente
- Uso eficiente de recursos del servidor

### Health Checks
- Configuración de endpoints de verificación de salud
- Verificación de dependencias externas
- Integración con sistemas de monitoreo

## Configuración de Entorno

### App Settings
- Configuración diferente para desarrollo, pruebas y producción
- Variables de entorno para credenciales
- Configuración de conexión a base de datos
- Configuración de servicios externos

### appsettings.json
- Valores de configuración por defecto
- Configuración de logging
- Configuración de Swagger
- Configuración de seguridad

### appsettings.Development.json
- Configuración específica para desarrollo
- Cadenas de conexión específicas
- Configuración de herramientas de desarrollo

## Integraciones Externas

### WhatsApp Business API
- Configuración para integración con WhatsApp
- Controladores específicos para manejar mensajes entrantes
- Webhooks para eventos de WhatsApp

### OpenAI API
- Configuración para integración con servicios de IA
- Endpoints para operaciones directas con IA
- Gestión de tokens y limitaciones de rate

## Pruebas

### Endpoints de Pruebas
- Configuración de endpoints para pruebas automatizadas
- Scripts para pruebas manuales
- Documentación de casos de uso

## Logging y Monitoreo

### Logging
- Configuración de logging estructurado
- Información detallada de solicitudes
- Logging de errores y rendimiento
- Configuración diferente por entorno

### Metrics
- Configuración para recolección de métricas
- Integración con sistemas de monitoreo
- Métricas personalizadas para operaciones de negocio

## Documentación de Endpoints

### endpoints.txt
Archivo que documenta todos los endpoints disponibles:
- Métodos HTTP soportados
- Parámetros de entrada
- Códigos de respuesta esperados
- Ejemplos de solicitud y respuesta
- Secuencia recomendada de pruebas

## Configuración de Compilación y Despliegue

### WebAPI.csproj
- Referencias a paquetes NuGet
- Configuración de compilación
- Configuración de versionado
- Configuración de propiedades de publicación

## Consideraciones Especiales

La arquitectura de esta capa mantiene una clara separación de responsabilidades siguiendo los principios de Arquitectura Limpia. La capa de presentación se comunica con la capa de aplicación a través de interfaces bien definidas, lo que permite cambiar la implementación subyacente sin afectar el contrato de la API.

El flujo de evaluación docente es especialmente crítico y está implementado como un proceso coordinado entre diferentes controladores, con estado gestionado a través de sesiones de evaluación.

Actualmente, la capa de presentación no incluye middleware personalizados, sino que se enfoca en la exposición de la API RESTful y la coordinación con la capa de aplicación.

## Documentación Relacionada

Para comprender mejor cómo esta capa se integra con el resto del sistema, consulta estos documentos:

- [README Principal](../README.md) - Documentación general del proyecto
- [Domain/README.md](../Domain/README.md) - Documentación de la capa de dominio que se expone a través de esta API
- [Application/README.md](../Application/README.md) - Documentación de la capa de aplicación que esta capa consume
- [Infrastructure/README.md](../Infrastructure/README.md) - Documentación de la capa de infraestructura que soporta esta capa
- [docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md](../docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md) - Guía para probar los endpoints de esta capa
- [docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md](../docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md) - Análisis de cómo esta capa soporta escalabilidad
- [docs/Infrastructure/evaluacion_rendimiento.md](../docs/Infrastructure/evaluacion_rendimiento.md) - Evaluación de rendimiento de los endpoints
- [docs/WebAPI/Evaluation.md](Evaluation.md) - Evaluación detallada de la capa de presentación
- [docs/Application/RECOMENDACIONES_MEJORA.md](../docs/Application/RECOMENDACIONES_MEJORA.md) - Recomendaciones específicas sobre la API
- [docs/Application/ImprovementsSummary.md](../docs/Application/ImprovementsSummary.md) - Resumen de mejoras implementadas en la API