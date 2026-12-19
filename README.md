# Products API — Bootcamp CLT

API REST para la gestión de productos, desarrollada con C# y .NET 10 como proyecto final del bootcamp.

El proyecto implementa Clean Architecture y CQRS, persistencia de datos con PostgreSQL, contenedores Docker, despliegue en Kubernetes, observabilidad y automatización mediante CI/CD.

## Tecnologías

- C# y .NET 10
- ASP.NET Core Minimal API
- Clean Architecture y CQRS
- MediatR y FluentValidation
- Entity Framework Core
- PostgreSQL
- Code First y Fluent API
- OpenAPI y Scalar
- Serilog y Seq
- Docker
- Kubernetes y Minikube
- Helm
- GitHub Actions

## Arquitectura

La aplicación está organizada en cuatro capas, separando las reglas de negocio de las tecnologías utilizadas.

| Capa | Responsabilidad |
|---|---|
| Domain | Entidades, reglas de negocio y contratos de persistencia. |
| Application | Commands, Queries, Handlers, DTOs, validaciones y coordinación de casos de uso. |
| Infrastructure | Persistencia, implementación de repositorios, Entity Framework Core y migraciones. |
| Presentation | Endpoints, configuración, documentación, logging y manejo de errores. |

### Estructura del proyecto

```text
MinimalAPI-CQRS-BootcampCLT/
├── .github/
│   └── workflows/
│       └── ci-cd.yml
├── helm/
│   ├── products-api/
│   │   ├── templates/
│   │   │   ├── configmap.yaml
│   │   │   ├── deployment.yaml
│   │   │   └── service.yaml
│   │   ├── Chart.yaml
│   │   └── values.yaml
│   └── seq-values.yaml
├── src/
│   ├── MinimalAPI.Domain/
│   ├── MinimalAPI.Application/
│   ├── MinimalAPI.Infrastructure/
│   └── MinimalAPI.Presentation/
├── .dockerignore
├── .env.example
├── .gitignore
├── Dockerfile
├── MinimalAPI-CQRS-BootcampCLT.slnx
└── README.md
```

## Decisiones de diseño

| Decisión | Justificación |
|---|---|
| Clean Architecture | Desacoplar las reglas de negocio y los casos de uso de las tecnologías utilizadas. |
| CQRS | Separar las operaciones de lectura y escritura según sus responsabilidades. |
| MediatR | Desacoplar los endpoints de los Handlers y facilitar la implementación de comportamientos transversales. |
| Repositorios separados | Utilizar mecanismos adecuados para las operaciones de lectura y escritura. |
| DTOs | Separar el contrato de la API de las entidades del dominio. |
| Encapsulamiento | Proteger el estado de las entidades e impedir modificaciones directas desde otras clases. |
| FluentValidation | Validar los datos de entrada antes de ejecutar los casos de uso. |
| ValidationBehavior | Centralizar la ejecución de los validadores mediante el pipeline de MediatR. |
| Global Exception Handler | Centralizar el manejo de excepciones y estandarizar las respuestas HTTP. |
| EF Core Code First | Definir el modelo de persistencia desde el código y administrar sus cambios mediante migraciones. |
| Fluent API | Mantener las configuraciones de persistencia fuera de las entidades del dominio. |
| Docker Multistage | Separar la compilación de la ejecución y reducir el tamaño de la imagen final. |
| Kubernetes | Administrar el despliegue y mantener la disponibilidad de los contenedores de la API. |
| Helm | Parametrizar y reutilizar las configuraciones del despliegue. |
| ConfigMaps y Secrets | Separar las configuraciones y credenciales del código fuente. |
| Serilog y Seq | Generar, centralizar y consultar registros estructurados de la aplicación. |
| Self-hosted Runner | Automatizar el despliegue en el entorno local de Minikube. |

### Implementación del patrón Mediator

Este proyecto utiliza MediatR 12.5.0.

Elegi MediatR 12.5.0 porque es la última versión anterior al cambio de modelo de licenciamiento y mantiene la licencia Apache 2.0. Permite utilizarla gratuitamente, incluso en proyectos comerciales, sin adquirir una clave de licencia.

Se eligió esta librería para simplificar la resolución de Handlers, aprovechar la inyección de dependencias y centralizar las validaciones mediante un Pipeline Behavior.

Esta decisión permite mantener la separación de responsabilidades propuesta por CQRS sin necesidad de desarrollar una implementación propia del patrón Mediator.

### Flujo de una solicitud

```text
Cliente
   │
   ▼
Endpoint (Presentation)
   │
   ▼
MediatR
   │
   ▼
ValidationBehavior
   │
   ▼
Command / Query Handler (Application)
   │
   ├── Entidad y reglas de negocio (Domain)
   │
   ▼
Repositorio (Infrastructure)
   │
   ▼
Entity Framework Core
   │
   ▼
PostgreSQL
```

## Funcionalidades

- Crear productos.
- Consultar todos los productos.
- Buscar productos por nombre.
- Consultar productos por identificador.
- Actualizar completamente un producto.
- Actualizar parcialmente un producto.
- Eliminar productos.
- Validar los datos de entrada.
- Impedir nombres de productos duplicados.
- Configurar externamente el stock mínimo permitido.
- Centralizar el manejo de errores y los registros de la aplicación.

## Reglas de negocio

- El nombre del producto es obligatorio y no puede superar los 100 caracteres.
- La descripción es opcional y no puede superar los 500 caracteres.
- El precio debe ser mayor que cero.
- El stock no puede ser negativo.
- El stock mínimo permitido se establece mediante configuración externa.
- No se permiten nombres duplicados, independientemente de las mayúsculas y minúsculas.
- Las fechas de creación y modificación son administradas por la aplicación.
- Las fechas se almacenan en UTC.

## Endpoints

| Método | Ruta | Operación | Respuesta exitosa |
|---|---|---|---|
| POST | /v1/api/products | Crear producto | 201 Created |
| GET | /v1/api/products | Consultar productos | 200 OK |
| GET | /v1/api/products/{id} | Consultar por ID | 200 OK |
| PUT | /v1/api/products/{id} | Actualización completa | 200 OK |
| PATCH | /v1/api/products/{id} | Actualización parcial | 200 OK |
| DELETE | /v1/api/products/{id} | Eliminar producto | 204 No Content |

La consulta de productos admite un filtro opcional por nombre:

```http
GET /v1/api/products?search=teclado
```

La documentación interactiva se encuentra disponible mediante Scalar en el entorno Development.

## Requisitos previos

- SDK de .NET 10.
- PostgreSQL.
- Docker Desktop.
- Minikube.
- kubectl.
- Helm.
- Git.

Los comandos de esta guía están preparados para PowerShell.

Es necesario configurar PostgreSQL y aplicar las migraciones antes de ejecutar la aplicación mediante Docker o Kubernetes.

## Ejecución local

### 1. Clonar el repositorio

```powershell
git clone https://github.com/victornuneez/MinimalAPI-CQRS-BootcampCLT.git
cd MinimalAPI-CQRS-BootcampCLT
```

### 2. Configurar PostgreSQL

Crear una base de datos llamada `products_db`.

Configurar la cadena de conexión mediante User Secrets, reemplazando las credenciales por las correspondientes al entorno local:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=products_db;Username=postgres;Password=TU_CONTRASENA" --project src/MinimalAPI.Presentation
```

### 3. Aplicar las migraciones

Instalar dotnet-ef si todavía no está disponible:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Restaurar las dependencias:

```powershell
dotnet restore
```

Aplicar las migraciones:

```powershell
dotnet ef database update --project src/MinimalAPI.Infrastructure --startup-project src/MinimalAPI.Presentation -- --environment Development
```

### 4. Ejecutar la aplicación

```powershell
dotnet run --project src/MinimalAPI.Presentation --launch-profile https
```

Acceder a Scalar:

https://localhost:7160/scalar/v1

## Docker

La aplicación utiliza un Dockerfile multistage.

La primera etapa utiliza el SDK de .NET para restaurar las dependencias, compilar y publicar la solución. La segunda etapa utiliza únicamente el runtime de ASP.NET Core para ejecutar la aplicación publicada.

### 1. Configurar las variables de entorno

Copiar `.env.example` a `.env`:

```powershell
Copy-Item .env.example .env
```

Configurar las credenciales de PostgreSQL en el archivo `.env`.

Se utiliza `host.docker.internal` para acceder al servidor PostgreSQL que se ejecuta en la máquina anfitriona.

### 2. Construir la imagen

```powershell
docker build -t products-api:1.1 .
```

### 3. Ejecutar el contenedor

```powershell
docker run --rm --name products-api -p 127.0.0.1:8080:9090 --env-file .env products-api:1.1
```

Acceder a Scalar:

http://localhost:8080/scalar/v1

Detener el contenedor con Ctrl+C antes de utilizar el mismo puerto para acceder al despliegue de Kubernetes.

## Kubernetes y Helm

La aplicación se despliega en un clúster local de Kubernetes administrado por Minikube, utilizando Docker como driver.

Products API y Seq se ejecutan dentro del clúster, mientras que PostgreSQL se ejecuta en la máquina anfitriona.

El acceso a ambos servicios se realiza mediante port-forward.

El proyecto utiliza un despliegue local, no un servicio de alojamiento en la nube.

### Componentes del despliegue

| Componente | Responsabilidad |
|---|---|
| Deployment | Administrar los Pods y mantener la cantidad de réplicas configuradas. |
| Service | Proporcionar un punto de acceso estable a los Pods de la API. |
| ConfigMap | Almacenar configuraciones no sensibles. |
| Secret | Proporcionar las credenciales de conexión a PostgreSQL. |
| Helm | Gestionar y parametrizar los recursos de Kubernetes. |

### 1. Iniciar Minikube

```powershell
minikube start --driver=docker
```

### 2. Cargar la imagen en Minikube

Utilizar la imagen construida anteriormente con Docker:

```powershell
minikube image load products-api:1.1
```

### 3. Crear el namespace

```powershell
kubectl --context=minikube create namespace products
```

### 4. Configurar el Secret

Crear un archivo privado `.env.k8s` con el siguiente contenido, reemplazando las credenciales:

```dotenv
ConnectionStrings__DefaultConnection=Host=host.minikube.internal;Port=5432;Database=products_db;Username=postgres;Password=TU_CONTRASENA
```

Crear el Secret:

```powershell
kubectl --context=minikube create secret generic products-api-secret --from-env-file=.env.k8s -n products
```

El servidor PostgreSQL del equipo debe estar activo y aceptar conexiones desde Minikube.

### 5. Desplegar la API mediante Helm

```powershell
helm upgrade --install products-api ./helm/products-api --kube-context minikube -n products --wait --timeout 3m
```

### 6. Verificar el despliegue

```powershell
kubectl --context=minikube get deployment,pods,services,configmaps -n products
```

El Pod de Products API debe encontrarse en estado `Running` y listo para recibir peticiones.

### 7. Acceder a la API

```powershell
kubectl --context=minikube port-forward service/products-api 8080:80 -n products
```

Mantener abierta la terminal que ejecuta el port-forward.

Acceder a Scalar:

http://localhost:8080/scalar/v1

Consultar productos:

http://localhost:8080/v1/api/products

## Observabilidad con Serilog y Seq

Serilog genera registros estructurados de los acontecimientos de la aplicación y los envía a la consola y al servidor Seq cuando este se encuentra configurado.

Seq centraliza los registros y permite consultarlos y filtrarlos desde una interfaz web.

### Niveles de registro

| Nivel | Utilización |
|---|---|
| Information | Solicitudes procesadas correctamente. |
| Warning | Solicitudes inválidas y respuestas HTTP 4xx. |
| Error | Excepciones y errores internos HTTP 5xx. |

Los registros HTTP incluyen propiedades estructuradas como:

- Application.
- RequestMethod.
- RequestPath.
- StatusCode.
- Elapsed.

### 1. Crear el namespace de observabilidad

```powershell
kubectl --context=minikube create namespace logging
```

### 2. Configurar las credenciales de Seq

Crear un archivo privado `.env.seq` con la contraseña del administrador:

```dotenv
password=TU_CONTRASENA_SEQ
```

Crear el Secret:

```powershell
kubectl --context=minikube create secret generic seq-admin-password-secret --from-env-file=.env.seq -n logging
```

### 3. Instalar Seq mediante Helm

Agregar el repositorio oficial:

```powershell
helm repo add datalust https://helm.datalust.co
helm repo update
```

Instalar Seq:

```powershell
helm upgrade --install seq datalust/seq --version 2026.2.1 -f ./helm/seq-values.yaml --kube-context minikube -n logging --wait --timeout 5m
```

Seq utiliza un volumen persistente para conservar los registros.

### 4. Acceder a Seq

Desde otra terminal:

```powershell
kubectl --context=minikube port-forward service/seq 5342:80 -n logging
```

Interfaz de Seq:

http://localhost:5342

### 5. Consultar los registros

Filtrar los eventos correspondientes a Products API:

```text
Application = 'ProductsAPI'
```

Filtrar advertencias:

```text
Application = 'ProductsAPI' and @Level = 'Warning'
```

Filtrar errores:

```text
Application = 'ProductsAPI' and @Level = 'Error'
```

## Stock mínimo configurable

El stock mínimo permitido se establece mediante configuraciones externas, sin necesidad de modificar el código fuente.

| Entorno | Stock mínimo |
|---|---|
| Ejecución local | 3 |
| Helm por defecto | 1 |
| Despliegue automatizado mediante CI/CD | 5 |

La aplicación obtiene esta configuración mediante `ProductSettings`.

Los validadores de creación y actualización utilizan el valor configurado para comprobar el stock proporcionado por el cliente.

Kubernetes proporciona esta configuración mediante el ConfigMap y la variable de entorno:

```text
ProductSettings__MinimumStock
```

Es posible modificar el valor sin recompilar la aplicación ni construir una nueva imagen Docker.

```powershell
helm upgrade products-api ./helm/products-api --kube-context minikube -n products --reuse-values --set config.minimumStock=5
```

La opción `--reuse-values` permite conservar las configuraciones existentes del despliegue, incluida la etiqueta de la imagen utilizada.

Reiniciar los Pods para que obtengan la configuración actualizada:

```powershell
kubectl --context=minikube rollout restart deployment/products-api -n products
```

Verificar el resultado:

```powershell
kubectl --context=minikube rollout status deployment/products-api -n products
```

## CI/CD

El proyecto implementa un pipeline de integración y despliegue continuo mediante GitHub Actions.

El workflow se encuentra en:

```text
.github/workflows/ci-cd.yml
```

Se activa mediante un push a la rama main o manualmente desde GitHub Actions.

### Flujo de automatización

```text
Push a GitHub
      │
      ▼
Integración continua (GitHub Runner)
      │
      ├── Descargar código fuente
      ├── Configurar .NET
      ├── Restaurar dependencias
      ├── Compilar solución
      └── Validar Helm Chart
      │
      ▼
Despliegue continuo (Self-hosted Runner)
      │
      ├── Construir imagen Docker
      ├── Cargar imagen en Minikube
      ├── Desplegar mediante Helm
      ├── Verificar imagen y configuración
      └── Ejecutar Smoke Test HTTP
      │
      ▼
Products API desplegada en Kubernetes
```

### Integración continua (CI)

Se ejecuta en una máquina Ubuntu proporcionada por GitHub.

1. Obtiene el código fuente.
2. Configura .NET 10.
3. Restaura las dependencias.
4. Compila la solución en modo Release.
5. Valida el Helm Chart mediante helm lint.

### Despliegue continuo (CD)

Se ejecuta en un Self-hosted Runner de Windows, debido a que el entorno de despliegue se encuentra en la máquina local.

El Job de despliegue depende de la ejecución exitosa del Job de integración continua.

1. Verifica Docker, Minikube, Helm y el Secret de PostgreSQL.
2. Construye una imagen Docker con una etiqueta única basada en el commit y la ejecución del workflow.
3. Carga la imagen en Minikube.
4. Actualiza el despliegue mediante Helm.
5. Establece el stock mínimo en 5.
6. Verifica el estado del Deployment.
7. Comprueba la imagen desplegada y el stock mínimo configurado.
8. Ejecuta un Smoke Test HTTP dentro del clúster.

### Requisitos del despliegue automatizado

Para reproducir CD es necesario:

- Configurar un Environment llamado `local` en GitHub.
- Registrar un Self-hosted Runner Windows x64.
- Asignar al Runner la etiqueta `products-local`.
- Mantener Docker Desktop y Minikube activos.
- Tener PostgreSQL configurado y las migraciones aplicadas.
- Tener Seq instalado y los Secrets correspondientes creados.
- Mantener el Runner activo para recibir trabajos.

El Self-hosted Runner permite que GitHub Actions ejecute el proceso de despliegue en la máquina que aloja el clúster local.

### Evidencia del pipeline

El proceso de integración y despliegue continuo fue ejecutado y verificado exitosamente.

[Ejecución exitosa de GitHub Actions](https://github.com/victornuneez/MinimalAPI-CQRS-BootcampCLT/actions/runs/50522678678)

La ejecución incluye la construcción de la imagen Docker, el despliegue en Kubernetes, la verificación de la configuración y una respuesta HTTP 200 obtenida desde el interior del clúster.

## Verificación funcional

Las operaciones de la API fueron verificadas mediante Scalar.

| Escenario | Respuesta esperada |
|---|---|
| Consultar todos los productos | 200 OK |
| Consultar un producto existente | 200 OK |
| Consultar productos mediante un filtro | 200 OK |
| Consultar productos sin coincidencias | 200 OK con una lista vacía |
| Crear un producto válido | 201 Created |
| Crear un producto con nombre duplicado | 400 Bad Request |
| Crear un producto con precio inválido | 400 Bad Request |
| Enviar un stock inferior al mínimo configurado | 400 Bad Request |
| Consultar un producto inexistente | 404 Not Found |
| Actualizar completamente un producto | 200 OK |
| Actualizar parcialmente un producto | 200 OK |
| Eliminar un producto existente | 204 No Content |
| Eliminar un producto inexistente | 404 Not Found |
| Error interno de la aplicación | 500 Internal Server Error |

### Ejemplo de creación de un producto

```http
POST /v1/api/products
Content-Type: application/json
```

```json
{
  "name": "Teclado mecánico",
  "description": "Teclado con conexión USB",
  "price": 250000,
  "stock": 10
}
```

### Ejemplo de actualización parcial

```http
PATCH /v1/api/products/1
Content-Type: application/json
```

```json
{
  "price": 275000
}
```

### Verificación del stock mínimo en Kubernetes

Con el stock mínimo establecido en 5 mediante CI/CD:

- Una solicitud válida de creación con stock de 4 debe devolver HTTP 400.
- Una solicitud válida de creación con stock de 5 debe devolver HTTP 201.
- Una actualización parcial que no modifica el stock no debe ejecutar la validación específica de ese campo.

## Seguridad

Las credenciales se configuran mediante User Secrets, variables de entorno y Secrets de Kubernetes.

Los archivos `.env`, `.env.k8s` y `.env.seq` no deben subirse al repositorio.

El Dockerfile utiliza un usuario sin privilegios de administrador para ejecutar la aplicación.

El manejador global de excepciones evita exponer los detalles de errores internos al cliente.

El Self-hosted Runner se utiliza con fines académicos para el despliegue local. Debe mantenerse activo únicamente cuando sea necesario ejecutar trabajos de confianza.

## Autor

**Víctor Núñez Ayala**

Proyecto académico desarrollado como parte del Bootcamp de Desarrollo de APIs con .NET de CLT.

GitHub: https://github.com/victornuneez
