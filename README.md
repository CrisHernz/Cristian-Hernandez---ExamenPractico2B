# 🏗️ Microservicios con .NET 8 y Docker

## 📋 Tabla de Contenidos

1. [Descripción General](#descripción-general)
2. [Arquitectura del Sistema](#arquitectura-del-sistema)
3. [Estructura del Proyecto](#estructura-del-proyecto)
4. [Componentes del Sistema](#componentes-del-sistema)
5. [Prerrequisitos](#prerrequisitos)
6. [Guía de Ejecución](#guía-de-ejecución)
7. [URLs de Acceso](#urls-de-acceso)
8. [Pruebas de Funcionalidad](#pruebas-de-funcionalidad)
9. [Casos de Prueba de Tolerancia a Fallos](#casos-de-prueba-de-tolerancia-a-fallos)

---

## 📖 Descripción General

Este proyecto implementa una arquitectura de microservicios utilizando **.NET 8** con los siguientes componentes:

- **4 Contenedores Docker** independientes
- **Service Discovery** con Consul para registro automático de servicios
- **API Gateway** con Ocelot como punto de entrada único
- **2 Microservicios** (Empresa y Cliente) con datos en memoria (List)

### Flujo de Comunicación

```
Cliente → API Gateway → Consul (Discovery) → Microservicio
```

---

## 🏛️ Arquitectura del Sistema

```
┌─────────────────────────────────────────────────────────────────┐
│                         CLIENTE                                 │
│                    (Postman/cURL/Browser)                       │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│              🚪 API GATEWAY (Puerto 8080)                       │
│                         Ocelot                                  │
│   • Punto de entrada único                                      │
│   • Enrutamiento dinámico                                       │
│   • Load Balancing                                              │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│              🔍 SERVICE DISCOVERY (Puerto 8500)                 │
│                         Consul                                  │
│   • Registro de servicios                                       │
│   • Health Checks                                               │
│   • Detección de servicios caídos                               │
└─────────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┴───────────────┐
              ▼                               ▼
┌─────────────────────────┐     ┌─────────────────────────┐
│  🏢 API EMPRESA         │     │  👤 API CLIENTE         │
│  Puerto 8087            │     │  Puerto 8085            │
│                         │     │                         │
│  Modelo:                │     │  Modelo:                │
│  • idEmpresa            │     │  • id                   │
│  • nombre               │     │  • nombre               │
│  • ruc                  │     │  • apellido             │
│  • direccion            │     │  • telefono             │
└─────────────────────────┘     └─────────────────────────┘
```

---

## 📁 Estructura del Proyecto

```
Microservicios/
│
├── 📄 docker-compose.yml          # Orquestación de contenedores
├── 📄 Microservicios.sln          # Solución de .NET
├── 📄 README.md                   # Este archivo
│
├── 📂 ApiEmpresa/                 # Microservicio de Empresas
│   ├── 📂 Controllers/
│   │   └── EmpresaController.cs   # Controlador CRUD
│   ├── 📂 Models/
│   │   └── Empresa.cs             # Modelo de datos
│   ├── Program.cs                 # Configuración y registro en Consul
│   ├── appsettings.json           # Configuración
│   ├── Dockerfile                 # Imagen Docker
│   └── ApiEmpresa.csproj          # Proyecto .NET
│
├── 📂 ApiCliente/                 # Microservicio de Clientes
│   ├── 📂 Controllers/
│   │   └── ClienteController.cs   # Controlador CRUD
│   ├── 📂 Models/
│   │   └── Cliente.cs             # Modelo de datos
│   ├── Program.cs                 # Configuración y registro en Consul
│   ├── appsettings.json           # Configuración
│   ├── Dockerfile                 # Imagen Docker
│   └── ApiCliente.csproj          # Proyecto .NET
│
└── 📂 ApiGateway/                 # API Gateway
    ├── Program.cs                 # Configuración de Ocelot
    ├── ocelot.json                # Rutas y configuración de Gateway
    ├── appsettings.json           # Configuración
    ├── Dockerfile                 # Imagen Docker
    └── ApiGateway.csproj          # Proyecto .NET
```

---

## 🧩 Componentes del Sistema

### 1. 🔍 Consul (Service Discovery) - Puerto 8500

| Característica    | Descripción                                          |
| ----------------- | ---------------------------------------------------- |
| **Imagen**        | `consul:1.15`                                        |
| **Función**       | Registro y descubrimiento de servicios               |
| **Health Checks** | Cada 10 segundos verifica el estado de los servicios |
| **UI Web**        | http://localhost:8500                                |

### 2. 🚪 API Gateway (Ocelot) - Puerto 8080

| Característica    | Descripción                                                        |
| ----------------- | ------------------------------------------------------------------ |
| **Framework**     | .NET 8 + Ocelot                                                    |
| **Función**       | Punto de entrada único para todos los microservicios               |
| **Routing**       | Enruta `/api/empresa` y `/api/cliente` a sus respectivos servicios |
| **Load Balancer** | Round Robin                                                        |

### 3. 🏢 API Empresa - Puerto 8087

| Campo       | Tipo   | Descripción          |
| ----------- | ------ | -------------------- |
| `idEmpresa` | int    | Identificador único  |
| `nombre`    | string | Nombre de la empresa |
| `ruc`       | string | RUC de la empresa    |
| `direccion` | string | Dirección física     |

**Endpoints:**
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/empresa` | Listar todas las empresas |
| GET | `/api/empresa/{id}` | Obtener empresa por ID |
| POST | `/api/empresa` | Crear nueva empresa |
| PUT | `/api/empresa/{id}` | Actualizar empresa |
| DELETE | `/api/empresa/{id}` | Eliminar empresa |

### 4. 👤 API Cliente - Puerto 8085

| Campo      | Tipo   | Descripción          |
| ---------- | ------ | -------------------- |
| `id`       | int    | Identificador único  |
| `nombre`   | string | Nombre del cliente   |
| `apellido` | string | Apellido del cliente |
| `telefono` | string | Teléfono de contacto |

**Endpoints:**
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/cliente` | Listar todos los clientes |
| GET | `/api/cliente/{id}` | Obtener cliente por ID |
| POST | `/api/cliente` | Crear nuevo cliente |
| PUT | `/api/cliente/{id}` | Actualizar cliente |
| DELETE | `/api/cliente/{id}` | Eliminar cliente |

---

## ⚙️ Prerrequisitos

Antes de ejecutar el proyecto, asegúrate de tener instalado:

| Software            | Versión Mínima | Comando para verificar     |
| ------------------- | -------------- | -------------------------- |
| Docker              | 20.10+         | `docker --version`         |
| Docker Compose      | 2.0+           | `docker-compose --version` |
| .NET SDK (opcional) | 8.0            | `dotnet --version`         |

---

## 🚀 Guía de Ejecución

### Paso 1: Clonar/Navegar al proyecto

```bash
cd "d:\CURSO\AVANZADAS\Examen 2B\Microservicios"
```

### Paso 2: Construir y levantar todos los contenedores

```bash
docker-compose up --build
```

> ⏱️ La primera vez tardará unos minutos en descargar las imágenes y compilar.

### Paso 3: Verificar que todos los contenedores estén corriendo

```bash
docker-compose ps
```

**Salida esperada:**

```
NAME          STATUS          PORTS
consul        Up (healthy)    8500->8500, 8600->8600/udp
api-gateway   Up              8080->8080
api-empresa   Up              8087->8087
api-cliente   Up              8085->8085
```

### Paso 4: Verificar servicios registrados en Consul

Abre en el navegador: http://localhost:8500

Deberías ver 2 servicios registrados:

- ✅ api-empresa
- ✅ api-cliente

### Comandos útiles adicionales

| Comando                              | Descripción                        |
| ------------------------------------ | ---------------------------------- |
| `docker-compose up -d`               | Ejecutar en segundo plano          |
| `docker-compose down`                | Detener y eliminar contenedores    |
| `docker-compose logs -f`             | Ver logs en tiempo real            |
| `docker-compose logs api-empresa`    | Ver logs de un servicio específico |
| `docker-compose restart api-empresa` | Reiniciar un servicio              |

---

## 🌐 URLs de Acceso

### Acceso Directo (sin Gateway)

| Servicio        | URL                               |
| --------------- | --------------------------------- |
| Consul UI       | http://localhost:8500             |
| API Empresa     | http://localhost:8087/api/empresa |
| API Cliente     | http://localhost:8085/api/cliente |
| Swagger Empresa | http://localhost:8087/swagger     |
| Swagger Cliente | http://localhost:8085/swagger     |

### Acceso via API Gateway (Recomendado)

| Servicio    | URL                               |
| ----------- | --------------------------------- |
| API Empresa | http://localhost:8080/api/empresa |
| API Cliente | http://localhost:8080/api/cliente |

---

## 🧪 Pruebas de Funcionalidad

### 📌 Pruebas con cURL

#### API Empresa

**1. Listar todas las empresas:**

```bash
curl http://localhost:8080/api/empresa
```

**2. Obtener empresa por ID:**

```bash
curl http://localhost:8080/api/empresa/1
```

**3. Crear nueva empresa:**

```bash
curl -X POST http://localhost:8080/api/empresa ^
  -H "Content-Type: application/json" ^
  -d "{\"nombre\":\"Tech Corp\",\"ruc\":\"20123456789\",\"direccion\":\"Av. Tecnologia 100\"}"
```

**4. Actualizar empresa:**

```bash
curl -X PUT http://localhost:8080/api/empresa/1 ^
  -H "Content-Type: application/json" ^
  -d "{\"nombre\":\"Tech Corp Actualizado\",\"ruc\":\"20123456789\",\"direccion\":\"Av. Nueva 200\"}"
```

**5. Eliminar empresa:**

```bash
curl -X DELETE http://localhost:8080/api/empresa/1
```

#### API Cliente

**1. Listar todos los clientes:**

```bash
curl http://localhost:8080/api/cliente
```

**2. Obtener cliente por ID:**

```bash
curl http://localhost:8080/api/cliente/1
```

**3. Crear nuevo cliente:**

```bash
curl -X POST http://localhost:8080/api/cliente ^
  -H "Content-Type: application/json" ^
  -d "{\"nombre\":\"Carlos\",\"apellido\":\"Mendoza\",\"telefono\":\"987654321\"}"
```

**4. Actualizar cliente:**

```bash
curl -X PUT http://localhost:8080/api/cliente/1 ^
  -H "Content-Type: application/json" ^
  -d "{\"nombre\":\"Carlos Updated\",\"apellido\":\"Mendoza\",\"telefono\":\"999888777\"}"
```

**5. Eliminar cliente:**

```bash
curl -X DELETE http://localhost:8080/api/cliente/1
```

---

## 🔥 Casos de Prueba de Tolerancia a Fallos

Estos casos demuestran cómo el sistema maneja la caída de servicios.

### 📋 Caso 1: Caída del Servicio API Empresa

**Objetivo:** Verificar que API Cliente sigue funcionando cuando API Empresa se cae.

**Pasos:**

1. **Verificar que ambos servicios funcionan:**

```bash
curl http://localhost:8080/api/empresa
curl http://localhost:8080/api/cliente
```

2. **Detener el contenedor de API Empresa:**

```bash
docker stop api-empresa
```

3. **Verificar en Consul UI que el servicio está caído:**
   - Ir a http://localhost:8500
   - El servicio `api-empresa` debería aparecer con estado ❌ (critical)

4. **Probar que API Cliente SIGUE funcionando:**

```bash
curl http://localhost:8080/api/cliente
```

- ✅ Debería retornar la lista de clientes normalmente

5. **Probar que API Empresa NO responde:**

```bash
curl http://localhost:8080/api/empresa
```

- ❌ Debería retornar error (servicio no disponible)

6. **Restaurar el servicio:**

```bash
docker start api-empresa
```

7. **Verificar recuperación (esperar ~15 segundos para health check):**

```bash
curl http://localhost:8080/api/empresa
```

- ✅ Debería funcionar nuevamente

---

### 📋 Caso 2: Caída del Servicio API Cliente

**Objetivo:** Verificar que API Empresa sigue funcionando cuando API Cliente se cae.

**Pasos:**

1. **Detener el contenedor de API Cliente:**

```bash
docker stop api-cliente
```

2. **Verificar en Consul UI:**
   - Ir a http://localhost:8500
   - El servicio `api-cliente` debería aparecer con estado ❌ (critical)

3. **Probar que API Empresa SIGUE funcionando:**

```bash
curl http://localhost:8080/api/empresa
```

- ✅ Debería retornar la lista de empresas normalmente

4. **Probar que API Cliente NO responde:**

```bash
curl http://localhost:8080/api/cliente
```

- ❌ Debería retornar error

5. **Restaurar el servicio:**

```bash
docker start api-cliente
```

---

### 📋 Caso 3: Caída de Ambos Microservicios

**Objetivo:** Verificar el comportamiento cuando ambos microservicios caen pero Gateway y Consul siguen activos.

**Pasos:**

1. **Detener ambos servicios:**

```bash
docker stop api-empresa api-cliente
```

2. **Verificar en Consul UI:**
   - Ambos servicios deberían aparecer como ❌ (critical)

3. **El Gateway sigue respondiendo pero sin servicios disponibles:**

```bash
curl http://localhost:8080/api/empresa
curl http://localhost:8080/api/cliente
```

- ❌ Ambos deberían retornar error

4. **Restaurar ambos servicios:**

```bash
docker start api-empresa api-cliente
```

---

### 📋 Caso 4: Reinicio del Service Discovery (Consul)

**Objetivo:** Ver cómo los servicios se re-registran cuando Consul se reinicia.

**Pasos:**

1. **Reiniciar Consul:**

```bash
docker restart consul
```

2. **Esperar 30 segundos para que los servicios se re-registren**

3. **Verificar en Consul UI:**
   - Los servicios deberían volver a aparecer automáticamente

---

### 📋 Caso 5: Prueba de Recuperación Automática

**Objetivo:** Verificar que el sistema se recupera automáticamente.

**Pasos:**

1. **Simular una caída y recuperación:**

```bash
# Detener
docker stop api-empresa

# Esperar 10 segundos
timeout 10

# Iniciar
docker start api-empresa

# Esperar 15 segundos para health check
timeout 15

# Verificar
curl http://localhost:8080/api/empresa
```

2. **Resultado esperado:** El servicio debería estar disponible automáticamente.

---

## 📊 Tabla Resumen de Contenedores

| #   | Contenedor  | Puerto | Imagen         | Dependencias |
| --- | ----------- | ------ | -------------- | ------------ |
| 1   | consul      | 8500   | consul:1.15    | Ninguna      |
| 2   | api-gateway | 8080   | .NET 8 (build) | consul       |
| 3   | api-empresa | 8087   | .NET 8 (build) | consul       |
| 4   | api-cliente | 8085   | .NET 8 (build) | consul       |

---

## 🛠️ Troubleshooting

### El servicio no aparece en Consul

```bash
# Ver logs del servicio
docker-compose logs api-empresa

# Reiniciar el servicio
docker-compose restart api-empresa
```

### Error de conexión al Gateway

```bash
# Verificar que el gateway está corriendo
docker-compose ps api-gateway

# Ver logs del gateway
docker-compose logs api-gateway
```

### Limpiar todo y empezar de nuevo

```bash
docker-compose down -v
docker-compose up --build
```

---

## 👥 Autor

Proyecto de examen - Tecnologías Avanzadas

---

## 📝 Notas Importantes

1. **Los datos son en memoria:** Al reiniciar un contenedor, se pierden los datos creados.
2. **Health Checks:** Consul verifica cada 10 segundos el estado de los servicios.
3. **Tiempo de recuperación:** Después de iniciar un servicio, esperar ~15 segundos para que Consul lo detecte.
4. **Aislamiento:** Cada microservicio corre en su propio contenedor, garantizando independencia.
