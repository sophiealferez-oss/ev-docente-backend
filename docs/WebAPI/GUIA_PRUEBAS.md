# Guía de Pruebas - Sistema de Evaluación Docente Automatizado

## 📋 Tabla de Contenidos
1. [Requisitos Previos](#requisitos-previos)
2. [Configuración Inicial](#configuración-inicial)
3. [Pruebas del Backend](#pruebas-del-backend)
4. [Pruebas del Frontend](#pruebas-del-frontend)
5. [Flujo Completo de Evaluación](#flujo-completo-de-evaluación)
6. [Endpoints de Administración](#endpoints-de-administración)
7. [Solución de Problemas](#solución-de-problemas)

---

## 🔧 Requisitos Previos

### Software Necesario
- **.NET 8.0 SDK** - [Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0)
- **PostgreSQL** - Versión 12 o superior
- **Node.js** - Versión 18 o superior
- **npm** o **yarn**

### Verificar Instalación
```bash
# Verificar .NET
dotnet --version

# Verificar Node.js
node --version

# Verificar npm
npm --version

# Verificar PostgreSQL
psql --version
```

---

## ⚙️ Configuración Inicial

### 1. Configurar Base de Datos

#### 1.1. Crear Base de Datos
```bash
# Conectar a PostgreSQL
psql -U postgres

# Crear base de datos
CREATE DATABASE evaluacion_docente;

# Salir
\q
```

#### 1.2. Configurar Connection String
Editar `WebAPI/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=evaluacion_docente;Username=postgres;Password=tu_password"
  }
}
```

#### 1.3. Aplicar Migraciones
```bash
# Desde la raíz del proyecto
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

Esto creará todas las tablas necesarias:
- `shifts` (Jornadas)
- `program_types`, `programs`, `periods`, `modules`, `subjects`, `cuts`
- `students`, `professors`, `professor_subjects`
- `evaluation_sessions` (con `scheduled_date_time`)
- `shift_schedules` (nueva tabla para horarios)
- `base_questions`, `base_question_answers`
- `custom_questions`, `custom_question_answers`
- Y más...

#### 1.4. Verificar Datos de Prueba
El `DataSeeder` carga automáticamente:
- 3 Jornadas (Diurna, Nocturna, Fines de semana)
- 28 Programas
- Estudiantes y Profesores de prueba
- 22 Preguntas base (7 por corte 1, 7 por corte 2, 8 por corte 3)

---

## 🚀 Pruebas del Backend

### 2. Iniciar el Backend

```bash
# Desde la raíz del proyecto
dotnet run --project WebAPI
```

El servidor debería iniciar en `http://localhost:5000` o `https://localhost:5001`

### 3. Probar Endpoints de Horarios (Shift Schedules)

#### 3.1. Crear Horario para una Jornada
```bash
POST http://localhost:5000/api/shift-schedules
Content-Type: application/json

{
  "shiftId": "f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e",
  "subjectOrder": 1,
  "classStartTime": "08:00:00",
  "classEndTime": "10:00:00",
  "evaluationSendMinutesBefore": 30
}
```

**Respuesta esperada:**
- Status: 201 Created
- Body: GUID del horario creado

#### 3.2. Listar Todos los Horarios
```bash
GET http://localhost:5000/api/shift-schedules?Page=1&PageSize=100
```

**Respuesta esperada:**
```json
{
  "items": [
    {
      "id": "...",
      "shiftId": "...",
      "shiftName": "Diurna",
      "subjectOrder": 1,
      "classStartTime": "08:00:00",
      "classEndTime": "10:00:00",
      "evaluationSendMinutesBefore": 30,
      "createdAt": "2024-..."
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 100,
  "totalPages": 1
}
```

#### 3.3. Actualizar Horario
```bash
PUT http://localhost:5000/api/shift-schedules/{id}
Content-Type: application/json

{
  "subjectOrder": 1,
  "classStartTime": "09:00:00",
  "classEndTime": "11:00:00",
  "evaluationSendMinutesBefore": 45
}
```

**Respuesta esperada:**
- Status: 204 No Content

### 4. Probar Endpoints de Evaluaciones

#### 4.1. Crear Sesión de Evaluación (Se programa automáticamente)
```bash
POST http://localhost:5000/api/evaluation-sessions
Content-Type: application/json

{
  "studentId": "guid-del-estudiante",
  "programId": "guid-del-programa",
  "periodId": "guid-del-periodo",
  "moduleId": "guid-del-modulo",
  "subjectId": "guid-de-la-materia",
  "cutId": "guid-del-corte",
  "professorId": "guid-del-profesor"
}
```

**Respuesta esperada:**
- Status: 201 Created
- Body: GUID de la sesión creada
- **IMPORTANTE:** La sesión se programa automáticamente según los horarios configurados

#### 4.2. Verificar Disponibilidad de Evaluación
```bash
GET http://localhost:5000/api/evaluations/check-availability/{studentId}/{cutId}
```

**Respuestas posibles:**
- **Disponible:**
```json
{
  "isAvailable": true,
  "scheduledDateTime": "2024-01-15T08:00:00Z",
  "message": "La evaluación está disponible."
}
```

- **No disponible (aún no es fecha):**
```json
{
  "isAvailable": false,
  "scheduledDateTime": "2024-01-20T08:00:00Z",
  "message": "Aún no es fecha para la evaluación."
}
```

- **No programada:**
```json
{
  "isAvailable": false,
  "scheduledDateTime": null,
  "message": "No se encontró una sesión de evaluación programada para este estudiante y corte."
}
```

#### 4.3. Obtener Estado Actual del Estudiante
```bash
GET http://localhost:5000/api/evaluations/current-status/{studentId}
```

**Respuesta esperada:**
```json
{
  "currentSessionId": "guid-de-la-sesion",
  "currentCutNumber": 1,
  "currentSubjectName": "Matemáticas",
  "nextEvaluationDateTime": "2024-01-15T08:00:00Z",
  "status": "OPEN",
  "message": "Sesión de evaluación activa encontrada."
}
```

#### 4.4. Obtener Siguiente Paso de Evaluación
```bash
GET http://localhost:5000/api/evaluations/next-step?StudentId={studentId}&EvaluationSessionId={sessionId}
```

**Respuestas posibles:**

**Primera vez (Mensaje de bienvenida + Primera pregunta):**
```json
{
  "status": "InProgress",
  "questionType": "Base",
  "questionId": "guid-de-la-pregunta",
  "questionStatement": "Bienvenido...\n\n¿Cómo percibe el inicio de la clase en este módulo?\n\nMuy negativo\nPoco favorable\nNeutral\nFavorable\nMuy positivo",
  "inputType": "score"
}
```

**Pregunta base con opciones:**
```json
{
  "status": "InProgress",
  "questionType": "Base",
  "questionId": "guid",
  "questionStatement": "¿El profesor explicó claramente...?\n\nTotalmente en desacuerdo\nEn desacuerdo\n...",
  "inputType": "score"
}
```

**Pregunta custom (después de calificación baja):**
```json
{
  "status": "InProgress",
  "questionType": "Custom",
  "questionId": "guid",
  "questionStatement": "¿Qué contenidos te parecieron poco relevantes?",
  "inputType": "text"
}
```

**Evaluación completada:**
```json
{
  "status": "Completed",
  "questionType": null,
  "questionId": null,
  "questionStatement": null,
  "inputType": null
}
```

#### 4.5. Responder Pregunta Base
```bash
POST http://localhost:5000/api/evaluations/answer-base-question
Content-Type: application/json

{
  "evaluationSessionId": "guid-de-la-sesion",
  "baseQuestionId": "guid-de-la-pregunta",
  "score": 3,
  "studentAnswer": null
}
```

**Para preguntas de texto (sugerencias):**
```json
{
  "evaluationSessionId": "guid",
  "baseQuestionId": "guid",
  "score": null,
  "studentAnswer": "El profesor debería explicar más ejemplos"
}
```

**Respuesta esperada:**
- Status: 200 OK
- Si `score <= 2`, se genera automáticamente una pregunta custom

#### 4.6. Responder Pregunta Custom
```bash
POST http://localhost:5000/api/evaluations/answer-custom-question
Content-Type: application/json

{
  "evaluationSessionId": "guid",
  "customQuestionId": "guid",
  "studentAnswer": "Los contenidos de álgebra no me parecen relevantes porque..."
}
```

**Respuestas posibles:**
- **Justificación aceptada:** Status 200 OK
- **Justificación insuficiente:** Status 400 Bad Request con mensaje de error

---

## 🎨 Pruebas del Frontend

### 5. Iniciar el Frontend

```bash
# Desde la carpeta frontend
cd frontend
npm install  # Solo la primera vez
npm run dev
```

El frontend debería iniciar en `http://localhost:5173`

### 6. Flujo de Prueba en el Frontend

#### 6.1. Configurar Horarios
1. Ir a **"Horarios"** en el menú
2. Click en **"Crear Nuevo Horario"**
3. Llenar el formulario:
   - **Turno:** Seleccionar (ej: Diurna)
   - **Orden de Materia:** 1 (primera materia del día)
   - **Hora de Inicio:** 08:00
   - **Hora de Fin:** 10:00
   - **Minutos antes para enviar:** 30
4. Click en **"Crear"**
5. Repetir para todas las materias y turnos necesarios

#### 6.2. Crear Sesión de Evaluación
1. Ir a **"Sesiones"** en el menú
2. Click en **"Crear Nueva Sesión"**
3. Llenar el formulario:
   - Seleccionar Estudiante
   - Seleccionar Programa
   - Seleccionar Periodo
   - Seleccionar Módulo
   - Seleccionar Materia
   - Seleccionar Corte
   - Seleccionar Profesor
4. Click en **"Crear Sesión"**
5. **IMPORTANTE:** La sesión se programa automáticamente según los horarios configurados

#### 6.3. Iniciar Evaluación
1. En la lista de sesiones, encontrar la sesión creada
2. Verificar que aparezca la **"Fecha Programada"**
3. Click en **"Evaluar"**

#### 6.4. Completar Evaluación
1. **Mensaje de Bienvenida:** Aparece automáticamente
2. **Primera Pregunta Base:**
   - Aparece la pregunta con las opciones numeradas (1 -> ..., 2 -> ..., etc.)
   - Seleccionar una opción (botones 1-5)
   - Click en **"Enviar Respuesta"**
3. **Si calificación <= 2:**
   - Aparece mensaje: "Analizando tu respuesta... La IA está generando una pregunta personalizada"
   - Aparece pregunta custom
   - Escribir justificación detallada
   - Click en **"Enviar Justificación"**
4. **Siguiente Pregunta Base:**
   - Continuar respondiendo todas las preguntas
5. **Preguntas de Texto (Sugerencias):**
   - Aparecen al final de cada corte
   - Escribir sugerencias (opcional)
   - Click en **"Enviar Respuesta"**
6. **Evaluación Completada:**
   - Aparece mensaje: "✅ Has completado todas las preguntas de la evaluación"
   - Click en **"Volver a Sesiones"**

---

## 🔄 Flujo Completo de Evaluación

### 7. Escenario Completo de Prueba

#### Paso 1: Configurar Horarios
```bash
# Crear horario para Jornada Diurna, Materia 1
POST /api/shift-schedules
{
  "shiftId": "f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e",
  "subjectOrder": 1,
  "classStartTime": "08:00:00",
  "classEndTime": "10:00:00",
  "evaluationSendMinutesBefore": 30
}

# Crear horario para Jornada Diurna, Materia 2
POST /api/shift-schedules
{
  "shiftId": "f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e",
  "subjectOrder": 2,
  "classStartTime": "10:00:00",
  "classEndTime": "12:00:00",
  "evaluationSendMinutesBefore": 30
}
```

#### Paso 2: Crear Sesión de Evaluación
```bash
POST /api/evaluation-sessions
{
  "studentId": "guid-del-estudiante",
  "programId": "guid",
  "periodId": "guid",
  "moduleId": "guid",
  "subjectId": "guid",
  "cutId": "guid-del-corte-1",
  "professorId": "guid"
}
```

**Resultado:** La sesión se crea con `scheduledDateTime` calculado automáticamente:
- Si es Corte 1: Día 1 + 30 minutos antes de la clase (07:30)
- Si es Corte 2: Día 8 + 30 minutos antes de la clase (07:30)
- Si es Corte 3: Día 15 + 30 minutos antes de la clase (07:30)

#### Paso 3: Verificar Disponibilidad
```bash
GET /api/evaluations/check-availability/{studentId}/{cutId}
```

**Antes de la fecha programada:**
- `isAvailable: false`
- `message: "Aún no es fecha para la evaluación."`

**Después de la fecha programada:**
- `isAvailable: true`
- `message: "La evaluación está disponible."`

#### Paso 4: Completar Evaluación
1. Acceder a la evaluación desde el frontend
2. Responder todas las preguntas base (7 preguntas)
3. Si alguna calificación es <= 2, responder pregunta custom
4. Al finalizar, el sistema programa automáticamente el siguiente corte

#### Paso 5: Verificar Progresión Automática
Después de completar Corte 1:
- El sistema crea automáticamente la sesión para Corte 2
- Se programa según los horarios configurados
- El estudiante puede continuar con el siguiente corte

---

## 🛠️ Endpoints de Administración

### 8. Endpoints Adicionales

#### 8.1. Listar Evaluaciones Programadas
```bash
GET http://localhost:5000/api/evaluations/scheduled?fromDate=2024-01-01
```

**Respuesta:**
```json
[
  {
    "id": "...",
    "studentId": "...",
    "scheduledDateTime": "2024-01-15T08:00:00Z",
    "status": "OPEN",
    "cut": { "cutNumber": 1 },
    "subject": { "name": "Matemáticas" }
  }
]
```

#### 8.2. Progreso del Estudiante
```bash
GET http://localhost:5000/api/evaluations/student-progress/{studentId}
```

**Respuesta esperada:**
```json
{
  "studentId": "...",
  "completedCuts": [
    { "cutNumber": 1, "subjectName": "Matemáticas", "completedAt": "..." }
  ],
  "currentCut": { "cutNumber": 2, "subjectName": "Matemáticas" },
  "nextEvaluation": { "scheduledDateTime": "2024-01-22T08:00:00Z" }
}
```

#### 8.3. Cálculo de Fechas
```bash
GET http://localhost:5000/api/evaluations/schedule-calculation/{studentId}
```

**Respuesta esperada:**
```json
{
  "studentId": "...",
  "shiftName": "Diurna",
  "calculatedSchedules": [
    {
      "cutNumber": 1,
      "subjectOrder": 1,
      "scheduledDateTime": "2024-01-15T07:30:00Z",
      "classStartTime": "08:00:00"
    },
    {
      "cutNumber": 2,
      "subjectOrder": 1,
      "scheduledDateTime": "2024-01-22T07:30:00Z",
      "classStartTime": "08:00:00"
    }
  ]
}
```

---

## 🐛 Solución de Problemas

### 9. Problemas Comunes

#### 9.1. Error: "No se puede copiar Infrastructure.dll"
**Causa:** El servidor está ejecutándose
**Solución:**
```bash
# Detener el servidor (Ctrl+C)
# Luego compilar de nuevo
dotnet build
```

#### 9.2. Error: "Evaluation session not found"
**Causa:** La sesión no existe o el estudiante no coincide
**Solución:**
- Verificar que la sesión existe en la base de datos
- Verificar que el `studentId` en la URL coincide con el de la sesión

#### 9.3. Error: "Aún no es fecha para la evaluación"
**Causa:** La fecha programada es futura
**Solución:**
- Verificar `scheduledDateTime` en la base de datos
- Ajustar la fecha manualmente para pruebas:
```sql
UPDATE evaluation_sessions
SET scheduled_date_time = NOW() - INTERVAL '1 hour'
WHERE id = 'guid-de-la-sesion';
```

#### 9.4. No aparecen las opciones en las preguntas
**Causa:** No hay horarios configurados o el parseo falló
**Solución:**
- Verificar que existen horarios para la jornada del estudiante
- Revisar la consola del navegador para ver logs de parseo
- Verificar que `QuestionOptionsService` tiene las opciones definidas

#### 9.5. La evaluación no se programa automáticamente
**Causa:** No hay horarios configurados para la jornada del estudiante
**Solución:**
1. Verificar la jornada del estudiante:
```sql
SELECT s.id, s.document, sh.name as shift_name
FROM students s
JOIN shifts sh ON s.id_shift = sh.id
WHERE s.id = 'guid-del-estudiante';
```

2. Crear horarios para esa jornada usando el frontend o la API

#### 9.6. Error de migración
**Causa:** La base de datos tiene cambios sin migrar
**Solución:**
```bash
# Eliminar todas las migraciones y crear una nueva
dotnet ef migrations remove --project Infrastructure --startup-project WebAPI
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project WebAPI
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

---

## ✅ Checklist de Pruebas

### Backend
- [ ] Base de datos creada y migraciones aplicadas
- [ ] Servidor backend iniciado correctamente
- [ ] Endpoint de crear horario funciona
- [ ] Endpoint de listar horarios funciona
- [ ] Endpoint de actualizar horario funciona
- [ ] Endpoint de crear sesión programa automáticamente
- [ ] Endpoint de verificar disponibilidad funciona
- [ ] Endpoint de estado actual funciona
- [ ] Endpoint de siguiente paso devuelve bienvenida + pregunta
- [ ] Endpoint de responder pregunta base funciona
- [ ] Endpoint de responder pregunta custom funciona
- [ ] Preguntas custom se generan cuando score <= 2
- [ ] Evaluación se completa correctamente
- [ ] Siguiente corte se programa automáticamente

### Frontend
- [ ] Frontend inicia correctamente
- [ ] Página de horarios carga y muestra datos
- [ ] Crear horario funciona
- [ ] Editar horario funciona
- [ ] Página de sesiones muestra fecha programada
- [ ] Crear sesión funciona
- [ ] Página de evaluación carga correctamente
- [ ] Mensaje de bienvenida aparece
- [ ] Preguntas base muestran opciones numeradas (1 -> ..., 2 -> ..., etc.)
- [ ] Botones de opciones solo muestran números
- [ ] Responder pregunta funciona
- [ ] Preguntas custom aparecen después de calificación baja
- [ ] Justificaciones se validan correctamente
- [ ] Evaluación se completa y muestra mensaje final
- [ ] Diseño se ve como WhatsApp (fondo oscuro, burbujas azules/grises)

---

## 📝 Notas Importantes

1. **Programación Automática:** Las sesiones se programan automáticamente al crearlas, basándose en:
   - La jornada del estudiante
   - Los horarios configurados para esa jornada
   - El número de corte (día 1, 8, o 15)
   - Los minutos antes de la clase configurados

2. **Validación de Acceso:** Solo se puede acceder a la evaluación cuando:
   - `scheduledDateTime` está configurado
   - `DateTime.UtcNow >= scheduledDateTime`

3. **Prevención de Duplicados:** El sistema verifica que no exista otra sesión con la misma combinación de:
   - Estudiante + Programa + Periodo + Módulo + Materia + Corte

4. **Flujo Académico Automático:** Al completar un corte:
   - Si hay siguiente corte (1→2, 2→3): Se programa el siguiente corte
   - Si se completó corte 3: Se programa siguiente materia
   - Si se completó última materia: Se programa siguiente módulo

5. **Background Service:** El `EvaluationSchedulerService` corre cada 5 minutos verificando sesiones programadas (actualmente solo registra logs, la validación real se hace en los endpoints)

---

## 🎯 Próximos Pasos para Integración WhatsApp

El backend está completamente funcional y listo para integración con WhatsApp. Los endpoints de acceso (`check-availability`, `current-status`, `next-step`) funcionan exactamente como funcionarían en WhatsApp:

1. **Verificar disponibilidad:** Antes de enviar mensaje
2. **Obtener siguiente paso:** Para mostrar pregunta
3. **Responder:** Para procesar respuesta
4. **Validar acceso:** Control por fechas programadas

Todo el flujo está automatizado y listo para que terceros implementen la integración con WhatsApp usando estos endpoints.

---

## 📞 Soporte

Si encuentras problemas:
1. Revisar logs del backend en la consola
2. Revisar logs del frontend en la consola del navegador (F12)
3. Verificar que todas las migraciones están aplicadas
4. Verificar que los horarios están configurados correctamente
5. Verificar que las fechas programadas son correctas en la base de datos

