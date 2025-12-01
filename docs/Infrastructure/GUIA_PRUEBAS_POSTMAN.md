# Guía de Pruebas en Postman - Sistema de Evaluación Docente con IA

## 📋 Requisitos Previos

1. **Asegúrate de que la aplicación esté corriendo**

   - Puerto por defecto: `http://localhost:5000` (verifica en `appsettings.json`)

2. **Configura OpenAI en `appsettings.json`**

   ```json
   {
     "OpenAISettings": {
       "ApiKey": "tu-api-key-aqui",
       "Model": "gpt-4o-mini"
     }
   }
   ```

3. **Base de datos con datos de prueba**
   - Ejecuta las migraciones si no lo has hecho:
   ```bash
   dotnet ef database update --project Infrastructure --startup-project WebAPI
   ```

---

## 🚀 Paso a Paso para Probar el Flujo Completo

### **PASO 1: Obtener IDs necesarios de la base de datos**

Primero necesitamos obtener los IDs reales de las entidades. Puedes hacerlo consultando directamente la base de datos o usando los endpoints GET.

#### 1.1 Obtener una Sesión de Evaluación existente

**Request:**

```
GET http://localhost:5000/api/EvaluationSession
```

**Response:** Obtendrás una lista de sesiones. Copia el `id` de una sesión y el `studentId` asociado.

Ejemplo de respuesta:

```json
{
  "items": [
    {
      "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "studentId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "professorId": "c3d4e5f6-a7b8-9012-cdef-123456789012",
      ...
    }
  ]
}
```

**Guarda estos valores:**

- `evaluationSessionId`: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`
- `studentId`: `b2c3d4e5-f6a7-8901-bcde-f12345678901`

#### 1.2 Obtener una Pregunta Base

**Request:**

```
GET http://localhost:5000/api/BaseQuestions
```

**Response:** Copia el `id` de una pregunta base.

Ejemplo:

```json
{
  "items": [
    {
      "id": "d4e5f6a7-b8c9-0123-def4-567890123456",
      "statement": "¿El docente demuestra dominio y conocimiento de la materia que imparte?",
      ...
    }
  ]
}
```

**Guarda:**

- `baseQuestionId`: `d4e5f6a7-b8c9-0123-def4-567890123456`

---

### **PASO 2: Obtener el siguiente paso de evaluación**

Esto te mostrará qué pregunta debe responder el estudiante.

**Request:**

```
GET http://localhost:5000/api/evaluations/next-step?studentId={studentId}&evaluationSessionId={evaluationSessionId}
```

**Ejemplo:**

```
GET http://localhost:5000/api/evaluations/next-step?studentId=b2c3d4e5-f6a7-8901-bcde-f12345678901&evaluationSessionId=a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

**Response esperada:**

```json
{
  "status": "InProgress",
  "questionType": "Base",
  "questionId": "d4e5f6a7-b8c9-0123-def4-567890123456",
  "questionStatement": "¿El docente demuestra dominio y conocimiento de la materia que imparte?",
  "baseQuestionId": null
}
```

---

### **PASO 3: Responder una Pregunta Base con Score BAJO (< 3.6) para activar la IA**

Este es el paso clave. Al responder con un score bajo, la IA se activará automáticamente.

**Request:**

```
POST http://localhost:5000/api/evaluations/answer-base-question
Content-Type: application/json
```

**Body (JSON):**

```json
{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "baseQuestionId": "d4e5f6a7-b8c9-0123-def4-567890123456",
  "score": 2.5
}
```

**⚠️ Importante:**
- Asegúrate de que el header `Content-Type: application/json` esté presente
- Los GUIDs deben estar en formato string válido (con guiones)
- El score debe ser un número decimal entre 1 y 5, con máximo un decimal
- El JSON debe estar en el nivel raíz, NO anidado dentro de un objeto "command"

**Response esperada:**

```json
"a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

(El ID de la respuesta creada)

**⚠️ IMPORTANTE:**

- Usa un score **menor a 3.6** (por ejemplo: 1.0, 2.0, 2.5, 3.0, 3.5)
- Esto activará la IA automáticamente
- La IA generará una pregunta custom y la guardará en la base de datos

---

### **PASO 4: Verificar que se creó la Pregunta Custom**

Espera unos segundos (la IA puede tardar) y luego verifica:

**Request:**

```
GET http://localhost:5000/api/CustomQuestions
```

**Response:** Deberías ver una nueva pregunta custom creada por la IA.

Ejemplo:

```json
{
  "items": [
    {
      "id": "nuevo-id-generado",
      "statementCustom": "¿Podrías detallar qué aspectos específicos consideras que se podrían mejorar?",
      "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "baseQuestionAnswerId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      ...
    }
  ]
}
```

---

### **PASO 5: Verificar que se guardaron los Logs de IA**

Consulta la base de datos directamente o crea un endpoint para ver los logs:

**SQL Query (en tu base de datos PostgreSQL):**

```sql
SELECT
    "Id",
    "EvaluationSessionId",
    "CustomQuestionId",
    "Timestamp",
    "TaskType",
    "ModelUsed",
    "InputTokens",
    "OutputTokens",
    "CacheReadTokens",
    "CacheWriteTokens",
    "TotalTokens"
FROM "AiUsageLogs"
ORDER BY "Timestamp" DESC
LIMIT 10;
```

**Deberías ver:**

- `TaskType`: "ScoreAnalysis"
- `InputTokens`: número de tokens de entrada (input/prompt)
- `OutputTokens`: número de tokens de salida (completion/output)
- `CacheReadTokens`: número de tokens leídos del cache (si aplica)
- `CacheWriteTokens`: número de tokens escritos al cache (si aplica)
- `TotalTokens`: total de tokens (InputTokens + OutputTokens + CacheReadTokens + CacheWriteTokens)
- `ModelUsed`: el modelo configurado (ej: "gpt-4o-mini")

---

### **PASO 6: Obtener el siguiente paso (debería mostrar la pregunta custom)**

**Request:**

```
GET http://localhost:5000/api/evaluations/next-step?studentId={studentId}&evaluationSessionId={evaluationSessionId}
```

**Response esperada:**

```json
{
  "status": "InProgress",
  "questionType": "Custom",
  "questionId": "id-de-la-pregunta-custom-creada",
  "questionStatement": "¿Podrías detallar qué aspectos específicos consideras que se podrían mejorar?",
  "baseQuestionId": "d4e5f6a7-b8c9-0123-def4-567890123456"
}
```

---

### **PASO 7: Responder la Pregunta Custom**

**Request:**

```
POST http://localhost:5000/api/evaluations/answer-custom-question
Content-Type: application/json
```

**Body (JSON):**

```json
{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "customQuestionId": "id-de-la-pregunta-custom-creada",
  "studentAnswer": "El profesor llega tarde a clase y no explica bien los temas"
}
```

**Response esperada:**

```json
"id-de-la-respuesta-creada"
```

**⚠️ IMPORTANTE:**

- No puedes responder la misma custom question dos veces. Si intentas hacerlo, recibirás un error `CustomQuestionAnswer.AlreadyExists`.

---

### **PASO 8: Obtener el siguiente paso después de responder la Custom Question**

Después de responder una custom question, el sistema analizará automáticamente la justificación:

**Request:**

```
GET http://localhost:5000/api/evaluations/next-step?studentId={studentId}&evaluationSessionId={evaluationSessionId}
```

**Escenarios posibles:**

#### Escenario A: Justificación suficiente (IA responde "OK")

Si la respuesta del estudiante es una justificación válida (ej: "el profesor llega tarde", "no se entienden los temas"), la IA responderá "OK" y el sistema pasará a la siguiente pregunta base:

**Response esperada:**

```json
{
  "status": "InProgress",
  "questionType": "Base",
  "questionId": "siguiente-pregunta-base-id",
  "questionStatement": "Siguiente pregunta base...",
  "baseQuestionId": null
}
```

#### Escenario B: Justificación no suficiente - Nueva pregunta custom

Si la respuesta es insuficiente (ej: "no sé", "...", "ok"), y aún no se han generado 3 preguntas custom, el sistema generará una nueva pregunta custom **diferente y personalizada**:

**Response esperada:**

```json
{
  "status": "InProgress",
  "questionType": "Custom",
  "questionId": "nueva-pregunta-custom-id",
  "questionStatement": "Nueva pregunta custom personalizada diferente a la anterior...",
  "baseQuestionId": "d4e5f6a7-b8c9-0123-def4-567890123456"
}
```

**⚠️ NOTA:**

- La nueva pregunta será **diferente** a la anterior
- La pregunta estará **personalizada** basada en la pregunta base original
- Puede generarse hasta **máximo 3 preguntas custom** por pregunta base mal calificada

#### Escenario C: Máximo de preguntas custom alcanzado

Si ya se generaron 3 preguntas custom para esta pregunta base, el sistema pasará automáticamente a la siguiente pregunta base, incluso si las justificaciones no fueron suficientes:

**Response esperada:**

```json
{
  "status": "InProgress",
  "questionType": "Base",
  "questionId": "siguiente-pregunta-base-id",
  "questionStatement": "Siguiente pregunta base...",
  "baseQuestionId": null
}
```

---

### **PASO 9: Probar el flujo completo con múltiples preguntas custom**

Para probar el flujo completo de hasta 3 preguntas custom:

1. **Responder pregunta base con score < 3.6** (genera 1ª custom question)
2. **Obtener siguiente paso** → Debería mostrar la 1ª custom question
3. **Responder con justificación insuficiente** (ej: "no sé")
4. **Obtener siguiente paso** → Debería mostrar la 2ª custom question (diferente)
5. **Responder con justificación insuficiente** (ej: "bueno")
6. **Obtener siguiente paso** → Debería mostrar la 3ª custom question (diferente)
7. **Responder con justificación insuficiente**
8. **Obtener siguiente paso** → Debería pasar a la siguiente pregunta base (límite alcanzado)

**Verificación:**

- Cada pregunta custom debe ser **diferente** y **personalizada** a la pregunta base
- El sistema debe permitir máximo **3 preguntas custom** por pregunta base
- Después de 3 preguntas, debe pasar a la siguiente pregunta base automáticamente

---

### **PASO 10: Verificar que se guardaron más Logs de IA**

Verifica los logs de IA para ver el análisis de justificaciones y la generación de nuevas preguntas:

**SQL Query:**

```sql
SELECT * FROM "AiUsageLogs" ORDER BY "Timestamp" DESC;
```

Deberías ver:

- Log con `TaskType`: "JustificationAnalysis" (análisis de la respuesta del estudiante)
- Log con `TaskType`: "QuestionGeneration" (si se generó una nueva pregunta de seguimiento)
- Cada log debe tener los tokens utilizados y el modelo usado

---

## 🧪 Casos de Prueba Adicionales

### **Caso 1: Score ALTO (>= 3.6) - NO debe crear pregunta custom**

**Request:**

```
POST http://localhost:5000/api/evaluations/answer-base-question
Content-Type: application/json

{
  "evaluationSessionId": "tu-session-id",
  "baseQuestionId": "tu-question-id",
  "score": 4.5
}
```

**Resultado esperado:**

- ✅ Se guarda la respuesta
- ✅ Se guarda el log de IA (TaskType: "ScoreAnalysis")
- ❌ NO se crea pregunta custom (la IA responde "OK")
- ✅ El siguiente paso será la siguiente pregunta base

---

### **Caso 2: Intentar responder la misma pregunta base dos veces - Debe fallar**

**Request 1 (primera respuesta):**

```
POST http://localhost:5000/api/evaluations/answer-base-question
Content-Type: application/json

{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "baseQuestionId": "d4e5f6a7-b8c9-0123-def4-567890123456",
  "score": 2.5
}
```

**Request 2 (intento de respuesta duplicada):**

```
POST http://localhost:5000/api/evaluations/answer-base-question
Content-Type: application/json

{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "baseQuestionId": "d4e5f6a7-b8c9-0123-def4-567890123456",
  "score": 3.0
}
```

**Resultado esperado del Request 2:**

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Conflict",
  "status": 409,
  "detail": "The base question answer for the specified evaluation session and base question already exists.",
  "instance": "/api/evaluations/answer-base-question"
}
```

- ❌ Error `BaseQuestionAnswer.AlreadyExists`
- ✅ No se puede responder la misma pregunta base dos veces en la misma sesión

---

### **Caso 3: Intentar responder la misma custom question dos veces - Debe fallar**

**Request 1 (primera respuesta):**

```
POST http://localhost:5000/api/evaluations/answer-custom-question
Content-Type: application/json

{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "customQuestionId": "custom-question-id",
  "studentAnswer": "El profesor no explica bien"
}
```

**Request 2 (intento de respuesta duplicada):**

```
POST http://localhost:5000/api/evaluations/answer-custom-question
Content-Type: application/json

{
  "evaluationSessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "customQuestionId": "custom-question-id",
  "studentAnswer": "Nueva respuesta diferente"
}
```

**Resultado esperado del Request 2:**

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Conflict",
  "status": 409,
  "detail": "The custom question answer for this session and question already exists.",
  "instance": "/api/evaluations/answer-custom-question"
}
```

- ❌ Error `CustomQuestionAnswer.AlreadyExists`
- ✅ No se puede responder la misma custom question dos veces en la misma sesión

---

### **Caso 4: Verificar que las preguntas custom son personalizadas**

Realiza el siguiente flujo para verificar que las preguntas custom son personalizadas basadas en la pregunta base:

1. **Responde pregunta base:** "¿El docente demuestra dominio y conocimiento de la materia que imparte?" con score 2.0
2. **Obtén siguiente paso** → Debería mostrar una pregunta custom relacionada con el dominio de la materia
3. **Responde con justificación insuficiente**
4. **Obtén siguiente paso** → Debería mostrar otra pregunta custom diferente, pero aún relacionada con el dominio de la materia

**Verificación:**

- ✅ Las preguntas custom deben hacer referencia a aspectos específicos de la pregunta base original
- ✅ Cada pregunta custom debe ser diferente a las anteriores
- ✅ Las preguntas deben explorar diferentes ángulos del mismo tema

---

### **Caso 5: Probar con diferentes preguntas base**

Repite el flujo completo con diferentes preguntas base para verificar que las preguntas custom se personalizan correctamente:

**Pregunta base 1:** "¿El docente demuestra dominio y conocimiento de la materia que imparte?"

- Las preguntas custom deberían preguntar sobre aspectos de dominio y conocimiento

**Pregunta base 2:** "¿El docente explica los temas de manera clara y comprensible?"

- Las preguntas custom deberían preguntar sobre claridad y comprensión

**Pregunta base 3:** "¿El docente muestra puntualidad y asistencia regular?"

- Las preguntas custom deberían preguntar sobre puntualidad y asistencia

**Verificación:**

- ✅ Cada pregunta base genera preguntas custom específicas a su tema
- ✅ Las preguntas no son genéricas, están contextualizadas

---

### **Caso 6: Crear una Nueva Sesión de Evaluación**

Si no tienes una sesión, puedes crear una:

**Request:**

```
POST http://localhost:5000/api/EvaluationSession
Content-Type: application/json
```

**Body (necesitas IDs válidos de tu base de datos):**

```json
{
  "studentId": "id-del-estudiante",
  "programId": "id-del-programa",
  "periodId": "id-del-periodo",
  "moduleId": "id-del-modulo",
  "subjectId": "id-de-la-materia",
  "cutId": "id-del-corte",
  "professorId": "id-del-profesor"
}
```

---

## 📝 Notas Importantes

1. **Tiempo de respuesta de la IA:**

   - La llamada a OpenAI puede tardar 2-5 segundos
   - Espera antes de verificar que se creó la pregunta custom

2. **Validaciones del Sistema:**

   - **No puedes responder la misma pregunta base dos veces** en la misma sesión de evaluación
   - **No puedes responder la misma custom question dos veces** en la misma sesión
   - Si intentas hacerlo, recibirás un error 409 (Conflict)

3. **Flujo de Preguntas Custom:**

   - **Máximo 3 preguntas custom** por pregunta base mal calificada (score < 3.6)
   - Las preguntas custom son **personalizadas** basadas en la pregunta base original
   - Cada pregunta custom es **diferente** a las anteriores
   - Si la justificación es suficiente (IA responde "OK"), se pasa inmediatamente a la siguiente pregunta base
   - Si la justificación no es suficiente, se genera una nueva pregunta custom (hasta máximo 3)
   - Después de 3 preguntas custom, se pasa automáticamente a la siguiente pregunta base

4. **Personalización de Preguntas:**

   - Las preguntas custom están directamente relacionadas con la pregunta base
   - No son preguntas genéricas, están contextualizadas al tema específico
   - La IA genera preguntas diferentes explorando distintos ángulos del mismo tema

5. **Verificación en Base de Datos:**

   - Los logs de IA se guardan automáticamente
   - Las preguntas custom se crean automáticamente
   - Todo se guarda en la misma transacción

6. **Errores comunes:**

   - Si no se crea la pregunta custom, verifica:
     - Que el score sea < 3.6
     - Que la API key de OpenAI esté configurada
     - Que el modelo esté correcto en `appsettings.json`
     - Revisa los logs de la aplicación
   - Si recibes error 409, significa que ya respondiste esa pregunta

7. **Variables de Postman:**
   - Crea variables en Postman para reutilizar los IDs:
     - `{{evaluationSessionId}}`
     - `{{studentId}}`
     - `{{baseQuestionId}}`
     - `{{customQuestionId}}`

---

## 🔍 Verificación Final

Después de completar todos los pasos, verifica en la base de datos:

1. **Tabla `base_question_answers`:**

   ```sql
   SELECT * FROM base_question_answers ORDER BY answered_at DESC LIMIT 5;
   ```

2. **Tabla `custom_questions`:**

   ```sql
   SELECT * FROM custom_questions ORDER BY created_at DESC LIMIT 5;
   ```

3. **Tabla `AiUsageLogs`:**
   ```sql
   SELECT * FROM "AiUsageLogs" ORDER BY "Timestamp" DESC LIMIT 10;
   ```

Deberías ver:

- ✅ Respuestas a preguntas base guardadas
- ✅ Preguntas custom creadas por la IA
- ✅ Logs de uso de IA con tokens y metadatos

---

## ✅ Checklist de Pruebas

### Flujo Básico

- [ ] Obtener IDs de sesión y estudiante
- [ ] Obtener siguiente paso (pregunta base)
- [ ] Responder pregunta base con score < 3.6
- [ ] Verificar que se creó pregunta custom personalizada
- [ ] Verificar que se guardaron logs de IA (ScoreAnalysis)
- [ ] Obtener siguiente paso (pregunta custom)
- [ ] Responder pregunta custom
- [ ] Verificar logs adicionales de IA (JustificationAnalysis)

### Validaciones

- [ ] Intentar responder la misma pregunta base dos veces (debe fallar con error 409)
- [ ] Intentar responder la misma custom question dos veces (debe fallar con error 409)
- [ ] Probar con score >= 3.6 (no debe crear custom)

### Flujo Completo con Múltiples Preguntas Custom

- [ ] Responder pregunta base con score bajo
- [ ] Responder 1ª custom question con justificación insuficiente
- [ ] Verificar que se genera 2ª custom question (diferente y personalizada)
- [ ] Responder 2ª custom question con justificación insuficiente
- [ ] Verificar que se genera 3ª custom question (diferente y personalizada)
- [ ] Responder 3ª custom question con justificación insuficiente
- [ ] Verificar que pasa a siguiente pregunta base (límite de 3 alcanzado)

### Personalización de Preguntas

- [ ] Verificar que las preguntas custom están relacionadas con la pregunta base
- [ ] Verificar que cada pregunta custom es diferente a las anteriores
- [ ] Probar con diferentes preguntas base y verificar personalización

### Casos Especiales

- [ ] Responder custom question con justificación suficiente (debe pasar a siguiente pregunta base)
- [ ] Verificar que el sistema prioriza preguntas custom pendientes antes de generar nuevas
- [ ] Verificar logs de IA para cada operación

---

¡Listo! Con estos pasos podrás probar completamente el sistema de evaluación con IA en Postman.
