# API: Activación Masiva de Cortes de Módulo

## Descripción General

Este endpoint permite activar un corte completo para todas las materias de un módulo en una sola llamada, generando automáticamente los horarios y sesiones de evaluación para todos los estudiantes inscritos en una jornada específica.

## Problema que Resuelve

**Antes (flujo manual y lento):**
```
Para cada materia del módulo:
  1. POST /api/shift-schedules (Materia 1, Corte 1, Jornada Diurna)
     → Genera sesiones para estudiantes de Materia 1
  2. POST /api/shift-schedules (Materia 2, Corte 1, Jornada Diurna)
     → Genera sesiones para estudiantes de Materia 2
  ... repetir para cada jornada
```

**Ahora (una sola llamada):**
```
POST /api/Modules/{moduleId}/activate-cut
  → Activa ambos cortes
  → Crea ambos horarios
  → Genera TODAS las sesiones de evaluación
```

---

## Endpoint

```
POST /api/Modules/{moduleId}/activate-cut
```

### Parámetros de Ruta

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `moduleId` | GUID | ID del módulo a activar |

### Request Body

```json
{
  "cutNumber": 1,
  "shiftId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "scheduledDate": "2024-12-15",
  "schedules": [
    {
      "subjectOrder": 1,
      "classStartTime": "08:00",
      "classEndTime": "10:00",
      "evaluationSendMinutesBefore": 10
    },
    {
      "subjectOrder": 2,
      "classStartTime": "10:15",
      "classEndTime": "12:15",
      "evaluationSendMinutesBefore": 10
    }
  ]
}
```

### Campos del Request

| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| `cutNumber` | int | Sí | Número de corte a activar (1, 2 o 3) |
| `shiftId` | GUID | Sí | ID de la jornada (Diurno, Nocturno, etc.) |
| `scheduledDate` | DateOnly | Sí | Fecha programada para las evaluaciones |
| `schedules` | Array | Sí | Lista de horarios para cada materia (debe ser exactamente 2) |

### Campos de cada Schedule

| Campo | Tipo | Requerido | Descripción |
|-------|------|-----------|-------------|
| `subjectOrder` | int | Sí | Orden de la materia en el módulo (1 o 2) |
| `classStartTime` | TimeOnly | Sí | Hora de inicio de clase (formato HH:mm, hora local Bogotá) |
| `classEndTime` | TimeOnly | Sí | Hora de fin de clase (formato HH:mm, hora local Bogotá) |
| `evaluationSendMinutesBefore` | int | No | Minutos antes de la clase para habilitar evaluación (5-10, default: 10) |

---

## Response

### Éxito (200 OK)

```json
{
  "moduleId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "cutNumber": 1,
  "shiftId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
  "scheduledDate": "2024-12-15",
  "activatedCuts": [
    {
      "cutId": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
      "moduleSubjectId": "6fa85f64-5717-4562-b3fc-2c963f66afa9",
      "subjectOrder": 1,
      "subjectName": "Derecho Constitucional"
    },
    {
      "cutId": "7fa85f64-5717-4562-b3fc-2c963f66afaa",
      "moduleSubjectId": "8fa85f64-5717-4562-b3fc-2c963f66afab",
      "subjectOrder": 2,
      "subjectName": "Derecho Civil"
    }
  ],
  "createdSchedules": [
    {
      "scheduleId": "9fa85f64-5717-4562-b3fc-2c963f66afac",
      "subjectOrder": 1,
      "classStartTime": "08:00:00",
      "classEndTime": "10:00:00",
      "sessionsCreated": 75
    },
    {
      "scheduleId": "afa85f64-5717-4562-b3fc-2c963f66afad",
      "subjectOrder": 2,
      "classStartTime": "10:15:00",
      "classEndTime": "12:15:00",
      "sessionsCreated": 75
    }
  ],
  "totalSessionsCreated": 150
}
```

### Campos de la Response

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `moduleId` | GUID | ID del módulo procesado |
| `cutNumber` | int | Número de corte activado |
| `shiftId` | GUID | ID de la jornada |
| `scheduledDate` | DateOnly | Fecha programada |
| `activatedCuts` | Array | Lista de cortes activados |
| `createdSchedules` | Array | Lista de horarios creados |
| `totalSessionsCreated` | int | Total de sesiones de evaluación generadas |

---

## Errores Comunes

### 404 Not Found - Módulo no encontrado

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "El módulo especificado no fue encontrado."
}
```

### 404 Not Found - Jornada no encontrada

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "La jornada especificada no fue encontrada."
}
```

### 400 Bad Request - Validación fallida

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": {
    "CutNumber": ["El número de corte debe estar entre 1 y 3."],
    "Schedules": ["Debe proporcionar exactamente 2 horarios, uno para cada materia del módulo."]
  }
}
```

### 400 Bad Request - Corte ya cerrado

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "El corte 1 de la materia Derecho Constitucional ya fue cerrado y no puede reactivarse."
}
```

### 400 Bad Request - Horarios solapados

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Los horarios se solapan: Materia 1 termina a las 10:30 pero Materia 2 empieza a las 10:15"
}
```

### 404 Not Found - Sin profesor asignado

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "No hay profesor asignado para la materia Derecho Constitucional"
}
```

---

## Validaciones

### Validaciones del Request

| Campo | Validación |
|-------|------------|
| `cutNumber` | Debe ser 1, 2 o 3 |
| `shiftId` | Debe ser un GUID válido y no vacío |
| `scheduledDate` | No puede ser una fecha pasada |
| `schedules` | Debe contener exactamente 2 elementos |
| `schedules[].subjectOrder` | Debe ser 1 o 2, valores únicos |
| `schedules[].classStartTime` | Requerido |
| `schedules[].classEndTime` | Debe ser posterior a `classStartTime` |
| `schedules[].evaluationSendMinutesBefore` | Debe estar entre 5 y 10 |

### Validaciones de Negocio

- El módulo debe existir
- La jornada debe existir
- El módulo debe tener al menos una materia asignada
- Los cortes no pueden estar en estado `CLOSED`
- Debe haber un profesor asignado a cada materia
- Los horarios de las materias no pueden solaparse

---

## Comportamiento

### Creación Automática de Cortes

Si los cortes no existen para las materias del módulo, se crean automáticamente con estado `PENDING` y luego se activan.

### Actualización de Horarios Existentes

Si ya existe un horario (ShiftSchedule) para la misma jornada, materia y fecha, se actualiza en lugar de crear uno nuevo.

### Sesiones de Evaluación

- Se crean sesiones para todos los estudiantes inscritos en cada materia que pertenezcan a la jornada especificada
- Si ya existe una sesión para un estudiante y corte, solo se actualiza el horario programado
- La ventana de evaluación se calcula como:
  - **Inicio**: `classStartTime - evaluationSendMinutesBefore`
  - **Fin**: `classEndTime`

---

## Ejemplos de Uso

### Ejemplo 1: Activar Corte 1 para Jornada Diurna

```bash
curl -X POST "https://api.ejemplo.com/api/Modules/3fa85f64-5717-4562-b3fc-2c963f66afa6/activate-cut" \
  -H "Content-Type: application/json" \
  -d '{
    "cutNumber": 1,
    "shiftId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "scheduledDate": "2024-12-15",
    "schedules": [
      {
        "subjectOrder": 1,
        "classStartTime": "08:00",
        "classEndTime": "10:00",
        "evaluationSendMinutesBefore": 10
      },
      {
        "subjectOrder": 2,
        "classStartTime": "10:15",
        "classEndTime": "12:15",
        "evaluationSendMinutesBefore": 10
      }
    ]
  }'
```

### Ejemplo 2: Activar Corte 2 para Jornada Nocturna

```bash
curl -X POST "https://api.ejemplo.com/api/Modules/3fa85f64-5717-4562-b3fc-2c963f66afa6/activate-cut" \
  -H "Content-Type: application/json" \
  -d '{
    "cutNumber": 2,
    "shiftId": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
    "scheduledDate": "2024-12-20",
    "schedules": [
      {
        "subjectOrder": 1,
        "classStartTime": "18:00",
        "classEndTime": "20:00",
        "evaluationSendMinutesBefore": 5
      },
      {
        "subjectOrder": 2,
        "classStartTime": "20:15",
        "classEndTime": "22:00",
        "evaluationSendMinutesBefore": 5
      }
    ]
  }'
```

---

## Flujo de Ejecución Interno

```
1. Validar request (FluentValidation)
   │
2. Verificar que el módulo existe
   │
3. Verificar que la jornada existe
   │
4. Obtener las 2 materias del módulo (ModuleSubjects)
   │
5. Validar que hay un schedule para cada materia
   │
6. Validar que los horarios no se solapan
   │
7. Para cada materia:
   │
   ├─ 7.1 Buscar o crear el corte (Cut)
   │      - Si no existe → Crear con estado PENDING
   │      - Si existe y está PENDING → OK
   │      - Si existe y está ACTIVE → OK (ya activado)
   │      - Si existe y está CLOSED → Error
   │
   ├─ 7.2 Activar el corte (cambiar a ACTIVE)
   │
   ├─ 7.3 Crear/Actualizar ShiftSchedule
   │      - Convertir horarios a UTC
   │      - Verificar no duplicados
   │
   └─ 7.4 Generar EvaluationSessions
          - Obtener estudiantes inscritos en materia + jornada
          - Obtener profesor asignado
          - Calcular ventana de evaluación
          - Crear sesión para cada estudiante
   │
8. Guardar todo en una transacción
   │
9. Retornar resumen con estadísticas
```

---

## Consideraciones de Rendimiento

- El endpoint procesa todas las operaciones en una sola transacción de base de datos
- Para módulos con muchos estudiantes (>500), el tiempo de respuesta puede ser de varios segundos
- Se recomienda usar en horarios de baja carga o implementar un sistema de colas para volúmenes muy altos

---

## Zona Horaria

- Los horarios (`classStartTime`, `classEndTime`) se reciben en **hora local de Bogotá** (America/Bogota, UTC-5)
- Internamente se convierten y almacenan en UTC
- Las sesiones de evaluación se programan considerando la zona horaria correcta

---

## Changelog

| Versión | Fecha | Descripción |
|---------|-------|-------------|
| 1.0.0 | 2024-12-11 | Implementación inicial del endpoint |
