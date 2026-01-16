# Microservicios .NET 8 - Documentación Técnica

## 📋 Descripción del Proyecto

Sistema de microservicios desarrollado en .NET 8 que implementa una arquitectura distribuida con tres servicios independientes: **Usuarios**, **Pedidos** y **Pagos**. Cada servicio expone una API REST básica para monitoreo y estado del sistema.

## 🏗️ Arquitectura

### Principios Aplicados

- **Clean Architecture**: Separación de responsabilidades por capas
- **Principio de Responsabilidad Única (SRP)**: Cada componente tiene una única responsabilidad
- **Microservicios Independientes**: Cada servicio puede desplegarse y escalarse de forma independiente
- **API REST**: Comunicación mediante HTTP/JSON


## 📁 Estructura del Proyecto

```
prueba_backend/
├── docker-compose.yml
├── README.md
│
├── ServicioUsuarios/
│   ├── Controllers/
│   │   ├── HealthController.cs
│   │   └── StatusController.cs
│   ├── Models/
│   │   ├── HealthResponse.cs
│   │   └── StatusResponse.cs
│   ├── Dockerfile
│   ├── Program.cs
│   └── ServicioUsuarios.csproj
│
├── ServicioPedidos/
│   ├── Controllers/
│   │   ├── HealthController.cs
│   │   └── StatusController.cs
│   ├── Models/
│   │   ├── HealthResponse.cs
│   │   └── StatusResponse.cs
│   ├── Dockerfile
│   ├── Program.cs
│   └── ServicioPedidos.csproj
│
└── ServicioPagos/
    ├── Controllers/
    │   ├── HealthController.cs
    │   └── StatusController.cs
    ├── Models/
    │   ├── HealthResponse.cs
    │   └── StatusResponse.cs
    ├── Dockerfile
    ├── Program.cs
    └── ServicioPagos.csproj
```

## 🚀 Requisitos Previos

- **Docker**: Versión 20.10 o superior
- **Docker Compose**: Versión 2.0 o superior
- **.NET 8 SDK**: (Opcional, solo para desarrollo local)

## ⚙️ Instalación y Configuración

### 1. Clonar o acceder al proyecto

```bash
cd /prueba_backend
```

### 2. Levantar los servicios

```bash
# Construir imágenes y levantar contenedores
docker compose up -d --build
```

### 3. Verificar que los servicios están corriendo

```bash
docker compose ps
```

Deberías ver 5 contenedores:
- `servicio-usuarios`
- `servicio-pedidos`
- `servicio-pagos`
- `postgres-db`
- `mongodb`

## 🔌 Endpoints de la API

### Servicio Usuarios (Puerto 5001)

#### GET /api/health
Verifica el estado de salud del servicio.

**Respuesta:**
```json
{
  "status": "healthy",
  "service": "ServicioUsuarios",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### GET /api/status
Obtiene información detallada del estado del servicio.

**Respuesta:**
```json
{
  "status": "running",
  "service": "ServicioUsuarios",
  "version": "1.0.0",
  "environment": "Development",
  "timestamp": "2026-01-15T10:30:00Z"
}
```

### Servicio Pedidos (Puerto 5002)

#### GET /api/health
```json
{
  "status": "healthy",
  "service": "ServicioPedidos",
  "timestamp": "2026-01-15T10:30:00Z"
}
```

#### GET /api/status
```json
{
  "status": "running",
  "service": "ServicioPedidos",
  "version": "1.0.0",
  "environment": "Development",
  "timestamp": "2026-01-15T10:30:00Z"
}
```

### Servicio Pagos (Puerto 5003)

#### GET /api/health
```json
{
  "status": "healthy",
  "service": "ServicioPagos",
  "timestamp": "2026-01-15T10:30:00Z"
}
```

#### GET /api/status
```json
{
  "status": "running",
  "service": "ServicioPagos",
  "version": "1.0.0",
  "environment": "Development",
  "timestamp": "2026-01-15T10:30:00Z"
}
```

## 🧪 Pruebas

### Usando cURL

```bash
# Health Check - Usuarios
curl http://localhost:5001/api/health

# Status - Usuarios
curl http://localhost:5001/api/status

# Health Check - Pedidos
curl http://localhost:5002/api/health

# Status - Pedidos
curl http://localhost:5002/api/status

# Health Check - Pagos
curl http://localhost:5003/api/health

# Status - Pagos
curl http://localhost:5003/api/status
```

### Usando el Navegador

- **Swagger Usuarios**: http://localhost:5001/swagger
- **Swagger Pedidos**: http://localhost:5002/swagger
- **Swagger Pagos**: http://localhost:5003/swagger

### Endpoints Directos

- http://localhost:5001/api/health
- http://localhost:5001/api/status
- http://localhost:5002/api/health
- http://localhost:5002/api/status
- http://localhost:5003/api/health
- http://localhost:5003/api/status

## 🐳 Docker

### Construcción de Imágenes

Cada servicio tiene su propio `Dockerfile` que:
1. Usa la imagen base de .NET 8 SDK para compilar
2. Restaura dependencias NuGet
3. Compila el proyecto en modo Release
4. Publica la aplicación
5. Usa la imagen runtime de .NET 8 para ejecutar

### Docker Compose

El archivo `docker-compose.yml` define:

- **3 Servicios .NET**: Usuarios, Pedidos, Pagos
- **PostgreSQL**: Base de datos relacional (puerto 5432)
  - Usuario: `root`
  - Contraseña: `1234`
  - Base de datos: `multitenancy_db`
- **MongoDB**: Base de datos NoSQL (puerto 27017)
  - Usuario: `root`
  - Contraseña: `1234`

### Comandos Útiles

```bash
# Levantar servicios en segundo plano
docker compose up -d

# Ver logs de todos los servicios
docker compose logs -f

# Ver logs de un servicio específico
docker compose logs -f servicio-usuarios

# Detener servicios
docker compose down

# Detener y eliminar volúmenes
docker compose down -v

# Reconstruir un servicio específico
docker compose up -d --build servicio-usuarios

# Ver estado de contenedores
docker compose ps
```

## 📊 Monitoreo y Logs

### Ver Logs en Tiempo Real

```bash
# Todos los servicios
docker compose logs -f

# Servicio específico
docker compose logs -f servicio-usuarios
docker compose logs -f servicio-pedidos
docker compose logs -f servicio-pagos
```

### Verificar Estado de Contenedores

```bash
docker compose ps
```

## 🗄️ Bases de Datos

### PostgreSQL

- **Host**: `localhost` (desde fuera del contenedor) o `postgres` (desde dentro)
- **Puerto**: `5432`
- **Usuario**: `root`
- **Contraseña**: `1234`
- **Base de datos**: `multitenancy_db`

### MongoDB

- **Host**: `localhost` (desde fuera del contenedor) o `mongodb` (desde dentro)
- **Puerto**: `27017`
- **Usuario**: `root`
- **Contraseña**: `1234`

## 🔧 Configuración

### Variables de Entorno

Los servicios se configuran mediante variables de entorno en `docker-compose.yml`:

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Development
  - ASPNETCORE_URLS=http://+:8080
```

### Puertos

- **Servicio Usuarios**: `5001:8080`
- **Servicio Pedidos**: `5002:8080`
- **Servicio Pagos**: `5003:8080`
- **PostgreSQL**: `5432:5432`
- **MongoDB**: `27017:27017`

## 📦 Dependencias

### Servicios .NET 8

- `Microsoft.AspNetCore.OpenApi` (v8.0.0)
- `Swashbuckle.AspNetCore` (v6.5.0)

## 🏛️ Arquitectura de Código

### Clean Architecture

Cada servicio sigue una estructura limpia:

```
Controllers/     → Capa de Presentación (HTTP)
Models/          → Capa de Dominio (DTOs/Entidades)
Program.cs       → Configuración y Startup
```

### Principios Aplicados

1. **Single Responsibility Principle (SRP)**: Cada clase tiene una única responsabilidad
2. **Separation of Concerns**: Separación clara entre capas
3. **DRY (Don't Repeat Yourself)**: Uso de modelos reutilizables
4. **Clean Code**: Código legible y mantenible

## 🐛 Troubleshooting

### Los servicios no inician

```bash
# Ver logs de errores
docker compose logs

# Verificar que los puertos no estén en uso
netstat -tulpn | grep -E '5001|5002|5003|5432|27017'
```

### Error de conexión a base de datos

- Verificar que PostgreSQL/MongoDB estén corriendo: `docker compose ps`
- Verificar credenciales en `docker-compose.yml`

### Reconstruir desde cero

```bash
docker compose down -v
docker compose up -d --build
```

## 📝 Notas de Desarrollo

- Los servicios están configurados para desarrollo (`ASPNETCORE_ENVIRONMENT=Development`)
- Swagger está habilitado solo en desarrollo
- No hay persistencia real implementada (solo estructura básica)
- Los endpoints `/health` y `/status` no requieren autenticación

## 🔐 Seguridad

**⚠️ IMPORTANTE**: Este proyecto está configurado para desarrollo. Para producción:

- Cambiar contraseñas por defecto
- Implementar autenticación/autorización
- Usar HTTPS
- Configurar variables de entorno seguras
- Implementar rate limiting
- Configurar CORS apropiadamente

## 📄 Licencia

Este proyecto es de uso educativo/demostrativo.

## 👥 Autor

Desarrollado como parte de un proyecto de microservicios en .NET 8.

---

**Última actualización**: 2024
