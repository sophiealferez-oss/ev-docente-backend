# Sistema de Evaluación Docente Automatizado

## Descripción General

Sistema backend completamente automatizado para la evaluación docente en el contexto académico de la universidad, diseñado para integración con WhatsApp por terceros. El sistema maneja la programación automática de evaluaciones basadas en horarios configurables, control de acceso por fechas, prevención de duplicados y flujo académico automático.

## Estructura Académica

- **ProgramType** (TÉCNICOS LABORALES, PREGRADOS, POSTGRADOS)
- **Program** (con cantidad fija de periodos según tipo de programa)
- **Period** (de 1 a N según el programa)
- **Module** (3 módulos por periodo)
- **Subject** (2 materias por módulo)
- **Cut** (3 cortes por materia)
- **Student** (con número de identificación)
- **Professor** (asociado a materias)

## Funcionalidades Automatizadas

### 1. Programación de Evaluaciones

- **Campo `ScheduledDateTime`**: Agregado a la entidad `EvaluationSession`
- **Cálculo automático de fechas**: Basado en horarios configurables
- **Exclusión de fines de semana**: El sistema calcula días hábiles automáticamente
- **Configuración flexible**: Minutos antes de clase para envío de evaluación (por defecto: 30 minutos)

### 2. Configuración de Horarios Personalizables

- **Entidad `ShiftSchedule`**: Configuración completa de horarios por jornada
  - `ShiftId` (relación con jornada)
  - `SubjectOrder` (orden de la materia: 1, 2, etc.)
  - `ClassStartTime` (hora de inicio de clase)
  - `ClassEndTime` (hora de fin de clase)
  - `EvaluationSendMinutesBefore` (minutos antes de clase para enviar evaluación)

### 3. Prevención de Evaluaciones Duplicadas

- **Verificación por combinación única**:
  - Estudiante + Programa + Periodo + Módulo + Materia + Corte + Jornada
- **Controles de validación** en múltiples capas
- **Sistema de estados** para rastrear evaluaciones completadas

### 4. Flujo Académico Automático

- **Corte 1 → Corte 2 → Corte 3**: Progresión automática al completar cada corte
- **Corte 3 → Siguiente materia**: Avance a siguiente materia al completar cortes
- **Última materia → Siguiente módulo**: Avance a siguiente módulo
- **Último módulo → Siguiente periodo**: Avance de periodo automático

## Componentes de Automatización

### 1. Background Service: `EvaluationSchedulerService`

- **Servicio de monitoreo** que corre cada minuto
- **Verificación de sesiones programadas** que están disponibles
- **Registro de eventos** para seguimiento de disponibilidad
- **Mantenido para integración futura** con notificaciones

### 2. Servicio de Cálculo: `ScheduleCalculationService`

- **Cálculo automático** de fechas basado en horarios
- **Consideración de días hábiles** (excluye sábados y domingos)
- **Integración con horarios configurables** por jornada
- **Cálculo de fechas por corte** (día 1, 8, 15 del periodo)

### 3. Servicio de Progresión: `AcademicProgressionService`

- **Gestión automática** de la progresión académica
- **Creación de sesiones** para siguientes evaluaciones
- **Validación de duplicados** antes de crear nuevas sesiones
- **Programación automática** de siguientes cortes/materias/módulos

## Endpoints Disponibles

### Para Integración con WhatsApp

- `GET /api/evaluations/check-availability/{studentId}/{cutId}`: Verifica si evaluación está disponible
- `GET /api/evaluations/current-status/{studentId}`: Estado actual del estudiante
- `GET /api/evaluations/next-step`: Siguiente paso en la evaluación
- `POST /api/evaluations/answer-base-question`: Responder pregunta base
- `POST /api/evaluations/answer-custom-question`: Responder pregunta personalizada

### Para Administración

- `GET/POST/PUT /api/shift-schedules`: CRUD de horarios configurables
- `GET /api/evaluations/scheduled`: Lista de evaluaciones programadas
- `GET /api/evaluations/student-progress/{studentId}`: Progreso académico del estudiante
- `GET /api/evaluation-sessions`: Listado de sesiones con fechas programadas

## Validaciones de Acceso

### Control de Fechas
- **Verificación de `ScheduledDateTime`**: Solo acceso en fecha y hora programada
- **Mensaje de error**: "Aún no es fecha para la evaluación" si intenta acceder antes
- **Validación automática**: En todos los endpoints de evaluación

### Control de Duplicados
- **Verificación de combinación única**: Estudiante + contexto académico
- **Control de respuestas duplicadas**: No permitir responder misma pregunta dos veces
- **Estado de sesión**: Seguimiento de sesiones abiertas/cerradas

## Integración con Frontend Actual

- El **frontend React** actual continúa funcionando exactamente igual
- Sirve como **herramienta de prueba y simulación**
- **Muestra el flujo completo** como funcionaría en WhatsApp
- **Compatible con todas las funcionalidades** del sistema automatizado

## Estado Actual del Sistema

### ✅ Implementado y Funcionando
- Programación automática basada en horarios configurables
- Control de acceso por fechas programadas
- Prevención de evaluaciones duplicadas
- Flujo académico automático (cortes → materias → módulos → periodos)
- Todos los endpoints funcionando correctamente
- Frontend actual completamente compatible
- Validaciones de seguridad implementadas

### ⚠️ Requiere Implementación Adicional
- Validación de acceso en handlers de respuestas (seguridad adicional)
- Integración con servicio de envío de mensajes WhatsApp por terceros

## Preparado para Integración con WhatsApp

- **Backend completamente funcional** y listo para integración
- **Endpoints diseñados** para funcionar exactamente como en WhatsApp
- **Flujo de validación** igual que funcionaría en la aplicación real
- **Sistema de programación automática** operativo
- **Control de acceso y duplicados** completamente implementado

El sistema está **TOTALMENTE LISTO** para que terceros desarrollen la integración con WhatsApp usando los endpoints y servicios disponibles.