# Plantilla Monolítica con .NET Core

Plantilla para crear aplicaciones monolíticas con .NET 8.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Instalación

### Generar el paquete local

La versión se toma del `<Version>` en `Condominio.Monolitica.Web.csproj`. Para
especificar una versión sin modificar el archivo, usa `-p:Version`:

> Los comandos usan `x.x.x` como marcador de versión — reemplázalo por la versión real (ej: `1.1.6`, `2.0.0`, etc.).

```bash
# Usa la versión del csproj
dotnet pack -o ./nupkg -c Release

# O fuerza una versión específica (útil para releases locales)
dotnet pack -o ./nupkg -c Release -p:Version=x.x.x
```

### Desde el .nupkg local

```bash
dotnet new install ./nupkg/Monolitica.Condominio.x.x.x.nupkg
```

### Desde la carpeta del proyecto (desarrollo)

```bash
dotnet new install /ruta/a/CondominioMonolitica
```

## Desinstalación

```bash
# Si se instaló desde la carpeta del proyecto
dotnet new uninstall ruta\a\CondominioMonolitica

# Si se instaló desde el .nupkg
dotnet new uninstall Monolitica.Condominio
```

## Actualización

Después de hacer cambios y regenerar el paquete:

```bash
dotnet pack -o ./nupkg -c Release -p:Version=x.x.x         # regenera .nupkg

# Desinstalar la versión anterior (según cómo se instaló)
dotnet new uninstall ruta/a/CondominioMonolitica              # desde carpeta
# o
dotnet new uninstall Monolitica.Condominio                    # desde .nupkg

dotnet new install ./nupkg/Monolitica.Condominio.x.x.x.nupkg # instala la nueva
```

## Uso

```bash
dotnet new monolitica-condominio -n MiApp -o ./MiApp
```

### Parámetros

| Parámetro | Tipo | Default | Descripción |
|-----------|------|---------|-------------|
| `useAzureAd` | bool | `true` | Usa Azure AD (`true`) o cookie auth simple (`false`). ⚠️ El modo cookie auth no verifica contraseña — solo para desarrollo/demo. Ver `docs/ARCHITECTURE.md` sección de seguridad. |
| `dbProvider` | choice | `mysql` | Proveedor de BD: `mysql`, `sqlserver`, o `inmemory` |
| `appTitle` | string | `Mi Aplicación` | Título de la aplicación |
| `defaultRoleName` | string | `Admin` | Nombre del rol por defecto en el seed |
| `defaultUserName` | string | `admin` | Usuario admin por defecto |
| `defaultUserEmail` | string | `admin@domain.com` | Email del usuario admin |
| `defaultUserFirstName` | string | `Admin` | Nombre del usuario admin |
| `defaultUserLastName` | string | `User` | Apellido del usuario admin |
| `auditRetentionDays` | int | `90` | Días de retención de logs de auditoría |
| `allowedHosts` | string | `*` | Hosts permitidos (CORS) |

### Configurar base de datos

La cadena de conexión se configura mediante **User Secrets** (desarrollo) o variables de entorno:

```bash
cd MiApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=MiApp;User=root;Password=;"
```

O mediante variable de entorno:

```bash
export Condominio__ConnectionStrings__DefaultConnection="Server=..."
```

### Ejemplos

```bash
# App con SQL Server, cookie auth y seed personalizado
dotnet new monolitica-condominio -n MiApp -o ./MiApp --useAzureAd false --dbProvider sqlserver --defaultUserName "superadmin" --defaultUserEmail "admin@miempresa.com"

# App con MySQL, Azure AD, sin Serilog
dotnet new monolitica-condominio -n MiApp -o ./MiApp --useSerilog false

# App en memoria para desarrollo (no necesita cadena de conexión)
dotnet new monolitica-condominio -n MiApp -o ./MiApp --dbProvider inmemory

# App con retención de audit logs de 180 días
dotnet new monolitica-condominio -n MiApp -o ./MiApp --auditRetentionDays 180
```

## Personalización

Antes de usar la aplicación, reemplaza estos elementos con los de tu empresa:

| Elemento | Ubicación | Descripción |
|----------|-----------|-------------|
| Logo | `wwwroot/images/logo.svg` | Edita el SVG o reemplázalo por tu propio logo (recomendado: PNG/SVG de 32×32px con fondo transparente) |
| Título | Parámetro `--appTitle` | Se pasa al crear el proyecto: `dotnet new monolitica-condominio --appTitle "Mi Empresa"` |

## Documentación del proyecto

| Documento | Para quién | Descripción |
|---|---|---|---|
| [`CHANGELOG.md`](CHANGELOG.md) | Consumidores del condominio | Historial de cambios entre versiones del condominio. |
| [`LICENSE`](LICENSE) | Consumidores del condominio | Licencia MIT — uso libre con atribución. |
| [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) | Desarrolladores y agentes IA | Convenciones, reglas y decisiones arquitectónicas. Si usas asistentes de IA para generar código, indícales que lean este archivo primero. |
| [`docs/NEW_MODULE_GUIDE.md`](docs/NEW_MODULE_GUIDE.md) | Desarrolladores | Tutorial paso a paso con código condominio para agregar una nueva entidad de negocio siguiendo el patrón del proyecto. |

## Estructura

```
Controllers/     → Controladores MVC (thin controllers)
Data/            → AppDbContext, migraciones
Domain/          → Entidades (Models)
Filters/         → Filtros (PermissionFilter)
Mappings/        → Mappers (Riok.Mapperly)
Middleware/      → Middleware (EnsureSession, CSP)
Repositories/    → Repositorios (patrón Repository)
Services/        → Servicios (patrón Result<T>)
ViewModels/      → ViewModels
Views/           → Vistas Razor
```

## Tecnologías

- .NET 8
- Entity Framework Core
- MySQL / SQL Server / InMemory
- Riok.Mapperly
- Serilog
- Prometheus
- Azure AD / Cookie Auth
- Rate Limiting
- CSP con nonce
- Dependabot (actualización automática de NuGet, ver `.github/dependabot.yml`)
- MIT License
