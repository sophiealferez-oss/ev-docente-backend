# Guía de Ejecución

## Requisitos
- Docker y Docker Compose instalados
- API Key de OpenAI

## Pasos

### 1. Configurar variables de entorno
```bash
cp .env.example .env
```

Editar `.env` con tus credenciales:
```env
POSTGRES_PASSWORD=tu_password_seguro
OPENAI_API_KEY=sk-tu-api-key
```

### 2. Ejecutar
```bash
docker-compose up -d
```

### 3. Verificar
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Health check: http://localhost:5000/health

## Comandos útiles

```bash
# Ver logs
docker-compose logs -f api

# Detener servicios
docker-compose down

# Reiniciar
docker-compose restart

# Reconstruir (después de cambios en código)
docker-compose up -d --build
```

## Variables opcionales

| Variable | Default | Descripción |
|----------|---------|-------------|
| `SWAGGER_ENABLED` | `true` | Habilitar Swagger UI |
| `DATABASE_AUTO_MIGRATE` | `true` | Ejecutar migraciones automáticamente |
| `CORS_ORIGIN_1` | `http://localhost:5173` | Origen CORS permitido |
