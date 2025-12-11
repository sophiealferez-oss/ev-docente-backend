# Plan de Integración WhatsApp - Meta Cloud API

## Resumen Ejecutivo

| Aspecto | Detalle |
|---------|---------|
| **Proveedor** | Meta Cloud API (WhatsApp Business Platform) |
| **Volumen** | ~9,000 estudiantes |
| **Funcionalidades** | Recordatorios, Evaluación completa por chat (con IA), Notificación cierre de corte |
| **Background Jobs** | Hangfire |
| **Expiración conversación** | Hasta fin de ventana de evaluación |
| **Código país** | 57 (Colombia) |

---

## Decisiones Técnicas Pendientes

> **IMPORTANTE:** Antes de iniciar el desarrollo, definir estas decisiones:

### Palabras Clave de Comandos
- [ ] Definir comando para iniciar evaluación (propuesta: `INICIAR` o `1`)
- [ ] Definir comando para cancelar/pausar (propuesta: `CANCELAR`)
- [ ] Definir comando para ayuda (propuesta: `AYUDA`)
- [ ] Definir comando para siguiente evaluación (propuesta: `SIGUIENTE`)

### Manejo de Errores
- [ ] Decidir formato de mensaje de error en respuestas inválidas:
  - Opción A: Reenviar pregunta completa con mensaje de error
  - Opción B: Solo mensaje de error corto

### Indicador de Espera (IA)
- [ ] Decidir si mostrar indicador "escribiendo..." mientras IA procesa
  - Opción A: Con indicador (usuario sabe que está procesando)
  - Opción B: Sin indicador (más limpio)

### Múltiples Evaluaciones Pendientes
- [ ] Decidir flujo cuando hay varias evaluaciones:
  - Opción A: Listar todas y que elija
  - Opción B: Un mensaje por cada evaluación
  - Opción C: Automático secuencial

### Horario de Recordatorios
- [ ] Definir hora(s) de envío de recordatorios masivos
- [ ] Definir frecuencia (diaria, por evento, etc.)
- [ ] Definir si enviar solo cuando hay evaluaciones próximas a vencer

### Templates de Meta
- [ ] Crear template `evaluation_reminder_es` en Meta Business Manager
- [ ] Crear template `cut_closed_es` en Meta Business Manager
- [ ] Esperar aprobación de Meta (24-48 horas)

---

## Fase 0: Preparación y Configuración

### 0.1 Configuración de Meta Business
- [ ] Verificar que la cuenta de Meta Business esté verificada
- [ ] Verificar que el número de WhatsApp Business esté configurado
- [ ] Obtener el `Phone Number ID` de Meta
- [ ] Obtener el `Business Account ID` de Meta
- [ ] Generar `Access Token` permanente (o configurar renovación)
- [ ] Definir `Webhook Verify Token` (string secreto)
- [ ] Configurar URL del webhook en Meta (se hará después del deploy)

### 0.2 Configuración del Proyecto
- [ ] Agregar paquetes NuGet a `Infrastructure.csproj`:
  - Hangfire.Core
  - Hangfire.AspNetCore
  - Hangfire.PostgreSql
  - Polly (Circuit Breaker)
- [ ] Agregar sección `WhatsApp` en `appsettings.json`
- [ ] Agregar sección `WhatsApp` en `appsettings.Development.json`
- [ ] Agregar variables de entorno en Railway/Producción

---

## Fase 1: Capa de Dominio

### 1.1 Enumeraciones
- [ ] Crear `Domain/Entities/WhatsApp/MessageDirection.cs`
  - Valores: `Inbound`, `Outbound`
- [ ] Crear `Domain/Entities/WhatsApp/MessageStatus.cs`
  - Valores: `Queued`, `Sent`, `Delivered`, `Read`, `Failed`
- [ ] Crear `Domain/Entities/WhatsApp/ConversationState.cs`
  - Valores: `Idle`, `AwaitingStart`, `InEvaluation`, `AwaitingRating`, `AwaitingText`, `Completed`

### 1.2 Entidades
- [ ] Crear `Domain/Entities/WhatsApp/WhatsAppMessageId.cs`
  - StronglyTypedId para mensajes
- [ ] Crear `Domain/Entities/WhatsApp/WhatsAppMessage.cs`
  - Propiedades: Id, WhatsAppMessageId (de Meta), PhoneNumber, Direction, MessageType, Content, TemplateName, Status, ErrorCode, ErrorMessage, StudentId, EvaluationSessionId, CreatedAt, SentAt, DeliveredAt, ReadAt
  - Factory method `Create()` con validaciones
  - Métodos: `MarkAsSent()`, `MarkAsDelivered()`, `MarkAsRead()`, `MarkAsFailed()`
- [ ] Crear `Domain/Entities/WhatsApp/WhatsAppConversationId.cs`
  - StronglyTypedId para conversaciones
- [ ] Crear `Domain/Entities/WhatsApp/WhatsAppConversation.cs`
  - Propiedades: Id, PhoneNumber, StudentId, CurrentEvaluationSessionId, State, CurrentQuestionId, CurrentQuestionType, QuestionIndex, ConversationStartedAt, LastMessageAt, ExpiresAt, CreatedAt, UpdatedAt
  - Factory method `Create()`
  - Métodos: `StartEvaluation()`, `SetCurrentQuestion()`, `UpdateState()`, `Complete()`, `Reset()`

### 1.3 Abstracciones (Interfaces)
- [ ] Crear `Domain/Abstractions/IWhatsAppMessageRepository.cs`
  - Métodos: Add, GetById, GetByPhoneNumber, GetByStudentId, GetByStatus, GetPendingRetries
- [ ] Crear `Domain/Abstractions/IWhatsAppConversationRepository.cs`
  - Métodos: Add, GetById, GetByPhoneNumber, GetByStudentId, GetActiveByPhoneNumber, Update
- [ ] Crear `Domain/Abstractions/IWhatsAppService.cs`
  - Métodos: SendTextMessageAsync, SendTemplateMessageAsync, MarkMessageAsReadAsync

### 1.4 Errores de Dominio
- [ ] Crear `Domain/DomainErrors/Errors.WhatsApp.cs`
  - Errores: MessageNotFound, ConversationNotFound, InvalidPhoneNumber, SendFailed, TemplateNotFound, ConversationExpired, InvalidResponse, RateLimitExceeded

---

## Fase 2: Capa de Infraestructura - Persistencia

### 2.1 Configuraciones de EF Core
- [ ] Crear `Infrastructure/Persistence/Configurations/WhatsAppMessageConfiguration.cs`
  - Configurar tabla `whatsapp_messages`
  - Configurar índices: phone_number, status, student_id, created_at
  - Configurar conversiones de tipos
- [ ] Crear `Infrastructure/Persistence/Configurations/WhatsAppConversationConfiguration.cs`
  - Configurar tabla `whatsapp_conversations`
  - Configurar índice único: phone_number
  - Configurar índices: student_id, state

### 2.2 Actualizar DbContext
- [ ] Agregar `DbSet<WhatsAppMessage>` en `EvaluacionDocenteDbContext.cs`
- [ ] Agregar `DbSet<WhatsAppConversation>` en `EvaluacionDocenteDbContext.cs`
- [ ] Agregar configuraciones en `OnModelCreating()`

### 2.3 Migración de Base de Datos
- [ ] Crear migración: `dotnet ef migrations add AddWhatsAppTables`
- [ ] Revisar migración generada
- [ ] Aplicar migración en desarrollo: `dotnet ef database update`

### 2.4 Repositorios
- [ ] Crear `Infrastructure/Persistence/Repositories/WhatsAppMessageRepository.cs`
  - Implementar todos los métodos de la interfaz
  - Incluir queries optimizadas con índices
- [ ] Crear `Infrastructure/Persistence/Repositories/WhatsAppConversationRepository.cs`
  - Implementar todos los métodos de la interfaz
  - Manejar concurrencia (conversación única por teléfono)

---

## Fase 3: Capa de Infraestructura - Servicio WhatsApp

### 3.1 DTOs para Meta API
- [ ] Crear `Infrastructure/Services/WhatsApp/DTOs/WebhookPayload.cs`
  - Mapear estructura completa del webhook de Meta
  - Incluir: Entry, Changes, Value, Messages, Statuses, Contacts
- [ ] Crear `Infrastructure/Services/WhatsApp/DTOs/WebhookMessage.cs`
  - Propiedades: From, Id, Timestamp, Type, Text, Interactive, Button
- [ ] Crear `Infrastructure/Services/WhatsApp/DTOs/WebhookStatus.cs`
  - Propiedades: Id, Status, Timestamp, RecipientId, Errors
- [ ] Crear `Infrastructure/Services/WhatsApp/DTOs/SendMessageRequest.cs`
  - Para mensajes de texto simples
- [ ] Crear `Infrastructure/Services/WhatsApp/DTOs/SendTemplateRequest.cs`
  - Para mensajes de template con parámetros

### 3.2 Configuración
- [ ] Crear `Infrastructure/Services/WhatsApp/WhatsAppOptions.cs`
  - Propiedades: PhoneNumberId, BusinessAccountId, AccessToken, WebhookVerifyToken, ApiVersion, BaseUrl
  - Propiedades de Rate Limit: MessagesPerSecond, MaxConcurrentRequests, RetryDelaySeconds, MaxRetries
  - Propiedades de Templates: nombres de cada template

### 3.3 Servicio Principal
- [ ] Crear `Infrastructure/Services/WhatsApp/MetaWhatsAppService.cs`
  - Implementar `IWhatsAppService`
  - Inyectar `HttpClient` configurado con Polly
  - Método `SendTextMessageAsync()`: enviar mensaje de texto
  - Método `SendTemplateMessageAsync()`: enviar template con parámetros
  - Método `MarkMessageAsReadAsync()`: marcar mensaje como leído
  - Manejo de errores y logging
  - Normalización de números de teléfono (agregar 57 si falta)

### 3.4 Configuración de HttpClient con Polly
- [ ] Configurar Retry Policy (3 intentos con backoff exponencial)
- [ ] Configurar Circuit Breaker (5 fallos → abrir por 60 segundos)
- [ ] Configurar Timeout (30 segundos)
- [ ] Agregar headers de autenticación (Bearer token)

---

## Fase 4: Capa de Infraestructura - Background Jobs (Hangfire)

### 4.1 Configuración de Hangfire
- [ ] Agregar configuración de Hangfire en `DependencyInjection.cs`
  - Configurar PostgreSQL como storage
  - Configurar cantidad de workers
  - Configurar retención de jobs
- [ ] Agregar middleware de Hangfire Dashboard en `Program.cs`
  - Configurar autenticación del dashboard (producción)
  - Configurar ruta del dashboard (`/hangfire`)

### 4.2 Jobs de Background
- [ ] Crear `Infrastructure/BackgroundJobs/WhatsAppMessageQueueJob.cs`
  - Procesar cola de mensajes pendientes
  - Respetar rate limits (50 msg/seg)
  - Reintentos con backoff exponencial
  - Mover a dead letter después de max retries
- [ ] Crear `Infrastructure/BackgroundJobs/BulkReminderJob.cs`
  - Enviar recordatorios masivos a estudiantes
  - Dividir en lotes de 1,000
  - Delay entre lotes
  - Logging de progreso
- [ ] Crear `Infrastructure/BackgroundJobs/ConversationCleanupJob.cs`
  - Limpiar conversaciones expiradas (>48h inactivas)
  - Ejecutar cada hora

---

## Fase 5: Capa de Aplicación - Commands y Queries

### 5.1 Procesar Mensaje Entrante
- [ ] Crear `Application/UseCase/WhatsApp/Commands/ProcessIncomingMessage/ProcessIncomingMessageCommand.cs`
  - Propiedades: PhoneNumber, MessageId, MessageType, Content, Timestamp
- [ ] Crear `Application/UseCase/WhatsApp/Commands/ProcessIncomingMessage/ProcessIncomingMessageCommandHandler.cs`
  - Validar que el mensaje no esté duplicado (idempotencia)
  - Buscar o crear conversación
  - Identificar estudiante por teléfono
  - Delegar al `WhatsAppMessageHandler` para procesar flujo
  - Guardar mensaje en log

### 5.2 Enviar Recordatorio Individual
- [ ] Crear `Application/UseCase/WhatsApp/Commands/SendEvaluationReminder/SendEvaluationReminderCommand.cs`
  - Propiedades: StudentId, EvaluationSessionId
- [ ] Crear `Application/UseCase/WhatsApp/Commands/SendEvaluationReminder/SendEvaluationReminderCommandHandler.cs`
  - Obtener datos del estudiante, profesor, materia
  - Construir parámetros del template
  - Llamar a WhatsAppService.SendTemplateAsync
  - Guardar mensaje en log

### 5.3 Enviar Recordatorios Masivos
- [ ] Crear `Application/UseCase/WhatsApp/Commands/SendBulkReminders/SendBulkRemindersCommand.cs`
  - Propiedades: CutId (opcional), ShiftId (opcional), ScheduledTime (opcional)
- [ ] Crear `Application/UseCase/WhatsApp/Commands/SendBulkReminders/SendBulkRemindersCommandHandler.cs`
  - Obtener evaluaciones pendientes según filtros
  - Encolar mensajes en Hangfire
  - Retornar cantidad encolada

### 5.4 Notificar Cierre de Corte
- [ ] Crear `Application/UseCase/WhatsApp/Commands/NotifyCutClosed/NotifyCutClosedCommand.cs`
  - Propiedades: CutId
- [ ] Crear `Application/UseCase/WhatsApp/Commands/NotifyCutClosed/NotifyCutClosedCommandHandler.cs`
  - Obtener estudiantes que tenían evaluaciones en ese corte
  - Enviar template de cierre
  - Marcar conversaciones relacionadas como completadas

### 5.5 Consultar Estado de Conversación
- [ ] Crear `Application/UseCase/WhatsApp/Queries/GetConversationState/GetConversationStateQuery.cs`
  - Propiedades: PhoneNumber
- [ ] Crear `Application/UseCase/WhatsApp/Queries/GetConversationState/GetConversationStateQueryHandler.cs`
  - Retornar estado actual de la conversación
  - Incluir evaluación actual, pregunta actual, etc.

---

## Fase 6: Capa de Aplicación - Servicio de Flujo de Conversación

### 6.1 Handler Principal de Mensajes
- [ ] Crear `Application/Common/Services/IWhatsAppMessageHandler.cs`
  - Método: `HandleIncomingMessageAsync()`
- [ ] Crear `Application/Common/Services/WhatsAppMessageHandler.cs`
  - Inyectar: IWhatsAppService, IWhatsAppConversationRepository, IMediator, IStudentRepository
  - Método `HandleIncomingMessageAsync()`:
    - Determinar estado actual de conversación
    - Según estado, procesar mensaje:
      - `Idle` → Verificar si hay evaluaciones pendientes
      - `AwaitingStart` → Esperar "INICIAR" o comando
      - `AwaitingRating` → Validar respuesta 1-5, llamar AnswerBaseQuestionCommand
      - `AwaitingText` → Llamar AnswerBaseQuestionCommand o AnswerCustomQuestionCommand
    - Llamar a `GetNextEvaluationStepQuery` para obtener siguiente pregunta
    - Enviar respuesta al usuario
    - Actualizar estado de conversación

### 6.2 Lógica de Comandos
- [ ] Implementar manejo de comando `INICIAR`
  - Buscar evaluaciones pendientes del estudiante
  - Iniciar la primera (o mostrar lista si son varias)
  - Llamar a GetNextEvaluationStepQuery para obtener bienvenida + primera pregunta
- [ ] Implementar manejo de comando `CANCELAR`
  - Pausar conversación actual
  - Guardar estado para retomar después
- [ ] Implementar manejo de comando `AYUDA`
  - Enviar instrucciones de uso
- [ ] Implementar manejo de comando `SIGUIENTE`
  - Si hay más evaluaciones, iniciar la siguiente
  - Si no hay, informar que no hay pendientes

### 6.3 Validaciones de Respuestas
- [ ] Implementar validación de respuestas Rating (1-5)
  - Aceptar números y palabras clave
  - Mensaje de error si inválido
- [ ] Implementar validación de respuestas de texto
  - Mínimo de caracteres (ej: 10)
  - Máximo de caracteres (ej: 1000)

### 6.4 Integración con Flujo Existente
- [ ] Usar `GetNextEvaluationStepQuery` para determinar siguiente paso
- [ ] Usar `AnswerBaseQuestionCommand` para registrar respuestas base
- [ ] Usar `AnswerCustomQuestionCommand` para registrar respuestas custom
- [ ] Manejar tiempos de espera de IA (custom questions)
- [ ] Manejar errores de IA gracefully (continuar flujo)

---

## Fase 7: Capa de WebAPI - Controller

### 7.1 Webhook Controller
- [ ] Crear `WebAPI/Controllers/WhatsAppController.cs`
- [ ] Implementar `GET /api/whatsapp/webhook` (verificación de Meta)
  - Validar `hub.mode` == "subscribe"
  - Validar `hub.verify_token` coincide con configuración
  - Retornar `hub.challenge`
- [ ] Implementar `POST /api/whatsapp/webhook` (mensajes entrantes)
  - Parsear `WebhookPayload`
  - Identificar tipo de evento (mensaje o status)
  - Si es mensaje: encolar `ProcessIncomingMessageCommand`
  - Si es status: actualizar estado del mensaje en BD
  - Retornar 200 OK inmediatamente (Meta espera respuesta rápida)

### 7.2 Endpoints Administrativos
- [ ] Implementar `POST /api/whatsapp/send-reminder/{studentId}`
  - Enviar recordatorio a un estudiante específico
- [ ] Implementar `POST /api/whatsapp/send-bulk-reminders`
  - Enviar recordatorios masivos
  - Body: filtros (cutId, shiftId, etc.)
- [ ] Implementar `POST /api/whatsapp/notify-cut-closed/{cutId}`
  - Notificar cierre de corte a estudiantes afectados
- [ ] Implementar `GET /api/whatsapp/conversation/{phoneNumber}`
  - Ver estado de conversación (debug)
- [ ] Implementar `GET /api/whatsapp/messages/{studentId}`
  - Ver historial de mensajes de un estudiante

---

## Fase 8: Inyección de Dependencias

### 8.1 Actualizar DependencyInjection.cs
- [ ] Registrar repositorios de WhatsApp
- [ ] Registrar `MetaWhatsAppService` con HttpClient configurado
- [ ] Registrar `WhatsAppMessageHandler`
- [ ] Configurar Hangfire services
- [ ] Configurar `WhatsAppOptions` desde configuración

### 8.2 Actualizar Program.cs
- [ ] Agregar middleware de Hangfire Dashboard
- [ ] Configurar jobs recurrentes:
  - ConversationCleanupJob (cada hora)
  - BulkReminderJob (según horario definido)

---

## Fase 9: Testing

### 9.1 Tests Unitarios
- [ ] Tests para `WhatsAppMessage` (creación, cambios de estado)
- [ ] Tests para `WhatsAppConversation` (creación, transiciones de estado)
- [ ] Tests para `WhatsAppMessageHandler` (flujo de conversación)
- [ ] Tests para validación de respuestas (Rating, Texto)
- [ ] Tests para normalización de números de teléfono

### 9.2 Tests de Integración
- [ ] Test de webhook verification (GET)
- [ ] Test de webhook message (POST)
- [ ] Test de envío de mensaje de texto
- [ ] Test de envío de template
- [ ] Test de flujo completo de evaluación

### 9.3 Pruebas Manuales
- [ ] Configurar webhook con ngrok para desarrollo local
- [ ] Probar verificación de webhook con Meta
- [ ] Probar envío de mensaje de prueba
- [ ] Probar flujo completo de evaluación con teléfono real
- [ ] Probar manejo de errores y reintentos
- [ ] Probar envío masivo con pocos usuarios

---

## Fase 10: Documentación

### 10.1 Documentación Técnica
- [ ] Documentar estructura de tablas de WhatsApp
- [ ] Documentar flujo de estados de conversación
- [ ] Documentar manejo de errores
- [ ] Documentar configuración de Meta Business Manager

### 10.2 Documentación de API
- [ ] Agregar endpoints de WhatsApp a Postman collection
- [ ] Documentar formato de webhook payload
- [ ] Documentar respuestas de error

### 10.3 Guía de Operaciones
- [ ] Documentar cómo ver logs de Hangfire
- [ ] Documentar cómo reintentar mensajes fallidos
- [ ] Documentar cómo enviar recordatorios masivos
- [ ] Documentar monitoreo de rate limits

---

## Fase 11: Despliegue

### 11.1 Preparación
- [ ] Agregar variables de entorno en Railway:
  - `WhatsApp__PhoneNumberId`
  - `WhatsApp__BusinessAccountId`
  - `WhatsApp__AccessToken`
  - `WhatsApp__WebhookVerifyToken`
- [ ] Verificar que las migraciones se apliquen automáticamente

### 11.2 Configuración de Webhook en Meta
- [ ] Obtener URL pública del servidor (Railway)
- [ ] Configurar webhook URL en Meta Business Manager
- [ ] Verificar webhook con Meta
- [ ] Suscribirse a eventos: `messages`, `message_status`

### 11.3 Verificación Post-Deploy
- [ ] Verificar que el webhook responde correctamente
- [ ] Verificar que Hangfire Dashboard funciona
- [ ] Enviar mensaje de prueba
- [ ] Verificar logs de mensajes en BD

---

## Fase 12: Monitoreo y Mantenimiento

### 12.1 Monitoreo
- [ ] Configurar alertas para errores de envío
- [ ] Monitorear rate limits de Meta
- [ ] Monitorear cola de Hangfire
- [ ] Monitorear tiempos de respuesta de OpenAI

### 12.2 Mantenimiento
- [ ] Limpiar mensajes antiguos (>90 días)
- [ ] Renovar Access Token de Meta (si expira)
- [ ] Revisar logs de errores periódicamente
- [ ] Actualizar templates si es necesario

---

## Estimación de Tiempo

| Fase | Tiempo Estimado |
|------|-----------------|
| Fase 0: Preparación | 0.5 días |
| Fase 1: Dominio | 1 día |
| Fase 2: Persistencia | 1 día |
| Fase 3: Servicio WhatsApp | 1.5 días |
| Fase 4: Hangfire | 1 día |
| Fase 5: Commands/Queries | 1.5 días |
| Fase 6: Flujo de Conversación | 2 días |
| Fase 7: Controller | 0.5 días |
| Fase 8: DI | 0.5 días |
| Fase 9: Testing | 2 días |
| Fase 10: Documentación | 1 día |
| Fase 11: Despliegue | 0.5 días |
| **TOTAL** | **~13 días laborales** |

---

## Riesgos y Mitigaciones

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|--------------|---------|------------|
| Templates rechazados por Meta | Media | Alto | Crear templates simples, seguir guías de Meta |
| Rate limits excedidos | Baja | Medio | Implementar cola y throttling |
| OpenAI lento o caído | Media | Medio | Timeout + fallback (continuar sin custom question) |
| Números de teléfono inválidos | Media | Bajo | Validación previa, log de errores |
| Webhook no recibe mensajes | Baja | Alto | Verificar configuración, logs detallados |

---

## Checklist Pre-Lanzamiento

- [ ] Cuenta de Meta Business verificada
- [ ] Templates aprobados por Meta
- [ ] Webhook verificado y funcionando
- [ ] Variables de entorno configuradas en producción
- [ ] Hangfire funcionando correctamente
- [ ] Tests pasando
- [ ] Al menos 5 pruebas manuales exitosas
- [ ] Documentación completa
- [ ] Plan de rollback definido

---

## Notas Adicionales

### Formato de Números de Teléfono
- Meta requiere formato internacional sin `+`: `573001234567`
- Si el número no tiene `57`, se agrega automáticamente
- Validar que el número tenga 10 dígitos (sin código) o 12 (con código)

### Ventana de 24 Horas
- Después de que el usuario responde, hay 24 horas para enviar mensajes de texto libre
- Si pasan más de 24 horas sin respuesta, solo se pueden enviar templates
- Cada respuesta del usuario reinicia la ventana

### Límites de Meta (Tier 3 - Verificado)
- 10,000 conversaciones iniciadas por negocio por día
- ~80 mensajes por segundo (recomendado: 50 para margen de seguridad)
- 9,000 estudiantes = ~3 minutos de envío masivo

### Costos Aproximados
- Conversación Utility (recordatorio): ~$0.004 USD
- Conversación Service (respuestas): Gratis (primeras 1,000/mes)
- 9,000 estudiantes × $0.004 = ~$36 USD/mes (máximo)
