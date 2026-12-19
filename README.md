# Products API — Bootcamp CLT

API REST para la gestión de productos, desarrollada con C# y .NET 10 como proyecto final del bootcamp.

## Tecnologías

- ASP.NET Core Minimal API
- Clean Architecture y CQRS
- MediatR y FluentValidation
- Entity Framework Core, PostgreSQL y Fluent API
- OpenAPI y Scalar
- Serilog y Seq
- Docker
- Kubernetes, Minikube y Helm
- GitHub Actions

## Arquitectura

| Capa | Responsabilidad |
|---|---|
| Domain | Entidades y reglas de negocio. |
| Application | Commands, Queries, Handlers, DTOs y validaciones. |
| Infrastructure | Persistencia, repositorios y Entity Framework Core. |
| Presentation | Endpoints, configuración, documentación y manejo de errores. |

## Endpoints

| Método | Ruta | Operación |
|---|---|---|
| POST | /v1/api/products | Crear producto |
| GET | /v1/api/products | Consultar productos |
| GET | /v1/api/products/{id} | Consultar por ID |
| PUT | /v1/api/products/{id} | Actualización completa |
| PATCH | /v1/api/products/{id} | Actualización parcial |
| DELETE | /v1/api/products/{id} | Eliminar producto |

## Requisitos previos

- SDK de .NET 10
- PostgreSQL
- Docker Desktop
- Minikube
- kubectl
- Helm
- Git

Los comandos de esta guía están preparados para PowerShell.

## Ejecución local

Clonar el repositorio:

```powershell
git clone https://github.com/victornuneez/MinimalAPI-CQRS-BootcampCLT.git
cd MinimalAPI-CQRS-BootcampCLT
```

Crear una base de datos PostgreSQL llamada `products_db`.

Configurar la cadena de conexión mediante User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=products_db;Username=postgres;Password=TU_CONTRASENA" --project src/MinimalAPI.Presentation
```

Instalar dotnet-ef si todavía no está disponible:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Restaurar dependencias y aplicar las migraciones:

```powershell
dotnet restore
dotnet ef database update --project src/MinimalAPI.Infrastructure --startup-project src/MinimalAPI.Presentation -- --environment Development
```

Ejecutar la API:

```powershell
dotnet run --project src/MinimalAPI.Presentation --launch-profile https
```

Scalar: https://localhost:7160/scalar/v1

## Docker

Copiar `.env.example` a `.env` y configurar las credenciales de PostgreSQL.

```powershell
Copy-Item .env.example .env
docker build -t products-api:1.1 .
docker run --rm --name products-api -p 127.0.0.1:8080:9090 --env-file .env products-api:1.1
```

Scalar: http://localhost:8080/scalar/v1

## Kubernetes y Helm

Iniciar Minikube y cargar la imagen:

```powershell
minikube start --driver=docker
minikube image load products-api:1.1
kubectl --context=minikube create namespace products
```

Crear un archivo privado `.env.k8s` con el siguiente contenido,
reemplazando las credenciales:

```dotenv
ConnectionStrings__DefaultConnection=Host=host.minikube.internal;Port=5432;Database=products_db;Username=postgres;Password=TU_CONTRASENA
```

Crear el Secret:

```powershell
kubectl --context=minikube create secret generic products-api-secret --from-env-file=.env.k8s -n products
```

El servidor PostgreSQL del equipo debe estar activo y aceptar
conexiones desde Minikube.

Desplegar la API:

```powershell
helm upgrade --install products-api ./helm/products-api --kube-context minikube -n products --wait --timeout 3m
```

Acceder a la API:

```powershell
kubectl --context=minikube port-forward service/products-api 8080:80 -n products
```

Scalar: http://localhost:8080/scalar/v1

## Observabilidad con Serilog y Seq

Crear el namespace logging:

```powershell
kubectl --context=minikube create namespace logging
```

Crear un archivo privado `.env.seq` con la contraseña del
administrador de Seq:

```dotenv
password=TU_CONTRASENA_SEQ
```

Crear el Secret e instalar Seq mediante su Helm Chart oficial:

```powershell
kubectl --context=minikube create secret generic seq-admin-password-secret --from-env-file=.env.seq -n logging
helm repo add datalust https://helm.datalust.co
helm repo update
helm upgrade --install seq datalust/seq --version 2026.2.1 -f ./helm/seq-values.yaml --kube-context minikube -n logging --wait --timeout 5m
```

Acceder a Seq desde otra terminal:

```powershell
kubectl --context=minikube port-forward service/seq 5342:80 -n logging
```

Interfaz: http://localhost:5342

Filtrar los eventos de la aplicación:

```text
Application = 'ProductsAPI'
```

## Stock mínimo configurable

El stock mínimo se controla mediante configuraciones externas:

- Ejecución local: 3.
- Helm por defecto: 1.
- Despliegue automatizado mediante CI/CD: 5.

Es posible modificarlo sin recompilar la aplicación:

```powershell
helm upgrade products-api ./helm/products-api --kube-context minikube -n products --set config.minimumStock=5
kubectl --context=minikube rollout restart deployment/products-api -n products
kubectl --context=minikube rollout status deployment/products-api -n products
```

## CI/CD

El workflow se activa con un push a main o manualmente desde GitHub Actions.

CI se ejecuta en una máquina Ubuntu proporcionada por GitHub:

1. Obtiene el código fuente.
2. Configura .NET 10.
3. Restaura dependencias.
4. Compila la solución.
5. Valida el Helm Chart.

CD se ejecuta en un Self-hosted Runner de Windows:

1. Construye una imagen Docker con una etiqueta única.
2. Carga la imagen en Minikube.
3. Actualiza el despliegue mediante Helm.
4. Configura y verifica el stock mínimo.
5. Realiza un Smoke Test HTTP.

Para reproducir CD es necesario configurar un Environment `local`,
registrar un Runner Windows x64 con la etiqueta `products-local`
y preparar previamente PostgreSQL, Minikube, Seq y los Secrets.

El Runner debe estar activo para recibir trabajos de despliegue.

## Seguridad

Las credenciales se configuran mediante User Secrets, variables
de entorno y Secrets de Kubernetes.

Los archivos `.env`, `.env.k8s` y `.env.seq` no deben subirse
al repositorio.

