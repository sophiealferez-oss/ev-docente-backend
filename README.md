# Evaluacion Docente - Backend API

Sistema de Evaluacion Docente para la **Universitaria de Colombia**. API REST construida con .NET 9.0 y Clean Architecture que permite evaluar profesores a traves de un flujo interactivo potenciado por Inteligencia Artificial (OpenAI GPT).

---

## Stack Tecnologico

| Componente | Tecnologia |
|---|---|
| Framework | .NET 9.0, ASP.NET Core Web API |
| Arquitectura | Clean Architecture + CQRS (MediatR) + DDD |
| Base de datos | PostgreSQL + Entity Framework Core 9.0 |
| IA | OpenAI GPT (gpt-4o-mini) |
| Background Jobs | Hangfire con PostgreSQL Storage |
| Mensajeria | Meta WhatsApp Business API |
| Email | MailKit (SMTP) |
| Validacion | FluentValidation |
| Error Handling | ErrorOr (funcional) |
| Testing | xUnit + FluentAssertions |
| Deploy | Docker + Railway.app |

---

## Estructura del Proyecto

```
MicroServicio-Evaluacion-Docente/
├── Domain/                    # Entidades, Value Objects, Abstracciones
│   ├── Entities/              # Profesores, Estudiantes, Sesiones, etc.
│   ├── Abstractions/          # Interfaces de repositorios
│   ├── DomainErrors/          # Errores de dominio tipados
│   ├── DomainEvents/          # Eventos de dominio por entidad
│   ├── Primitives/            # Base types (StronglyTypedId, Entity)
│   └── ValueObjects/          # Score, Summary, etc.
├── Application/               # Casos de uso (Commands/Queries)
│   ├── UseCase/               # CQRS handlers por entidad
│   ├── Common/Services/       # EvaluationFlowService, SummaryService
│   ├── Validators/            # FluentValidation validators
│   └── Abstractions/          # Interfaces de mensajeria CQRS
├── Infrastructure/            # Implementaciones externas
│   ├── Persistence/           # DbContext, Configurations, Repositories
│   ├── Migrations/            # Migraciones EF Core
│   ├── Services/              # OpenAI, WhatsApp, Email, Hangfire
│   └── BackgroundJobs/        # Jobs programados
├── WebAPI/                    # Capa de presentacion
│   ├── Controllers/           # 33+ controllers REST
│   ├── Filters/               # ApiKeyAuth, WhatsApp validation
│   └── Program.cs             # Startup y configuracion
├── Tests/                     # Tests de integracion
├── Dockerfile                 # Build multi-stage
├── docker-compose.yml         # Setup local con Docker
└── railway.toml               # Config Railway
```

---

## Modulos Principales

### Evaluacion Docente (Core)
- Modelo de evaluacion de 3 cortes: Inicio, Desarrollo, Cierre
- Preguntas base con escala 1-5
- Preguntas custom generadas por IA cuando el puntaje es bajo
- Resumenes automaticos generados por IA al completar evaluacion

### Gestion Academica
- CRUD completo: Profesores, Estudiantes, Programas, Materias, Modulos, Periodos, Cortes
- Asignaciones: Profesor-Materia, Estudiante-Inscripcion, Materia-Modulo
- Jornadas y horarios de evaluacion

### Inteligencia Artificial (OpenAI)
- Generacion de preguntas de seguimiento personalizadas
- Analisis de sentimiento de respuestas textuales
- Resumenes de corte y asignatura
- Sugerencias de horarios optimizados
- Emails de felicitacion personalizados

### Comunicacion
- WhatsApp Business API: Registro y evaluacion por chat
- Email (MailKit): Notificaciones y felicitaciones

### Background Jobs (Hangfire)
- Limpieza de conversaciones
- Envio masivo de recordatorios
- Dashboard de monitoreo

---

## Configuracion Local

### Requisitos
- .NET 9.0 SDK
- PostgreSQL 12+
- Clave API de OpenAI

### Variables de Entorno

Crear archivo `.env` en la raiz del proyecto:

| Variable | Descripcion | Requerida |
|---|---|---|
| `DATABASE_CONNECTION_STRING` | Cadena de conexion PostgreSQL | Si |
| `API_KEY` | Clave para autenticacion (header X-Api-Key) | Si |
| `OPENAI_API_KEY` | Clave API de OpenAI | Si |
| `OPENAI_MODEL` | Modelo a usar (ej: gpt-4o-mini) | Si |
| `CORS_ALLOWED_ORIGINS` | Origenes permitidos (separados por coma) | Si |
| `DATABASE_AUTO_MIGRATE` | Migraciones automaticas (true/false) | No |
| `SWAGGER_ENABLED` | Habilitar Swagger UI (true/false) | No |
| `WHATSAPP_PHONE_NUMBER_ID` | ID numero WhatsApp Business | Solo WhatsApp |
| `WHATSAPP_ACCESS_TOKEN` | Token WhatsApp | Solo WhatsApp |

### Ejecucion

```bash
cd WebAPI
dotnet run --urls "http://localhost:5000"
```

### Docker

```bash
docker build -t ev-docente-api .
docker run -p 5000:5000 --env-file .env ev-docente-api
```

### Verificacion

- Health check: `GET /health`
- Swagger UI: `http://localhost:5000/swagger` (si esta habilitado)

---

## Endpoints Principales

| Recurso | Endpoint Base |
|---|---|
| Profesores | `/api/Professor` |
| Estudiantes | `/api/Student` |
| Programas | `/api/Program` |
| Materias | `/api/Subject` |
| Sesiones | `/api/EvaluationSession` |
| Evaluacion (flujo) | `/api/evaluations/*` |
| Rankings | `/api/Rankings` |
| Felicitaciones IA | `/api/Congratulations` |
| Sentimiento IA | `/api/SentimentAnalysis` |
| Sugerencias Horario | `/api/ScheduleSuggestions` |
| WhatsApp | `/api/whatsapp/webhook` |

Autenticacion: Header `X-Api-Key` en todas las peticiones (excepto `/health` y webhooks).

---

## Arquitectura

```
WebAPI (Presentacion)
  └── Application (Casos de uso)
       └── Domain (Entidades y reglas de negocio)
            └── Infrastructure (Implementaciones externas)
```

### Patrones
- **CQRS**: Commands y Queries separados via MediatR
- **Repository Pattern**: Abstracciones en Domain, implementaciones en Infrastructure
- **Strongly-Typed IDs**: Cada entidad tiene su propio tipo de ID
- **Value Objects**: Score, Summary como objetos inmutables
- **ErrorOr**: Manejo funcional de errores sin excepciones
- **Soft Delete**: Eliminacion logica en todas las entidades
- **Rate Limiting**: 100 req/min global, 10 req/min endpoints IA

---

## Deploy

Configurado para despliegue en **Railway.app**:
- Detecta automaticamente el Dockerfile
- Auto-migracion de base de datos al iniciar
- Puerto dinamico via variable de entorno `PORT`
