# Entity Framework Migrations para ApplicationDbContext

Crear migraciones de Entity Framework para todas las tablas definidas en la clase `ApplicationDbContext`.

## Descripción General

Este prompt guía a través del proceso de crear y aplicar migraciones de Entity Framework Core para todas las entidades mapeadas en `ApplicationDbContext`, incluyendo:
- Promotions
- PromotionConfigure
- MethodPayment
- Bank
- ProductCategory
- Province
- Country
- Locality
- User

Las migraciones capturan los cambios en el modelo de datos y permiten versionarlos en la base de datos.

## Prerequisitos

- .NET 6 SDK instalado
- Entity Framework Core CLI instalado
- Base de datos configurada en `appsettings.json`
- No hay migraciones previas creadas (initial migration)

## Step 1: Verificar la Configuración de la Base de Datos

Asegúrate de que la cadena de conexión esté correctamente configurada en `appsettings.json` o en las variables de entorno. Verifica que:
- La conexión sea accesible
- Las credenciales sean correctas
- La base de datos destino sea la esperada

## Step 2: Crear la Migración Inicial

Ejecuta el comando para crear la migración inicial que capturará todas las entidades definidas en `ApplicationDbContext`:

```bash
dotnet ef migrations add InitialCreate --project src/StoreMovie.Api.Infrastructure --startup-project src/StoreMovie.Api
```

Este comando:
- Analiza todas las entidades en `ApplicationDbContext`
- Compara con el estado actual de la base de datos
- Genera un archivo de migración con todas las operaciones necesarias

## Step 3: Revisar la Migración Generada

Abre el archivo de migración creado en `src/StoreMovie.Api.Infrastructure/Persistence/Migrations/[Timestamp]_InitialCreate.cs` y verifica:
- Que todas las tablas estén incluidas
- Que las columnas correspondan a las propiedades de las entidades
- Que las relaciones entre tablas sean correctas
- Que las configuraciones en `OnModelCreating` se reflejen adecuadamente

## Step 4: Aplicar la Migración a la Base de Datos

Ejecuta el comando para aplicar la migración a la base de datos:

```bash
dotnet ef database update --project src/StoreMovie.Api.Infrastructure --startup-project src/StoreMovie.Api
```

Este comando:
- Crea la base de datos si no existe
- Crea todas las tablas definidas en la migración
- Registra la migración en la tabla `__EFMigrationsHistory`

## Step 5: Validar la Migración

Verifica que la migración se haya aplicado correctamente:
- Conecta a la base de datos usando SQL Server Management Studio o tu herramienta preferida
- Confirma que todas las tablas existan
- Verifica que la estructura de columnas sea correcta
- Revisa que las claves primarias y extranjeras estén configuradas

## Step 6: Documentar los Cambios

- Agrega un comentario en el archivo de migración explicando las tablas creadas
- Actualiza la documentación del proyecto si es necesario
- Confirma los cambios en el control de versiones
