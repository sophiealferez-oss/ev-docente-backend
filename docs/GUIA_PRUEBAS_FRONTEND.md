# Guía de Pruebas - Sistema de Evaluación Docente

Esta guía detalla el proceso paso a paso para probar el funcionamiento completo del sistema desde el frontend.

## 📋 Índice

1. [Requisitos Previos](#requisitos-previos)
2. [Configuración Inicial](#configuración-inicial)
3. [Crear Horarios de Programación](#crear-horarios-de-programación)
4. [Crear Sesión de Evaluación](#crear-sesión-de-evaluación)
5. [Verificar Estados de Evaluación](#verificar-estados-de-evaluación)
6. [Probar Validación de Fechas](#probar-validación-de-fechas)
7. [Flujo Completo de Evaluación](#flujo-completo-de-evaluación)
8. [Verificar Progresión Automática](#verificar-progresión-automática)
9. [Troubleshooting](#troubleshooting)

---

## 🔧 Requisitos Previos

### 1. Iniciar el Backend
```powershell
cd WebAPI
dotnet run
```

Verifica que el backend esté corriendo en: `https://localhost:5001` o `http://localhost:5000`

### 2. Iniciar el Frontend
```powershell
cd frontend
npm install  # Solo la primera vez
npm start
```

El frontend debería abrirse en: `http://localhost:3000`

---

## ⚙️ Configuración Inicial

### Paso 1: Crear un Programa

1. Navega a la página **Programas** en el menú lateral
2. Haz clic en **"Nuevo Programa"**
3. Completa el formulario:
   - **Nombre**: "Ingeniería de Sistemas"
   - **Tipo de Programa**: Selecciona el tipo
   - **Total de Períodos**: 4
4. Haz clic en **"Crear Programa"**
5. **Verifica**: El programa aparece en la lista

**Nota**: Guarda el **ID del programa** (lo necesitarás después)

---

### Paso 2: Crear un Período

1. Navega a la página **Períodos**
2. Haz clic en **"Nuevo Período"**
3. Completa el formulario:
   - **Programa**: Selecciona el programa creado en el Paso 1
   - **Número de Período**: 1
4. Haz clic en **"Crear Período"**
5. **Verifica**: El período aparece en la lista

**Nota**: Guarda el **ID del período**

---

### Paso 3: Crear un Módulo

1. Navega a la página **Módulos**
2. Haz clic en **"Nuevo Módulo"**
3. Completa el formulario:
   - **Período**: Selecciona el período creado en el Paso 2
   - **Número de Módulo**: 1
4. Haz clic en **"Crear Módulo"**
5. **Verifica**: El módulo aparece en la lista

**Nota**: Guarda el **ID del módulo**

---

### Paso 4: Crear Materias (Subjects)

1. Navega a la página **Materias**
2. Crea al menos **2 materias** (necesitarás una para cada `subjectOrder`):

   **Materia 1:**
   - **Módulo**: Selecciona el módulo creado
   - **Número de Materia**: 1
   - **Nombre**: "Programación I"

   **Materia 2:**
   - **Módulo**: Selecciona el mismo módulo
   - **Número de Materia**: 2
   - **Nombre**: "Base de Datos I"

3. Haz clic en **"Crear Materia"** para cada una
4. **Verifica**: Ambas materias aparecen en la lista

**Nota**: Guarda los **IDs de las materias** y sus **números** (1 y 2)

---

### Paso 5: Crear Cortes para cada Materia

1. Navega a la página **Cortes**
2. Para cada materia, crea **3 cortes** (Corte 1, Corte 2, Corte 3):

   **Para la Materia 1 (Programación I):**
   - **Materia**: Selecciona "Programación I"
   - **Número de Corte**: 1
   - **Duración en Días**: 9
   - Repite para Corte 2 y Corte 3

   **Para la Materia 2 (Base de Datos I):**
   - Repite el mismo proceso

3. Haz clic en **"Crear Corte"** para cada uno
4. **Verifica**: Los 6 cortes aparecen en la lista (3 por cada materia)

**Nota**: Guarda los **IDs de los cortes**

---

### Paso 6: Crear un Turno (Shift)

1. Navega a la página **Turnos**
2. Haz clic en **"Nuevo Turno"**
3. Completa el formulario:
   - **Nombre**: "Mañana" (o cualquier nombre)
4. Haz clic en **"Crear Turno"**
5. **Verifica**: El turno aparece en la lista

**Nota**: Guarda el **ID del turno**

---

### Paso 7: Crear un Profesor

1. Navega a la página **Profesores**
2. Haz clic en **"Nuevo Profesor"**
3. Completa el formulario:
   - **Documento**: "12345678"
   - **Nombre Completo**: "Juan Pérez"
   - **Turno**: Selecciona el turno creado en el Paso 6
4. Haz clic en **"Crear Profesor"**
5. **Verifica**: El profesor aparece en la lista

**Nota**: Guarda el **ID del profesor**

---

### Paso 8: Crear un Estudiante

1. Navega a la página **Estudiantes**
2. Haz clic en **"Nuevo Estudiante"** (si hay un formulario visible)
3. Completa el formulario:
   - **Turno**: Selecciona el turno creado en el Paso 6
   - **Documento**: "87654321"
   - **Número de Teléfono**: "3001234567"
4. Haz clic en **"Crear Estudiante"**
5. **Verifica**: El estudiante aparece en la lista

**Nota**: Guarda el **ID del estudiante**

---

## 🕐 Crear Horarios de Programación

### Paso 9: Crear ShiftSchedule (Horarios de Evaluación)

**IMPORTANTE**: Esto es **crucial** para que las evaluaciones se programen correctamente.

1. Navega a la página **Horarios de Turno** (Shift Schedules)
2. Crea **2 horarios** (uno para cada `subjectOrder`):

   **Horario 1 (Para Materia con número 1):**
   - **Turno**: Selecciona el turno creado en el Paso 6
   - **Orden de Materia**: 1 (debe ser 1 o 2, máximo 2)
   - **Hora de Inicio de Clase**: 07:00:00
   - **Hora de Fin de Clase**: 08:00:00
   - **Minutos antes de clase para enviar evaluación**: 10 (debe estar entre 5 y 10)

   **Horario 2 (Para Materia con número 2):**
   - **Turno**: Selecciona el mismo turno
   - **Orden de Materia**: 2
   - **Hora de Inicio de Clase**: 08:00:00
   - **Hora de Fin de Clase**: 09:00:00
   - **Minutos antes de clase para enviar evaluación**: 10

3. Haz clic en **"Crear Horario"** para cada uno
4. **Verifica**: 
   - Ambos horarios aparecen en la lista
   - El campo "Orden de Materia" solo acepta valores entre 1 y 2
   - El campo "Minutos antes" solo acepta valores entre 5 y 10

**Nota**: 
- Si el `subjectNumber` de tu materia es **1**, debe existir un `ShiftSchedule` con `subjectOrder = 1`
- Si el `subjectNumber` de tu materia es **2**, debe existir un `ShiftSchedule` con `subjectOrder = 2`
- El cálculo de fecha usa el `subjectNumber` de la materia para buscar el `subjectOrder` correspondiente

---

## 📝 Crear Sesión de Evaluación

### Paso 10: Crear una Sesión de Evaluación

1. Navega a la página **Sesiones de Evaluación**
2. Haz clic en **"Nueva Sesión"**
3. Completa el formulario con todos los datos que creaste anteriormente:
   - **Estudiante**: Selecciona el estudiante creado
   - **Profesor**: Selecciona el profesor creado
   - **Programa**: Selecciona el programa creado
   - **Período**: Selecciona el período creado
   - **Módulo**: Selecciona el módulo creado
   - **Materia**: Selecciona "Programación I" (materia con número 1)
   - **Corte**: Selecciona "Corte 1" de esa materia
4. Haz clic en **"Crear Sesión"**
5. **Verifica**:
   - La sesión aparece en la lista
   - **Estado**: Debe mostrar "Programada" (SCHEDULED) o "No programada"
   - **Fecha Programada**: 
     - Si hay un `ShiftSchedule` configurado, debería mostrar una fecha y hora
     - Si no hay `ShiftSchedule`, mostrará "No programada"

---

### Paso 11: Verificar la Fecha Programada

**Si la fecha aparece como "No programada":**

1. Verifica que:
   - Existe un `ShiftSchedule` para el turno del estudiante
   - El `subjectOrder` del `ShiftSchedule` coincide con el `subjectNumber` de la materia
   - Ejemplo: Si la materia tiene `subjectNumber = 1`, debe existir un `ShiftSchedule` con `subjectOrder = 1`

2. Si falta el horario:
   - Ve a **Horarios de Turno** y crea el horario faltante
   - Elimina y vuelve a crear la sesión de evaluación

**Si la fecha aparece correctamente:**

1. **Verifica el formato**: Debe mostrar fecha y hora (ejemplo: "19/11/2024, 06:50:00")
2. **Verifica el cálculo**: 
   - La fecha debe ser en el futuro (desde el inicio del período)
   - Para Corte 1: día base del período
   - Para Corte 2: 9 días hábiles después del inicio del período
   - Para Corte 3: 18 días hábiles después del inicio del período
   - La hora debe ser `classStartTime - evaluationSendMinutesBefore` minutos

---

## ✅ Verificar Estados de Evaluación

### Paso 12: Verificar los Estados

En la página **Sesiones de Evaluación**, deberías ver columnas:

- **Estudiante**: Nombre del estudiante
- **Profesor**: Nombre del profesor
- **Estado**: Badge de color con el estado
- **Fecha Programada**: Fecha y hora, o "No programada"
- **Acciones**: Botón "Evaluar" o "No disponible"

**Estados posibles y sus colores:**

| Estado | Badge | Significado |
|--------|-------|-------------|
| `SCHEDULED` | Azul (info) | Programada - Aún no es la fecha de responder |
| `IN_PROGRESS` | Amarillo (warning) | En Progreso - Disponible para responder |
| `COMPLETED` | Verde (success) | Completada - Ya terminada |
| `CANCELED` | Rojo (danger) | Cancelada |

---

## 🚫 Probar Validación de Fechas

### Paso 13: Intentar Iniciar una Evaluación Antes de la Fecha

1. Asegúrate de tener una sesión con estado **"Programada" (SCHEDULED)**
2. Verifica que la **Fecha Programada** esté en el futuro
3. Intenta hacer clic en el botón **"Evaluar"** (o "No disponible")
4. **Resultado Esperado**:
   - Si la fecha aún no llega, el botón debería estar **deshabilitado**
   - Al pasar el mouse sobre el botón, debería mostrar: "Aún no es la fecha de responder. La evaluación está programada pero aún no está disponible."
   - Si intentas acceder directamente (por URL), deberías recibir un error: "Aún no es la fecha de responder"

### Paso 14: Verificar que el Estado Cambia Automáticamente

**Opción A: Esperar a que llegue la fecha**
- Espera hasta que la fecha programada llegue o pase
- El servicio en background (`EvaluationSchedulerService`) cambiará el estado de `SCHEDULED` a `IN_PROGRESS` automáticamente

**Opción B: Simular fecha futura (para pruebas)**
1. En la base de datos, actualiza manualmente la fecha:
   ```sql
   UPDATE evaluation_sessions 
   SET scheduled_date_time = NOW() - INTERVAL '1 hour'
   WHERE id_evaluation_session = 'tu-session-id';
   ```
2. Recarga la página de sesiones
3. **Verifica**: 
   - El estado debería cambiar a "En Progreso" (IN_PROGRESS) cuando intentes acceder
   - O espera unos minutos para que el servicio en background lo actualice

---

## 🎯 Flujo Completo de Evaluación

### Paso 15: Iniciar una Evaluación Disponible

1. Asegúrate de tener una sesión con estado **"En Progreso" (IN_PROGRESS)** o que la fecha ya haya llegado
2. En la página **Sesiones de Evaluación**, haz clic en **"Evaluar"**
3. **Resultado Esperado**: 
   - Deberías ser redirigido a la página de evaluación
   - Deberías ver un mensaje de bienvenida
   - Deberías ver la primera pregunta

### Paso 16: Responder Preguntas Base

1. Lee la pregunta y las opciones (si es de tipo score)
2. **Para preguntas de tipo Score (1-5)**:
   - Responde con un número del 1 al 5
   - Si respondes 1 o 2, se generará una pregunta personalizada (custom question)
3. **Para preguntas de tipo Texto**:
   - Escribe tu respuesta en texto libre
4. Envía tu respuesta
5. **Verifica**: 
   - Avanzas a la siguiente pregunta
   - El progreso se actualiza

### Paso 17: Responder Preguntas Personalizadas (Custom)

**Condición**: Solo aparecen si respondiste 1 o 2 en una pregunta base

1. Si apareció una pregunta personalizada:
   - Lee la pregunta cuidadosamente
   - Responde con una justificación detallada
   - Envía tu respuesta
2. **Verifica**:
   - Si la justificación es suficiente, avanzas a la siguiente pregunta base
   - Si no es suficiente, puede aparecer otra pregunta de seguimiento

### Paso 18: Completar la Evaluación

1. Continúa respondiendo todas las preguntas base
2. **Al responder la última pregunta**:
   - Deberías ver un mensaje indicando que la evaluación está completa
   - Se generará un resumen automático
   - El estado de la sesión cambiará a **"Completada" (COMPLETED)**
3. **Verifica**:
   - En la página de sesiones, el estado ahora es "Completada"
   - El botón "Evaluar" ahora muestra "Finalizada" y está deshabilitado

---

## 🔄 Verificar Progresión Automática

### Paso 19: Verificar Creación Automática de Siguiente Corte

**Después de completar una evaluación (Corte 1 o 2):**

1. Ve a la página **Sesiones de Evaluación**
2. **Verifica**:
   - Debería existir una nueva sesión para el mismo estudiante, materia y período
   - El corte debería ser el siguiente (Corte 1 → Corte 2, Corte 2 → Corte 3)
   - El estado debería ser "Programada" (SCHEDULED)
   - La fecha programada debería ser **9 días hábiles después** de la fecha actual

**Ejemplo**:
- Si completas Corte 1 el 19 de noviembre de 2024
- La nueva sesión para Corte 2 debería estar programada para aproximadamente el 2 de diciembre de 2024 (9 días hábiles después)

### Paso 20: Verificar Creación Automática de Siguiente Módulo

**Después de completar Corte 3 de todas las materias de un módulo:**

1. Verifica que has completado Corte 3 de todas las materias del módulo actual
2. Ve a la página **Sesiones de Evaluación**
3. **Verifica**:
   - Debería existir una nueva sesión para el siguiente módulo
   - El módulo debería ser el siguiente en el período
   - El corte debería ser Corte 1 (reinicia en el nuevo módulo)
   - La materia debería ser la primera materia del nuevo módulo

---

## 🔍 Troubleshooting

### Problema: "No programada" aparece en la Fecha Programada

**Causas posibles:**
1. No existe un `ShiftSchedule` para el turno del estudiante
2. El `subjectOrder` del `ShiftSchedule` no coincide con el `subjectNumber` de la materia
3. Hay un error en el cálculo de la fecha

**Solución:**
1. Ve a **Horarios de Turno**
2. Verifica que exista un horario para:
   - El turno del estudiante
   - El `subjectOrder` que coincida con el `subjectNumber` de la materia
3. Si falta, créalo
4. Elimina y vuelve a crear la sesión de evaluación

---

### Problema: El botón "Evaluar" está deshabilitado aunque la fecha ya pasó

**Causas posibles:**
1. El estado aún es `SCHEDULED` y el servicio en background no lo ha actualizado
2. Hay un problema de zona horaria
3. La fecha en la base de datos no coincide con la fecha actual

**Solución:**
1. Espera unos minutos (el servicio en background corre cada cierto tiempo)
2. O actualiza manualmente en la base de datos:
   ```sql
   UPDATE evaluation_sessions 
   SET status = 'IN_PROGRESS'
   WHERE id_evaluation_session = 'tu-session-id'
   AND scheduled_date_time <= NOW();
   ```
3. Recarga la página

---

### Problema: No se crea automáticamente la siguiente sesión

**Causas posibles:**
1. No existe el siguiente corte en la base de datos
2. Ya existe una sesión para el siguiente corte
3. Hay un error en el servicio de progresión académica

**Solución:**
1. Verifica que exista el siguiente corte (Corte 2 si completaste Corte 1)
2. Verifica que no exista ya una sesión para ese corte
3. Revisa los logs del backend para ver si hay errores

---

### Problema: Los estados no se muestran correctamente en el frontend

**Causa posible:**
1. Los tipos en el frontend no coinciden con los valores del backend

**Solución:**
1. Verifica que los estados en `frontend/src/types/index.ts` sean:
   - `'SCHEDULED' | 'IN_PROGRESS' | 'COMPLETED' | 'CANCELED'`
2. Verifica que el mapeo en `frontend/src/pages/EvaluationSessions.tsx` sea correcto

---

## ✅ Checklist Final de Pruebas

- [ ] Crear todos los datos iniciales (programa, período, módulo, materias, cortes, turno, profesor, estudiante)
- [ ] Crear horarios de programación para ambos `subjectOrder` (1 y 2)
- [ ] Crear una sesión de evaluación y verificar que se programa la fecha
- [ ] Verificar que el estado inicial es "Programada" (SCHEDULED)
- [ ] Verificar que no se puede iniciar la evaluación antes de la fecha programada
- [ ] Verificar que el estado cambia a "En Progreso" (IN_PROGRESS) cuando llega la fecha
- [ ] Iniciar una evaluación y responder preguntas base
- [ ] Verificar que aparecen preguntas personalizadas cuando respondes 1 o 2
- [ ] Completar la evaluación y verificar que el estado cambia a "Completada" (COMPLETED)
- [ ] Verificar que se crea automáticamente la siguiente sesión (siguiente corte o módulo)
- [ ] Verificar que la nueva sesión tiene la fecha programada correctamente (9 días hábiles después)

---

## 📝 Notas Adicionales

### Cálculo de Fechas

- **Corte 1**: Día base del período + horario configurado
- **Corte 2**: 9 días hábiles después del inicio del período (o de la fecha actual si es una continuación)
- **Corte 3**: 18 días hábiles después del inicio del período
- **Minutos de anticipación**: Se resta del inicio de clase (ejemplo: si la clase empieza a las 7:00 y hay 10 minutos de anticipación, la evaluación se envía a las 6:50)

### Días Hábiles

Los sábados y domingos **no se cuentan** como días hábiles. Por ejemplo:
- Si el período inicia el lunes 19 de noviembre
- Corte 1: lunes 19 de noviembre
- Corte 2: jueves 2 de diciembre (9 días hábiles después, excluyendo sábados y domingos)

### Zona Horaria

Todas las fechas se manejan en **UTC** en el backend. Asegúrate de que tu sistema esté sincronizado correctamente.

---

**¡Listo para probar!** 🚀

Si encuentras algún problema, revisa la sección de Troubleshooting o los logs del backend.

