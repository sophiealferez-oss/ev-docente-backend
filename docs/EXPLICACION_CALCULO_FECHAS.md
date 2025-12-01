# 📅 Explicación del Cálculo de Fechas de Evaluación

## 🔍 Cómo Funciona Actualmente

### **Cuando creas una sesión MANUALMENTE** (desde el frontend)

El sistema calcula la fecha **DESDE LA FECHA DE CREACIÓN DEL PERÍODO**, NO desde la fecha actual.

#### Fórmula:
```
Fecha Programada = Fecha de Creación del Período + (Número de Corte - 1) × 7 días hábiles
```

#### Ejemplos:

**Caso 1: Período creado el 1 de noviembre de 2024**
- **Corte 1**: 
  - Offset = (1 - 1) × 7 = **0 días hábiles**
  - Fecha = 1 de noviembre de 2024 (mismo día del período)

- **Corte 2**: 
  - Offset = (2 - 1) × 7 = **7 días hábiles**
  - Fecha = 1 nov + 7 días hábiles = **11 de noviembre de 2024** (excluyendo sábados y domingos)

- **Corte 3**: 
  - Offset = (3 - 1) × 7 = **14 días hábiles**
  - Fecha = 1 nov + 14 días hábiles = **20 de noviembre de 2024** (excluyendo sábados y domingos)

**Caso 2: Período creado hace 1 mes (1 de octubre de 2024), y HOY (19 de noviembre) creas un Corte 3**
- **Corte 3**: 
  - Offset = (3 - 1) × 7 = **14 días hábiles**
  - Fecha = 1 de octubre + 14 días hábiles = **18 de octubre de 2024**
  - ⚠️ **Esta fecha ya pasó** (está en el pasado)

### **¿Por qué ves "20 días"?**

14 días hábiles pueden ser aproximadamente **20 días calendario** porque:
- Los días hábiles excluyen sábados y domingos
- Si hay 2 fines de semana en esos 14 días hábiles, son 4 días adicionales
- 14 días hábiles + 4 días de fines de semana = **18-20 días calendario**

---

## 🔄 Cuando se crea AUTOMÁTICAMENTE (después de completar una evaluación)

Cuando completas una evaluación y el sistema crea automáticamente la siguiente sesión:

### **Para siguientes cortes de la misma materia** (Corte 1 → 2, Corte 2 → 3):
- Se calcula **7 días hábiles DESDE LA FECHA ACTUAL** (cuando completas la evaluación)
- Ejemplo: Si completas Corte 1 el 19 de noviembre, Corte 2 se programa para **28 de noviembre** (7 días hábiles después)

### **Para nuevas materias o módulos** (después de Corte 3):
- Se calcula **DESDE LA FECHA DE CREACIÓN DEL PERÍODO** (como en creación manual)
- Ejemplo: Si el período se creó el 1 de noviembre, la nueva materia empezará desde esa fecha

---

## ⚠️ Problema Actual

**Si creas una sesión manualmente para Corte 3 y el período se creó hace tiempo, la fecha puede estar en el pasado o muy lejana.**

### Ejemplo Real:
- Período creado: **1 de octubre de 2024**
- Hoy: **19 de noviembre de 2024**
- Creas sesión para **Corte 3**:
  - Fecha calculada: 1 oct + 14 días hábiles = **18 de octubre de 2024**
  - ⚠️ Esta fecha ya pasó hace 1 mes

---

## 💡 Soluciones Posibles

### **Opción 1: Calcular desde la fecha actual cuando se crea manualmente**
Si el período ya comenzó, calcular desde hoy en lugar de desde la fecha de creación del período.

### **Opción 2: Validar que la fecha no esté en el pasado**
Si la fecha calculada está en el pasado, usar la fecha actual como base.

### **Opción 3: Permitir seleccionar la fecha manualmente**
Agregar un campo opcional para que el usuario pueda especificar la fecha deseada.

---

## 📊 Resumen

| Escenario | Fecha Base | Días a Sumar | Resultado |
|-----------|------------|--------------|-----------|
| **Crear Corte 1 manualmente** | Fecha creación período | 0 días hábiles | Mismo día del período |
| **Crear Corte 2 manualmente** | Fecha creación período | 7 días hábiles | ~9-10 días calendario después |
| **Crear Corte 3 manualmente** | Fecha creación período | 14 días hábiles | ~18-20 días calendario después |
| **Completar Corte 1 → Crear Corte 2 automático** | Fecha actual (hoy) | 7 días hábiles | ~9-10 días calendario después |
| **Completar Corte 2 → Crear Corte 3 automático** | Fecha actual (hoy) | 7 días hábiles | ~9-10 días calendario después |

---

## ❓ Preguntas Frecuentes

### **¿Si creo un Corte 3 mañana, será 20 días a partir de mañana?**
**NO**. Se calculará desde la fecha de creación del período, no desde mañana.

**Ejemplo:**
- Período creado: 1 de noviembre
- Mañana (20 de noviembre) creas Corte 3
- Fecha programada: 1 nov + 14 días hábiles = **18 de noviembre** (ya pasó)

### **¿Cómo hago para que se calcule desde hoy?**
Actualmente no es posible con la creación manual. Solo funciona así cuando se crea automáticamente después de completar una evaluación.

### **¿Por qué 20 días y no 14?**
Porque son **14 días hábiles** (excluyendo sábados y domingos), que equivalen a aproximadamente **18-20 días calendario** dependiendo de cuántos fines de semana haya en ese período.

---

## 🔧 ¿Quieres cambiar este comportamiento?

Si quieres que cuando crees una sesión manualmente se calcule desde la fecha actual en lugar de desde la fecha de creación del período, puedo modificar el código para ti.

