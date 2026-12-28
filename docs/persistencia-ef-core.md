# Persistencia con EF Core: por dónde pasa la información

Este documento explica cómo un dato del dominio (por ejemplo un enum) llega a una tabla de SQL Server y vuelve.

## Las piezas

| Pieza | Capa | Qué hace |
|---|---|---|
| **Enum** | Domain | Lista fija de opciones (`TipoRequisito`: `Antiguedad` o `Unidad`) |
| **Entidad** | Domain | Clase que representa una tabla (`Requisito`); sus propiedades son las columnas |
| **Configuración** | Infrastructure | Ficha por tabla: nombre, claves, campos obligatorios, restricciones y cómo guardar cada tipo |
| **AppDbContext** | Infrastructure | Puerta de entrada a la base de datos; tiene un `DbSet` por cada tabla |
| **Migración** | Infrastructure | Instrucciones generadas que crean o cambian las tablas |
| **SQL Server** | Externo | Donde viven las tablas y los datos |

## Recorrido: de la clase a la tabla

```mermaid
flowchart LR
    subgraph Domain["Domain (reglas del negocio)"]
        E["Enum<br/>TipoRequisito"] -->|"lo usa la propiedad Tipo"| N["Entidad<br/>Requisito"]
    end
    subgraph Infra["Infrastructure (habla con la BD)"]
        C["Configuración<br/>RequisitoConfiguration"]
        X["AppDbContext"]
        M["Migración"]
    end
    N -->|"la configuración la nombra: IEntityTypeConfiguration of Requisito"| C
    C -->|"ApplyConfigurationsFromAssembly"| X
    X -->|"dotnet ef migrations add"| M
    M -->|"dotnet ef database update"| S[("SQL Server<br/>tabla Requisito")]
```

1. El enum se define en `Domain/Enums`.
2. La entidad lo usa como propiedad (`TipoRequisito Tipo`).
3. La configuración nombra la entidad (`IEntityTypeConfiguration<Requisito>`) y señala la propiedad con `r => r.Tipo`; EF Core descubre solo que es un enum.
4. El `AppDbContext` carga todas las configuraciones con `ApplyConfigurationsFromAssembly`.
5. La migración lee el contexto y genera las instrucciones para crear la tabla.
6. `database update` ejecuta esas instrucciones en SQL Server.

## Viaje de ida y vuelta de un dato

```mermaid
sequenceDiagram
    participant App as Tu código C#
    participant EF as EF Core
    participant DB as SQL Server
    App->>EF: guarda Requisito con Tipo = TipoRequisito.Antiguedad
    EF->>EF: HasConversion a string: enum pasa a texto
    EF->>DB: INSERT con Tipo = 'Antiguedad'
    DB-->>EF: fila guardada
    App->>EF: pide los requisitos
    EF->>DB: SELECT
    DB-->>EF: Tipo = 'Antiguedad'
    EF->>EF: convierte el texto de vuelta a enum
    EF-->>App: Requisito con Tipo = TipoRequisito.Antiguedad
```

## Por qué guardar los enums como texto

Sin conversión, EF Core guarda el número de la opción (0, 1, 2). Con `HasConversion<string>()` guarda su nombre. Así la tabla se lee sin consultar el código:

| Id | Descripcion | Tipo | Operador | Valor |
|---|---|---|---|---|
| 1 | Al menos 1 año de antigüedad | Antiguedad | MayorOIgual | 1 |
| 2 | No pertenecer a Biblioteca | Unidad | NoPertenece | 1 |

## Decisiones de diseño

- **Tablas en singular** (`Unidad`, `Pool`), como en `modelo-datos.md`, con `ToTable("...")`.
- **Reglas dentro de SQL Server** con `HasCheckConstraint`: ingreso no anterior al nacimiento, cierre posterior a la apertura, cupos mayores que 0 y término no anterior al inicio (una actividad puede durar un solo día). Son la tercera capa de protección, después de la pantalla y del dominio.
- **Borrado restringido** (`DeleteBehavior.Restrict`): no se puede borrar una unidad con funcionarios ni un pool con actividades.
- **Requisito único** por combinación de tipo, operador y valor (índice único).
- **Clave compuesta** en `ActividadRequisito`: la pareja (actividad, requisito) identifica cada fila.

## Conexión a SQL Server sin exponer la clave

La cadena de conexión lleva la clave del usuario `sa`, así que **no se escribe en ningún archivo del repositorio**. Se guarda en los *secretos de usuario* de .NET, que viven en el computador de quien desarrolla:

```powershell
dotnet user-secrets init --project src/PoolActividades.Api
dotnet user-secrets set "ConnectionStrings:PoolActividades" '<cadena de conexión>' --project src/PoolActividades.Api
```

Al repositorio solo sube el `UserSecretsId` del `.csproj`, que identifica la carpeta de secretos y no es una clave. La Api registra el contexto con `AddDbContext<AppDbContext>` y lee la cadena con `GetConnectionString("PoolActividades")`.

## Migraciones y datos semilla

| Paso | Comando (desde la raíz del repo) |
|---|---|
| Crear una migración | `dotnet ef migrations add <Nombre> --project src/PoolActividades.Infrastructure --startup-project src/PoolActividades.Api` |
| Aplicarla a la base | `dotnet ef database update --project src/PoolActividades.Infrastructure --startup-project src/PoolActividades.Api` |

- La migración `Inicial` crea las 9 tablas; `Semilla` inserta datos de ejemplo (`Persistence/Seed/SeedData.cs`, llamado desde `OnModelCreating`).
- `AppDbContextModelSnapshot.cs` es la foto del modelo actual: EF la compara con las entidades para generar solo la diferencia en la próxima migración.
- `__EFMigrationsHistory` es la tabla donde EF anota qué migraciones ya aplicó.
- Quien clone el repositorio obtiene la base completa con un solo `database update`.