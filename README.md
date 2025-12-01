# MicroServicio-Evaluación-Docente

Este es un microservicio para evaluación docente construido en .NET 8.0 siguiendo principios de Arquitectura Limpia y Domain-Driven Design (DDD). El sistema automatiza y centraliza la recolección de feedback de los estudiantes sobre el desempeño de sus profesores, con preguntas base y personalizadas, gestión de sesiones de evaluación, seguimiento de respuestas y generación de métricas.

## Tabla de Contenidos
- [Descripción del Proyecto](#descripción-del-proyecto)
- [Arquitectura del Sistema](#arquitectura-del-sistema)
- [Tecnologías Utilizadas](#tecnologías-utilizadas)
- [Diagrama de Arquitectura](#diagrama-de-arquitectura)
- [Diagrama de Dominio](#diagrama-de-dominio)
- [Requisitos del Sistema](#requisitos-del-sistema)
- [Configuración del Proyecto](#configuración-del-proyecto)
- [Cómo Ejecutar el Proyecto](#cómo-ejecutar-el-proyecto)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Documentación](#documentación)

## Descripción del Proyecto

El microservicio de Evaluación Docente automatiza el proceso de evaluación de profesores en instituciones educativas. El sistema permite a los estudiantes participar en sesiones de evaluación donde responden preguntas base con calificaciones (escala 1-5) y, para puntuaciones bajas, generando preguntas personalizadas impulsadas por IA para obtener justificaciones detalladas.

Características clave:
- 3 cortes de evaluación: inicio, desarrollo y cierre del módulo
- Integración con OpenAI para generación y análisis de preguntas
- Sistema de puntuaciones con umbrales para activar preguntas personalizadas
- Seguimiento de uso de tokens y capacidades de caché para IA
- Sistema de evaluación progresiva que adapta las preguntas según las respuestas

## Arquitectura del Sistema

El proyecto sigue la Arquitectura Limpia con cuatro capas principales:

- **Domain**: Lógica de negocio principal, entidades, objetos de valor y eventos de dominio (independiente de tecnologías externas)
- **Application**: Lógica de la aplicación, orquestación de casos de uso y patrones CQRS (comandos y consultas) - depende de Domain
- **Infrastructure**: Implementaciones técnicas para persistencia de datos (EF Core), servicios externos y configuración - depende de Domain y Application
- **WebAPI**: Capa de presentación que expone la funcionalidad a través de una API RESTful - depende de Application e Infrastructure

## Tecnologías Utilizadas

- **C#** y **.NET 8.0**: Stack principal de desarrollo
- **Entity Framework Core**: ORM para persistencia de datos
- **PostgreSQL**: Base de datos (mediante proveedor Npgsql)
- **MediatR**: Implementación de patrón CQRS y mediador
- **ErrorOr**: Manejo funcional de errores
- **FluentValidation**: Validación de entradas
- **OpenAI API**: Generación y análisis de preguntas impulsados por IA
- **Polly**: Resiliencia y manejo de fallas transitorias
- **Swashbuckle**: Documentación de API (Swagger)
- **Tiktoken**: Codificación/descodificación de tokens para OpenAI

## Diagrama de Arquitectura

```mermaid
graph TB
    subgraph "Sistema de Evaluación Docente"
        subgraph "WebAPI - Capa de Presentación"
            A[Controllers]
            B[Swagger/Documentación]
            C[Seguridad JWT/CORS]
        end

        subgraph "Application - Lógica de Aplicación"
            D[Comandos CQRS]
            E[Consultas MediatR]
            F[Validadores FluentValidation]
        end

        subgraph "Domain - Dominio"
            G[Entidades<br/>Estudiante, Profesor, Evaluación]
            H[Value Objects<br/>Score, Document]
            I[Interfaces de Repositorios]
        end

        subgraph "Infrastructure - Infraestructura"
            J[EF Core + PostgreSQL]
            K[Repositorios Implementados]
            L[Servicios Externos OpenAI]
        end

        subgraph "Recursos Externos"
            M[(PostgreSQL)]
            N[OpenAI API GPT-4o-mini]
            O[WhatsApp API Opcional]
        end
    end

    A --> D
    B --> A
    C --> A
    D --> G
    E --> G
    F --> D
    G --> I
    H --> G
    I --> K
    K --> J
    L --> K
    J --> M
    L --> N
    L --> O
```

## Diagrama de Dominio

```mermaid
graph TB
    subgraph "Entidad: EvaluationSession"
        ES[EvaluationSession]
        ES --> Prof[Professor]
        ES --> BQA[BaseQuestionAnswer]
    end

    subgraph "Entidad: Professor"
        Prof --> Sub[Subject]
        Sub --> Mod[Module]
        Mod --> Per[Period]
        Per --> Prog[Program]
        Prog --> PT[ProgramType]
    end

    subgraph "Entidad: BaseQuestion"
        BQ[BaseQuestion]
        BQ --> Cut[Cut]
        BQA --> BQ
    end

    subgraph "Entidad: Student"
        Stud[Student]
        Stud --> SE[StudentEnrollment]
        SE --> Prog2[Program]
        Prog2 --> Per2[Period]
        Per2 --> Mod2[Module]
        Mod2 --> Sub2[Subject]
    end

    subgraph "Entidad: CustomQuestion"
        CQA[CustomQuestionAnswer]
        CQA --> CQ[CustomQuestion]
        CQ --> BQ2[BaseQuestion]
        SE --> CQA
    end

    ES --> SE

    style ES fill:#e1f5ff
    style Prof fill:#fff4e1
    style Stud fill:#e8f5e9
    style BQ fill:#f3e5f5
    style CQ fill:#fce4ec
```

## Requisitos del Sistema

### Requisitos de Software
- SDK de .NET 8.0
- PostgreSQL 12 o superior
- Docker (opcional, para contenedores)
- Node.js (para frontend si se integra)

### Requisitos de Hardware (Recomendados para 3000 usuarios concurrentes)
- CPU: Mínimo 4 núcleos, recomendado 8 o más
- RAM: Mínimo 8GB, recomendado 16GB o más
- Almacenamiento: 50GB SSD o más

## Configuración del Proyecto

### 1. Clonar y Restaurar Dependencias
```bash
git clone https://github.com/iudcdesarrollo/MicroServicio-Evaluacion-Docente.git
cd MicroServicio-Evaluacion-Docente
dotnet restore
```

### 2. Configurar Base de Datos
1. Asegúrate de tener PostgreSQL instalado y en ejecución
2. Configura la cadena de conexión en `WebAPI/appsettings.Development.json`

Ejemplo de configuración:
```json
{
  "ConnectionStrings": {
    "Database": "Host=localhost;Port=5432;Database=EvaluacionDocente;Username=postgres;Password=tu_contraseña"
  }
}
```

### 3. Configurar OpenAI
1. Obten una clave API de OpenAI válida
2. Añade la clave en `WebAPI/appsettings.Development.json`

Ejemplo de configuración:
```json
{
  "OpenAISettings": {
    "ApiKey": "tu-clave-openai",
    "Model": "gpt-4o-mini",
    "CacheEnabled": true
  }
}
```

### 4. Aplicar Migraciones
```bash
dotnet tool restore
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

## Cómo Ejecutar el Proyecto

### Opción 1: Ejecución Directa
```bash
# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run --project WebAPI

# La API estará disponible en https://localhost:5000 (o el puerto configurado)
```

### Opción 2: Ejecución con Visual Studio
1. Abrir la solución `.sln` en Visual Studio
2. Establecer `WebAPI` como proyecto de inicio
3. Presionar F5 para ejecutar

### Opción 3: Ejecución con VS Code
1. Abrir la carpeta del proyecto en VS Code
2. Presionar F5 para ejecutar con el perfil de depuración predeterminado

### Opción 4: Ejecución con Docker (si está configurado)
```bash
# Si existen archivos Docker
docker build -t evaluacion-docente .
docker run -p 5000:80 evaluacion-docente
```

### Verificar la Ejecución
- La API estará disponible en `https://localhost:5000`
- Documentación Swagger en `https://localhost:5000/swagger`

## Estructura del Proyecto

```
Application/          # Lógica de la aplicación y casos de uso
├── Abstractions/     # Interfaces y contratos
├── Common/           # Componentes comunes (comportamientos, mapeadores)
├── UseCase/          # Casos de uso organizados por entidad
│   ├── BaseQuestions/    # Casos de uso para preguntas base
│   ├── CustomQuestions/  # Casos de uso para preguntas personalizadas
│   ├── EvaluationSessions/ # Casos de uso para sesiones de evaluación
│   └── Students/         # Casos de uso para estudiantes
├── Validators/       # Validadores de FluentValidation
└── DependencyInjection.cs # Configuración de inyección de dependencias

Domain/              # Lógica de negocio principal y modelos de dominio
├── Abstractions/     # Interfaces de repositorios y servicios
├── Common/           # Componentes comunes del dominio
├── DomainErrors/     # Definición de errores del dominio
├── DomainEvents/     # Eventos de dominio
├── Entities/         # Entidades del dominio
├── Primitives/       # Tipos primitivos y base
├── Specifications/   # Patrón Specification
└── ValueObjects/     # Objetos de valor

Infrastructure/      # Persistencia de datos e implementación de servicios externos
├── Migrations/       # Migraciones de base de datos
├── Persistence/      # Configuración de EF Core y repositorios
│   ├── Configurations/ # Configuraciones de mapeo
│   ├── Repositories/   # Implementaciones de repositorios
│   └── ValueConverters/ # Convertidores personalizados
├── Services/         # Servicios externos (OpenAI, etc.)
└── DependencyInjection.cs # Configuración de infraestructura

WebAPI/              # Puntos de entrada de la API REST y configuración
├── Controllers/      # Controladores de la API
├── Json/             # Convertidores personalizados
├── Properties/       # Configuraciones del proyecto
├── appsettings.json  # Configuración general
└── Program.cs        # Punto de entrada y configuración

docs/                # Documentación detallada por capas
├── Domain/           # Documentación de dominio
├── Application/      # Documentación de aplicación
├── Infrastructure/   # Documentación de infraestructura
└── WebAPI/           # Documentación de presentación

frontend/            # (Opcional) Interfaz de usuario si existe
```

## Documentación

### Documentación por Capa
- [Domain](./Domain/README.md) - Documentación de la capa de dominio
- [Application](./Application/README.md) - Documentación de la capa de aplicación
- [Infrastructure](./Infrastructure/README.md) - Documentación de la capa de infraestructura
- [WebAPI](./WebAPI/README.md) - Documentación de la capa de presentación

### Documentación Detallada
- [docs/Domain](./docs/Domain/README.md) - Documentación profunda de la capa de dominio
- [docs/Application](./docs/Application/README.md) - Documentación profunda de la capa de aplicación
- [docs/Infrastructure](./docs/Infrastructure/README.md) - Documentación profunda de la capa de infraestructura
- [docs/WebAPI](./docs/WebAPI/README.md) - Documentación profunda de la capa de presentación

### Documentación Técnica Específica
- [Evaluación de Rendimiento](./docs/Infrastructure/evaluacion_rendimiento.md) - Análisis detallado del rendimiento del sistema
- [Escalabilidad en Producción](./docs/Infrastructure/ESCALABILIDAD_PRODUCCION.md) - Análisis de escalabilidad para 3000 usuarios
- [Guía de Migración de Base de Datos](./docs/Infrastructure/GUIA_MIGRACION_DB.md) - Instrucciones para migrar la base de datos
- [Guía de Pruebas con Postman](./docs/Infrastructure/GUIA_PRUEBAS_POSTMAN.md) - Documentación para pruebas de API
- [Recomendaciones de Mejora](./docs/Application/RECOMENDACIONES_MEJORA.md) - Propuestas para mejorar el sistema
- [Evaluación de la Capa de Presentación](./docs/WebAPI/Evaluation.md) - Evaluación detallada de WebAPI
- [Evaluación de la Capa de Infraestructura](./docs/Infrastructure/Evaluation.md) - Evaluación detallada de Infrastructure
- [Resumen de Mejoras en Aplicación](./docs/Application/ImprovementsSummary.md) - Resumen de mejoras implementadas

## Características Especiales

- El sistema soporta 3 cortes de evaluación: inicio, desarrollo y cierre del módulo
- Integración con IA para generación de preguntas personalizadas basadas en respuestas negativas
- Seguimiento de métricas de uso de IA y tokens consumidos
- Sistema de evaluación progresiva que adapta las preguntas según las respuestas
