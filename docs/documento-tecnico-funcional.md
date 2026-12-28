# MoviesStoreApi: documento técnico y funcional

| Dato | Valor |
|---|---|
| Producto | MoviesStoreApi, backend de una tienda de películas y series por suscripción |
| Versión del documento | 1.8 (Fase 3 implementada) |
| Fecha | 27/12/2026 |
| Estado | Fases 1 y 2 y la administración de cuentas implementadas. Fase 3 implementada: pasos 3.1 a 3.8 |
| Clientes | MoviesStoreWeb (React) y MoviesStoreMobile (Ionic/Angular) |

## 1. Objetivo y alcance

MoviesStoreApi expone el catálogo de películas y series, las cuentas de usuario, la configuración comercial (bancos, países, medios de pago, categorías) y las promociones. La Fase 3 suma lo que le falta para ser un servicio de streaming por suscripción:

- **Consumo:** perfiles por cuenta, *Mi lista*, progreso y *Seguir viendo*, valoraciones y reseñas, y acceso a la reproducción.
- **Comercio:** planes de suscripción, cotización con promociones vigentes, alta, renovación y cancelación de la suscripción, y registro de pagos.

Este documento describe la arquitectura y las convenciones vigentes, el estado de las fases anteriores y el diseño funcional y técnico de la Fase 3.

## 2. Arquitectura y convenciones

### 2.1 Stack

| Componente | Detalle |
|---|---|
| Plataforma | .NET 6 (C# 10), `Nullable` e `ImplicitUsings` activos en todos los proyectos |
| Arquitectura | Clean Architecture: Domain, Application, Infrastructure, WebUI |
| Aplicación | CQRS con MediatR, FluentValidation, AutoMapper (`IMapFrom<T>` y `ProjectTo`) |
| Persistencia | EF Core 6 code first sobre SQL Server (`ApplicationDbContext`, configuraciones `IEntityTypeConfiguration<T>`) |
| Identidad | ASP.NET Core Identity (`ApplicationUser`, Id `string`), JWT con claims de rol, roles `Administrator` y `Consumer` |
| Tests | xUnit, FluentAssertions, Moq y EF InMemory con el AutoMapper real (ver `CatalogTestBase`) |

### 2.2 Capas y flujo de una petición

1. El controlador de `WebUI/Areas/<Área>/Controllers` hereda de `ApiControllerBase` y solo envía el comando o la consulta con `Mediator.Send`.
2. El pipeline de MediatR ejecuta los behaviours de `Application/Common/Behaviours`: logging, autorización (`[Authorize]` de Application), validación (FluentValidation), rendimiento y excepciones no controladas.
3. El handler usa `IApplicationDbContext` y los servicios de `Common/Interfaces` (`IIdentityService`, `ICurrentUserService`, `IDateTime`, `IBlobStorageGateway`).
4. `ApplicationDbContext.SaveChangesAsync` completa la auditoría de `AuditableEntity` y publica los eventos de dominio.
5. `ApiExceptionFilterAttribute` traduce las excepciones: `ValidationException` → 400, `UnauthorizedAccessException` → 401, `ForbiddenAccessException` y `AccountInactiveException` → 403, `NotFoundException` → 404, otras → 500.

### 2.3 Convenciones de código

Estas reglas salen del código existente y se aplican igual en la Fase 3:

- **Lenguaje.** C# 10: no hay `record`, `required` ni constructores primarios (son de C# 11 y 12). Comandos, consultas y DTO son clases `sealed` con propiedades `{ get; set; }`; las entidades usan `Id { get; private set; }` con `[Key]` y `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]`.
- **Namespaces** file-scoped, que siguen la carpeta.
- **Inyección.** Constructores con campos `private readonly` y `?? throw new ArgumentNullException(nameof(...))`.
- **Idioma.** Identificadores, rutas, mensajes de error y nombres de tests en inglés. Comentarios XML y comentarios de código en español.
- **Errores.** Excepciones, no Result pattern: `NotFoundException(name, key)`, `ValidationException` con `ValidationFailure`, `ForbiddenAccessException`. Los mensajes de reglas de negocio son constantes `public const string ...Message` en el handler o en una clase `*Rules`.
- **Autorización.** El atributo `[Authorize]` (o `[Authorize(Roles = Roles.Administrator)]`) va en el comando o la consulta de Application, no en el controlador.
- **Estructura.** `Areas/<X>Application/<Y><X>/{Commands,Queries,Dto,Common}/<Acción>/`. Por ejemplo, `CatalogApplication/GenreCatalog/Commands/CreateGenre/`.
- **Respuestas.** Listas cortas en `GenericObjectDto<T>` (propiedad `List`); listas largas en `PaginatedList<T>` con `PageNumber` y `PageSize` (1 a 100). Los `POST` de alta devuelven `201` con el `Guid`, los `DELETE` devuelven `204` y los `PUT` devuelven el DTO actualizado.
- **Reglas reutilizables.** Extensiones de `IQueryable` como `PromotionValidityExtensions.ValidOn(date)` y `CatalogAccessExtensions.IsCatalogAdministratorAsync`.

## 3. Estado actual (Fases 1 y 2 y cuentas)

| Módulo | Rutas | Notas |
|---|---|---|
| Autenticación | `api/auth/token`, `api/auth/users` (alias `~/get/token` para Mobile) | JWT con roles |
| Cuentas | `api/users` (registro, `signin`, `GET`, `GET me`, `GET {id}`, `PUT {id}/status`) | Estados Active, Blocked y Disabled; las cuentas no activas reciben 401 o 403 |
| Géneros | `api/catalog/genres` | Nombre único sin distinguir mayúsculas |
| Personas y créditos | `api/catalog/people`, `api/catalog/contents/{id}/credits` | Actor, director, guionista, productor |
| Películas | `api/catalog/movies` | `Content` TPH, discriminador `ContentType` |
| Series | `api/catalog/series`, `api/catalog/seasons`, `api/catalog/episodes` | Serie → temporadas → episodios |
| Contenidos | `api/catalog/contents` (navegación paginada, publicar, borrar) | Los no administradores solo ven contenido publicado |
| Archivos multimedia | `api/catalog/media-assets` | Video, tráiler, subtítulo o audio de una película o un episodio |
| Configuración | `api/configuration/banks`, `api/configuration/countries` | Medios de pago y categorías sin endpoint |
| Promociones | `api/promotions` (CRUD, vigencia, `valid`, `valid/by-sale`) | Líneas por medio de pago, banco y categoría, con descuento y cuotas |

## 4. Fase 3: descripción funcional

### 4.1 Actores

| Actor | Rol | Qué hace en la Fase 3 |
|---|---|---|
| Visitante | Sin sesión | Consulta los planes y las valoraciones de un contenido |
| Consumidor | `Consumer` | Gestiona sus perfiles, se suscribe, paga, arma su lista, mira y valora |
| Administrador | `Administrator` | Gestiona los planes y consulta suscripciones y pagos de todas las cuentas |

### 4.2 Casos de uso

| Código | Caso de uso | Actor |
|---|---|---|
| CU-01 | Crear, editar, listar y borrar perfiles de la cuenta | Consumidor |
| CU-02 | Agregar o quitar un contenido de *Mi lista* y ver la lista de un perfil | Consumidor |
| CU-03 | Registrar el progreso de reproducción de una película o un episodio | Consumidor |
| CU-04 | Ver *Seguir viendo* y el historial de un perfil | Consumidor |
| CU-05 | Valorar (1 a 5) y reseñar un contenido; borrar la valoración | Consumidor |
| CU-06 | Ver el promedio y las reseñas de un contenido | Visitante |
| CU-07 | Obtener los archivos para reproducir una película o un episodio | Consumidor con suscripción vigente |
| CU-08 | Ver los planes activos | Visitante |
| CU-09 | Cotizar un plan con medio de pago, banco y cuotas (aplica la mejor promoción vigente) | Consumidor |
| CU-10 | Suscribirse a un plan pagando el primer período | Consumidor |
| CU-11 | Renovar la suscripción pagando un período más | Consumidor |
| CU-12 | Cancelar la renovación (el acceso sigue hasta el fin del período pagado) | Consumidor |
| CU-13 | Ver la propia suscripción y el historial de pagos | Consumidor |
| CU-14 | Crear, editar, desactivar y borrar planes | Administrador |
| CU-15 | Consultar suscripciones y pagos con filtros | Administrador |
| CU-16 | Listar los medios de pago | Consumidor y administrador |

### 4.3 Reglas de negocio

**Perfiles**

- **RN-01.** Una cuenta puede tener tantos perfiles como indique el `MaxProfiles` del plan de su suscripción vigente. Sin suscripción vigente se permite **un** perfil, para que el consumidor pueda armar su lista antes de pagar. El límite se aplica al crear: los perfiles que ya existen se conservan aunque la suscripción venza o el plan permita menos.
- **RN-02.** El nombre del perfil es obligatorio (máximo 50 caracteres) y único dentro de la cuenta, sin distinguir mayúsculas ni espacios al inicio y al final, igual que `GenreNameRules`.
- **RN-03.** Cada perfil tiene una clasificación máxima (`MaxAgeRating`). Un perfil infantil (`IsKids`) no puede superar `Plus7`.
- **RN-04.** Un perfil solo es accesible por la cuenta que lo creó. Si el perfil es de otra cuenta, la API responde 404, igual que si no existiera, para no revelar su existencia.
- **RN-05.** Al borrar un perfil se borran su lista, su progreso y sus valoraciones.

**Consumo**

- **RN-06.** Solo se puede agregar a la lista, registrar progreso, valorar o reproducir contenido **publicado** cuya clasificación no supere la del perfil. Un contenido inexistente o sin publicar responde 404, como en el catálogo; uno publicado con clasificación mayor que la del perfil responde 400. *Mi lista*, *Seguir viendo* y el historial ocultan, sin borrarlo, lo que dejó de estar disponible.
- **RN-07.** Agregar a *Mi lista* un contenido que ya está en la lista no es un error (operación idempotente).
- **RN-08.** El progreso guarda la posición en segundos (entre 0 y la duración). Un contenido queda **visto** cuando la posición llega al 90 % de la duración. Si se vuelve a reproducir desde antes, deja de estar visto.
- **RN-09.** En una serie, el progreso se registra por episodio y se asocia a la serie. *Seguir viendo* muestra, por contenido, el último episodio o la película sin terminar, ordenados por la última reproducción. No propone el episodio siguiente al terminar uno.
- **RN-10.** Un perfil tiene una sola valoración por contenido, que se actualiza al valorar de nuevo. La reseña es opcional (máximo 2000 caracteres).
- **RN-11.** Para reproducir hace falta una suscripción vigente. Se entregan los archivos activos y los videos con calidad hasta el `MaxQuality` del plan; si todos los videos superan esa calidad, la respuesta no trae ninguno. Si el perfil ya terminó el contenido, se retoma desde el principio.

**Comercio**

- **RN-12.** Un plan tiene un código único, un precio mayor que 0, una moneda (ISO 4217, por defecto `ARS`), un período de facturación en meses (1, 3, 6 o 12), la calidad máxima y la cantidad de perfiles.
- **RN-13.** Un plan con suscripciones o pagos (también rechazados) no se borra: se desactiva. Un plan inactivo no admite altas ni renovaciones, y las suscripciones vigentes lo conservan hasta su vencimiento.
- **RN-14.** Una cuenta tiene como máximo una suscripción **vigente**: hoy está dentro del período pagado (`CurrentPeriodEnd` ≥ hoy, comparando por día como `PromotionValidityExtensions`).
- **RN-15.** El precio se calcula sobre el plan y la **mejor línea de promoción vigente** que aplique al medio de pago, al banco y a la categoría de producto del plan (una línea vacía aplica a todos). La mejor línea es la de mayor descuento; si empatan, la de menor interés. Si no se indica banco, no aplican las líneas de un banco.
- **RN-16.** Se permite pagar en 1 cuota siempre. Para más cuotas, solo compiten las líneas que permiten esa cantidad (`DuesQuanty` es el máximo de cuotas); si no hay ninguna, responde 400. El interés por cuotas se calcula sobre el precio con descuento y no se cobra en 1 cuota.
- **RN-17.** Los importes se redondean a 2 decimales (`MidpointRounding.AwayFromZero`).
- **RN-18.** Todo intento de pago queda registrado con su resultado. Si el pago se rechaza, no se crea ni se extiende la suscripción y la API responde 400. Si llegan dos altas a la vez, solo una crea la suscripción; el pago aprobado de la otra queda registrado sin suscripción (`SubscriptionId` nulo) y responde 400.
- **RN-19.** Renovar extiende `CurrentPeriodEnd` en un período del plan desde el fin vigente o, si ya venció, desde hoy. Al renovar se vuelve a activar la renovación si estaba cancelada. Se cobra el precio actual del plan. Dos renovaciones simultáneas suman dos períodos.
- **RN-20.** Cancelar solo apaga la renovación: el acceso sigue hasta `CurrentPeriodEnd`. No hay reintegros en la Fase 3.

## 5. Fase 3: diseño técnico

### 5.1 Enumeraciones

Archivo nuevo `Domain/Enums/CommerceEnums.cs`, con el estilo de `AccountEnums.cs`:

| Enum | Valores | Uso |
|---|---|---|
| `SubscriptionStatus` | `Active = 1`, `Canceled = 2` | `Canceled` = no renueva; la vigencia la da la fecha (RN-14) |
| `PaymentStatus` | `Approved = 1`, `Rejected = 2` | Resultado del intento de pago |

Se reutilizan `AgeRating` y `MediaQuality` de `CatalogEnums.cs`.

### 5.2 Entidades de consumo

Ubicación: `Domain/Entities/Consumption`.

**AccountProfile** (`AuditableEntity`), tabla `Profiles`. Se llama `AccountProfile` y no `Profile` para no chocar con `AutoMapper.Profile`, que usan los DTO con mapeo; el `DbSet` y la tabla se llaman `Profiles`.

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `AccountId` | `string` | FK a `AspNetUsers` (450), obligatorio |
| `Name` | `string` | 50, obligatorio, único por cuenta |
| `AvatarUrl` | `string?` | 1000, http/https (`UrlValidationExtensions`) |
| `IsKids` | `bool` | Limita `MaxAgeRating` a `Plus7` |
| `MaxAgeRating` | `AgeRating` | Por defecto `Plus18` |
| `Language` | `string?` | 10, idioma preferido de audio y subtítulos |

**WatchlistItem** (`AuditableEntity`), tabla `WatchlistItems`. PK compuesta (`ProfileId`, `ContentId`), como `ContentGenre`; `DateCreated` es la fecha de agregado.

| Propiedad | Tipo | Reglas |
|---|---|---|
| `ProfileId` | `Guid` | FK a `AccountProfile`, borrado en cascada |
| `ContentId` | `Guid` | FK a `Content`, borrado en cascada |

**WatchProgress** (`AuditableEntity`), tabla `WatchProgresses`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `ProfileId` | `Guid` | FK a `AccountProfile`, cascada |
| `ContentId` | `Guid` | Película, o la serie del episodio. FK a `Content`, cascada |
| `EpisodeId` | `Guid?` | Obligatorio si el contenido es una serie; FK a `Episode` (`ClientCascade`, como `MediaAsset`) |
| `PositionSeconds` | `int` | Entre 0 y `DurationSeconds` |
| `DurationSeconds` | `int` | Mayor que 0 |
| `Completed` | `bool` | `PositionSeconds >= 90 %` de la duración |
| `LastWatchedAt` | `DateTime` | `IDateTime.Now` en cada actualización |

Índice único (`ProfileId`, `ContentId`, `EpisodeId`) con `HasFilter(null)`. EF Core le agrega por defecto el filtro `[EpisodeId] IS NOT NULL` a los índices únicos con columnas nulables, y eso dejaría sin control de duplicados al progreso de las películas. Índice (`ProfileId`, `LastWatchedAt`) para *Seguir viendo*.

**ContentRating** (`AuditableEntity`), tabla `ContentRatings`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `ProfileId` | `Guid` | FK a `AccountProfile`, cascada |
| `ContentId` | `Guid` | FK a `Content`, cascada |
| `Score` | `int` | 1 a 5 |
| `Review` | `string?` | 2000 |

Índice único (`ProfileId`, `ContentId`).

### 5.3 Entidades de comercio

Ubicación: `Domain/Entities/Commerce`.

**SubscriptionPlan** (`AuditableEntity`), tabla `SubscriptionPlans`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `Code` | `string` | 20, único, en mayúsculas (ej. `BASIC`) |
| `Name` | `string` | 100, obligatorio |
| `Description` | `string?` | 500 |
| `Price` | `decimal(18,2)` | Mayor que 0 |
| `Currency` | `string` | 3, por defecto `ARS` |
| `BillingPeriodMonths` | `int` | 1, 3, 6 o 12 |
| `MaxQuality` | `MediaQuality` | Calidad máxima de video |
| `MaxProfiles` | `int` | 1 a 5 |
| `ProductCategoryId` | `Guid?` | FK a `ProductCategory`; une el plan con las líneas de promoción por categoría |
| `Active` | `bool` | Solo los activos admiten altas |

**Subscription** (`AuditableEntity`), tabla `Subscriptions`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `AccountId` | `string` | FK a `AspNetUsers` (450), `Restrict`: la cuenta no se borra |
| `PlanId` | `Guid` | FK a `SubscriptionPlan`, `Restrict` |
| `Status` | `SubscriptionStatus` | `Active` o `Canceled` |
| `StartDate` | `DateTime` | Día del primer pago, sin hora |
| `CurrentPeriodEnd` | `DateTime` | Último día con acceso. Token de concurrencia, para las renovaciones simultáneas |
| `CanceledAt` | `DateTime?` | Fecha de la cancelación de la renovación |

Índice (`AccountId`, `CurrentPeriodEnd`) e índice único (`AccountId`, `StartDate`), que impide dos altas simultáneas (RN-14). La regla de vigencia va en `Areas/CommerceApplication/Common/SubscriptionValidityExtensions.CurrentOn(date)`, con el mismo criterio por día que `PromotionValidityExtensions.ValidOn`.

**Payment** (`AuditableEntity`), tabla `Payments`

| Propiedad | Tipo | Reglas |
|---|---|---|
| `Id` | `Guid` | PK |
| `AccountId` | `string` | FK a `AspNetUsers` (450), `Restrict`: la cuenta no se borra |
| `SubscriptionId` | `Guid?` | Nulo si el pago del alta se rechazó; FK `Restrict` |
| `PlanId` | `Guid` | FK `Restrict` |
| `MethodPaymentId` | `Guid` | FK a `MethodPayment` (reutilizado), `Restrict` |
| `BankId` | `Guid?` | FK a `Bank` (reutilizado), `Restrict` |
| `PromotionConfigureId` | `Guid?` | Línea de promoción aplicada (reutilizada), `SetNull` |
| `Price` | `decimal(18,2)` | Precio del plan al momento del pago |
| `DiscountPercentage` | `decimal(5,2)` | 0 si no hay promoción |
| `DiscountAmount` | `decimal(18,2)` | |
| `Dues` | `int` | Cantidad de cuotas |
| `InterestPercentage` | `decimal(5,2)` | |
| `InterestAmount` | `decimal(18,2)` | |
| `Total` | `decimal(18,2)` | `Price - DiscountAmount + InterestAmount` |
| `Currency` | `string` | 3 |
| `Status` | `PaymentStatus` | |
| `GatewayReference` | `string?` | 100, referencia de la pasarela |
| `PeriodStart`, `PeriodEnd` | `DateTime` | Período que paga |

Índices (`AccountId`, `DateCreated`) y (`Status`).

### 5.4 Cambios en piezas existentes

| Pieza | Cambio | Motivo |
|---|---|---|
| `IApplicationDbContext` y `ApplicationDbContext` | `DbSet` de `Profiles`, `WatchlistItems`, `WatchProgresses`, `ContentRatings`, `SubscriptionPlans`, `Subscriptions`, `Payments` | Nuevas tablas |
| `IPaymentGateway` (nuevo, en `Common/Interfaces`) | `Task<(Result Result, string? Reference)> ChargeAsync(PaymentCharge charge, CancellationToken cancellationToken)` | Aísla la pasarela, igual que `IBlobStorageGateway`. Devuelve una tupla con `Result`, como `IIdentityService.CreateUserAsync` |
| `SimulatedPaymentGateway` (nuevo, en `Infrastructure/Services`) | Aprueba todos los cobros y genera una referencia | No hay pasarela real en la Fase 3 |
| `IIdentityService` | `GetUserNamesAsync` y `SearchUserIds` | Mostrar y buscar el usuario en la consulta de suscripciones (CU-15) |
| `MethodPaymentDto` | Pasa a `public sealed`, mapea desde `MethodPayment` (hoy dice `IMapFrom<Bank>`), suma `Id` | Hoy el DTO no se puede usar |
| Handlers `DeleteEpisode`, `DeleteSeason` y `DeleteContent` | Borran el progreso de los episodios antes de borrar el episodio, la temporada o la serie, igual que los `MediaAssets` | El FK al episodio es `ClientCascade`: sin esto, SQL Server bloquea el borrado (verificado) |
| `GetMediaAssetByOwnerQuery` y `GetMovieByIdQuery` (`MovieDto.MediaAssets`) | Para los no administradores, devuelve solo tráileres; los videos, subtítulos y audios se entregan por la reproducción | Sin esto, las URL de video son públicas y la suscripción no protege nada (ver sección 7) |
| `UpdateWatchProgressCommandHandler` | La resolución de la película o de la serie del episodio pasa a `ContentAvailabilityExtensions.GetPlayableContentAsync` | La comparten el progreso y la reproducción |

### 5.5 Estructura de carpetas

```
Domain/
  Entities/Consumption/   AccountProfile, WatchlistItem, WatchProgress, ContentRating
  Entities/Commerce/      SubscriptionPlan, Subscription, Payment
  Enums/CommerceEnums.cs

Application/Areas/ConsumptionApplication/
  Common/                     ProfileAccessExtensions (RN-04),
                              ContentAvailabilityExtensions (RN-06)
  ProfileConsumption/
    Commands/                 CreateProfile, UpdateProfile, DeleteProfile
    Queries/GetAll/           GetProfileAllQuery
    Common/                   IProfileCommand, ProfileCommandValidator,
                              ProfileCommandExtensions, ProfileNameRules
    Dto/                      ProfileDto
  WatchlistConsumption/
    Commands/                 AddWatchlistItem, DeleteWatchlistItem
    Queries/GetAll/           GetWatchlistAllQuery
  WatchProgressConsumption/
    Commands/                 UpdateWatchProgress
    Queries/                  GetContinueWatching, GetAllPagination (historial)
    Dto/                      WatchProgressDto
  RatingConsumption/
    Commands/                 UpdateContentRating, DeleteContentRating
    Queries/                  GetByFilters, GetAllPagination, GetRatingSummary
    Dto/                      ContentRatingDto, RatingSummaryDto
  PlaybackConsumption/
    Queries/, Dto/            GetPlayback, PlaybackDto

Application/Areas/CommerceApplication/
  Common/                     SubscriptionValidityExtensions, SubscriptionPaymentExtensions,
                              PaymentQuote, PaymentQuoteCalculator, PaymentQuoteExtensions,
                              IPaymentCommand, PaymentCommandValidator
  PlanCommerce/
    Commands/                 CreatePlan, UpdatePlan, DeletePlan
    Queries/                  GetAll, GetByFilters, GetPlanQuote
    Dto/                      SubscriptionPlanDto, PaymentQuoteDto
  SubscriptionCommerce/
    Commands/                 CreateSubscription, RenewSubscription, CancelSubscription
    Queries/                  GetCurrentSubscription, GetAllPagination (admin)
    Dto/                      SubscriptionDto
  PaymentCommerce/
    Queries/                  GetMyPaymentsPagination, GetAllPagination (admin)
    Dto/                      PaymentDto

Application/Areas/ConfigurationApplication/
  MethodPaymentConfiguration/Queries/GetAll/

Infrastructure/Persistence/Configurations/
  Consumption/                AccountProfileConfiguration, WatchlistItemConfiguration, ...
  Commerce/                   SubscriptionPlanConfiguration, ...

WebUI/Areas/
  Consumption/Controllers/    ProfileUIController, WatchlistUIController,
                              WatchProgressUIController, RatingUIController,
                              PlaybackUIController
  Commerce/Controllers/       PlanUIController, SubscriptionUIController,
                              PaymentUIController
  Configuration/Controllers/  PaymentMethodUIController
```

El cálculo de precio (`PaymentQuoteCalculator`) es una clase estática en `CommerceApplication/Common`, sin estado y fácil de probar. La usan la cotización, el alta y la renovación, así el precio cotizado y el cobrado salen del mismo código.

### 5.6 Endpoints de consumo

Todos requieren `[Authorize(Roles = Roles.Consumer)]` salvo que se indique otra cosa. `{profileId}` debe pertenecer a la cuenta del token (RN-04).

| Endpoint | Request y respuesta | Caso de uso |
|---|---|---|
| GET `api/profiles` | Devuelve `GenericObjectDto<ProfileDto>` | CU-01 |
| POST `api/profiles` | Envía `CreateProfileCommand` (`Name`, `AvatarUrl`, `IsKids`, `MaxAgeRating`, `Language`). Devuelve 201 + `Guid` | CU-01 |
| PUT `api/profiles/{id}` | Envía `UpdateProfileCommand`. Devuelve `ProfileDto` | CU-01 |
| DELETE `api/profiles/{id}` | Devuelve 204 | CU-01 |
| GET `api/profiles/{profileId}/watchlist` | Devuelve `GenericObjectDto<ContentSummaryDto>` (reutilizado) | CU-02 |
| PUT `api/profiles/{profileId}/watchlist/{contentId}` | Devuelve 204. Si ya estaba en la lista, también 204 (RN-07) | CU-02 |
| DELETE `api/profiles/{profileId}/watchlist/{contentId}` | Devuelve 204, aunque no estuviera en la lista | CU-02 |
| PUT `api/profiles/{profileId}/progress` | Envía `UpdateWatchProgressCommand` (`ContentId` o `EpisodeId`, `PositionSeconds`, `DurationSeconds`). Devuelve `WatchProgressDto` | CU-03 |
| GET `api/profiles/{profileId}/continue-watching` | Devuelve `GenericObjectDto<WatchProgressDto>` (máximo 20) | CU-04 |
| GET `api/profiles/{profileId}/history` | Envía `PageNumber`, `PageSize`. Devuelve `PaginatedList<WatchProgressDto>` | CU-04 |
| GET `api/profiles/{profileId}/ratings/{contentId}` | Devuelve `ContentRatingDto` o 404 | CU-05 |
| PUT `api/profiles/{profileId}/ratings/{contentId}` | Envía `UpdateContentRatingCommand` (`Score`, `Review`). Devuelve `ContentRatingDto` | CU-05 |
| DELETE `api/profiles/{profileId}/ratings/{contentId}` | Devuelve 204, o 404 si el perfil no lo valoró | CU-05 |
| GET `api/catalog/contents/{id}/ratings` | Envía `PageNumber`, `PageSize`. Devuelve `PaginatedList<ContentRatingDto>` (anónimo) | CU-06 |
| GET `api/catalog/contents/{id}/rating-summary` | Devuelve `RatingSummaryDto` (`AverageScore`, `RatingCount`) (anónimo) | CU-06 |
| GET `api/profiles/{profileId}/playback` | Envía `ContentId` (película) o `EpisodeId`. Devuelve `PlaybackDto` (título, posición para retomar, archivos) | CU-07 |

### 5.7 Endpoints de comercio

| Endpoint | Request y respuesta | Acceso y caso de uso |
|---|---|---|
| GET `api/commerce/plans` | Envía `OnlyActive`. Devuelve `GenericObjectDto<SubscriptionPlanDto>` | Anónimo; los inactivos, solo administradores (CU-08) |
| GET `api/commerce/plans/{id}` | Devuelve `SubscriptionPlanDto` | Anónimo (CU-08) |
| GET `api/commerce/plans/{id}/quote` | Envía `PaymentMethod` (código), `Bank` (código), `Dues`. Devuelve `PaymentQuoteDto` | Consumidor (CU-09) |
| POST `api/commerce/plans` | Envía `CreatePlanCommand`. Devuelve 201 + `Guid` | Administrador (CU-14) |
| PUT `api/commerce/plans/{id}` | Envía `UpdatePlanCommand`. Devuelve `SubscriptionPlanDto` | Administrador (CU-14) |
| DELETE `api/commerce/plans/{id}` | Devuelve 204, o 400 si tiene suscripciones o pagos (RN-13) | Administrador (CU-14) |
| GET `api/commerce/subscriptions/me` | Devuelve la última `SubscriptionDto`, vigente o vencida (`IsCurrent`), o 404 | Consumidor (CU-13) |
| POST `api/commerce/subscriptions` | Envía `CreateSubscriptionCommand` (`PlanId`, `PaymentMethod`, `Bank`, `Dues`). Devuelve 201 + `SubscriptionDto` | Consumidor (CU-10) |
| POST `api/commerce/subscriptions/me/renew` | Envía `RenewSubscriptionCommand` (`PaymentMethod`, `Bank`, `Dues`). Devuelve `SubscriptionDto` | Consumidor (CU-11) |
| POST `api/commerce/subscriptions/me/cancel` | Devuelve `SubscriptionDto` | Consumidor (CU-12) |
| GET `api/commerce/subscriptions` | Envía `Search`, `PlanId`, `OnlyCurrent`, `PageNumber`, `PageSize`. Devuelve `PaginatedList<SubscriptionDto>` | Administrador (CU-15) |
| GET `api/commerce/payments/me` | Envía `PageNumber`, `PageSize`. Devuelve `PaginatedList<PaymentDto>` | Consumidor (CU-13) |
| GET `api/commerce/payments` | Envía `Status`, `From`, `To`, `AccountId`, `PageNumber`, `PageSize`. Devuelve `PaginatedList<PaymentDto>` | Administrador (CU-15) |
| GET `api/configuration/payment-methods` | Devuelve `GenericObjectDto<MethodPaymentDto>` | Autenticado (CU-16) |

Los códigos de medio de pago y de banco se reciben como en `GetPromotionValidityBySaleQuery`, para que el cliente use los mismos valores en las promociones y en el pago.

### 5.8 DTO principales

| DTO | Campos |
|---|---|
| `ProfileDto` | `Id`, `Name`, `AvatarUrl`, `IsKids`, `MaxAgeRating`, `Language` |
| `WatchProgressDto` | `ContentId`, `ContentType`, `Title`, `PosterUrl`, `EpisodeId`, `SeasonNumber`, `EpisodeNumber`, `EpisodeTitle`, `PositionSeconds`, `DurationSeconds`, `Completed`, `LastWatchedAt` |
| `ContentRatingDto` | `ContentId`, `ProfileName`, `Score`, `Review`, `DateCreated`, `LastDateModified` |
| `RatingSummaryDto` | `ContentId`, `AverageScore` (1 decimal), `RatingCount` |
| `PlaybackDto` | `ContentId`, `EpisodeId`, `Title`, `ResumePositionSeconds`, `Assets` (`IList<MediaAssetDto>`, reutilizado) |
| `SubscriptionPlanDto` | `Id`, `Code`, `Name`, `Description`, `Price`, `Currency`, `BillingPeriodMonths`, `MaxQuality`, `MaxProfiles`, `ProductCategoryId`, `Active` |
| `PaymentQuoteDto` | `PlanId`, `Price`, `Currency`, `PromotionId`, `PromotionName`, `DiscountPercentage`, `DiscountAmount`, `Dues`, `InterestPercentage`, `InterestAmount`, `Total`, `DueAmount` |
| `SubscriptionDto` | `Id`, `AccountId`, `UserName` (solo administración), `Plan` (`SubscriptionPlanDto`), `Status`, `StartDate`, `CurrentPeriodEnd`, `IsCurrent`, `CanceledAt` |
| `PaymentDto` | `Id`, `AccountId`, `SubscriptionId`, `PlanCode`, `PaymentMethodCode`, `BankCode`, `PromotionName`, `Price`, `DiscountAmount`, `InterestAmount`, `Total`, `Currency`, `Dues`, `Status`, `GatewayReference`, `PeriodStart`, `PeriodEnd`, `DateCreated` |

### 5.9 Errores

| Situación | Excepción | HTTP |
|---|---|---|
| Datos inválidos (validadores) | `ValidationException` | 400 |
| Límite de perfiles, nombre repetido, contenido no disponible para el perfil, cuotas no permitidas, plan inactivo, ya hay suscripción vigente, pago rechazado, plan con suscripciones | `ValidationException` con mensaje constante | 400 |
| Perfil de otra cuenta, contenido inexistente o sin publicar, plan inexistente, sin suscripción en `me` | `NotFoundException` | 404 |
| Reproducir sin suscripción vigente | `ForbiddenAccessException` | 403 |
| Rol incorrecto | `ForbiddenAccessException` (behaviour de autorización) | 403 |

### 5.10 Migración y datos iniciales

- **Migraciones.** Dos migraciones: `AddConsumption` (perfiles, lista, progreso y valoraciones) y `AddCommerce` (planes, suscripciones y pagos). Así cada bloque se puede revisar y revertir por separado.
- **Precondición.** `RenamePluralTables` y `FixPromotionConfigureForeignKeys` se aplican antes que estas. `Program.cs` migra al iniciar la API. Las dos migraciones de la Fase 3 están aplicadas en StoreDB desde el 27/12/2026.
- **Datos iniciales.** `ApplicationDbContextSeed` crea, solo si no hay ningún plan, tres de ejemplo: `BASIC` (HD, 1 perfil), `STANDARD` (FullHD, 3 perfiles) y `PREMIUM` (UHD4K, 5 perfiles). Los precios se definen en la configuración `Seed:Plans`, como el administrador en `Seed:Administrator` (solo en `appsettings.Development.json`). Con el mismo criterio, `Seed:MethodPayments` crea cuatro medios de pago de ejemplo: `VISA`, `MASTER`, `DEBIT` y `TRANSFER`. No hay alta de medios de pago por API: en otros ambientes hay que cargarlos.

### 5.11 Tests

Los tests van en `tests/StoreMovie.Application.IntegrationTests`, con el mismo esquema que `CatalogsTest`: xUnit, FluentAssertions, Moq, EF InMemory con una base por test, el AutoMapper real y nombres `Handle_Should..._When...`.

- **Bases de prueba.** `ConsumptionTest/Common/ConsumptionTestBase` y `CommerceTest/Common/CommerceTestBase` heredan de `CatalogTestBase`, que ya resuelve el contexto, el reloj, el usuario actual y la siembra del catálogo. Suman helpers para sembrar perfiles, planes y suscripciones y para actuar como consumidor de una cuenta.
- **Qué se prueba.** Un archivo por validador y por handler, y además `PaymentQuoteCalculatorTests`, con tablas de casos (sin promoción, con descuento, empate de líneas, cuotas permitidas y no permitidas, interés y redondeo); `SubscriptionValidityExtensionsTests`, con los bordes del día de vencimiento; y `ConsumptionAuthorizationTests` y `CommerceAuthorizationTests`, que verifican los atributos `[Authorize]` como `CatalogAuthorizationTests`.
- **Qué no cubre InMemory.** Los índices únicos (incluido el `HasFilter(null)` de `WatchProgresses`) y las cascadas. Se documenta en la base, como en `CatalogTestBase`, y se verifica a mano contra SQL Server.

## 6. Plan de implementación

Cada paso termina con la compilación y los tests en verde. Ninguno incluye commit ni push.

| Paso | Contenido | Entregables |
|---|---|---|
| 3.1 | Dominio y persistencia de consumo (**implementado**) | Entidades, configuraciones EF, `DbSet`, migración `20261221133312_AddConsumption`, borrado del progreso por episodio en los handlers de borrado del catálogo y 3 tests |
| 3.2 | Perfiles (**implementado**) | CU-01: comandos, consulta, validadores, `ProfileUIController`, 46 tests y prueba de punta a punta contra una base descartable |
| 3.3 | Mi lista y valoraciones (**implementado**) | CU-02, CU-05, CU-06, `WatchlistUIController`, `RatingUIController`, 46 tests y prueba de punta a punta contra una base descartable |
| 3.4 | Progreso, *Seguir viendo* e historial (**implementado**) | CU-03, CU-04, `WatchProgressUIController`, 39 tests y prueba de punta a punta contra una base descartable |
| 3.5 | Dominio y persistencia de comercio, planes y medios de pago (**implementado**) | Entidades, migración `20261228014720_AddCommerce`, seed de planes, CU-08, CU-14, CU-16, `MethodPaymentDto` corregido, 49 tests y prueba de punta a punta contra una base descartable |
| 3.6 | Cotización, suscripción y pagos (**implementado**) | `IPaymentGateway` y `SimulatedPaymentGateway`, `PaymentQuoteCalculator`, CU-09 a CU-13, CU-15, seed de medios de pago, 63 tests y prueba de punta a punta contra una base descartable, con altas y renovaciones simultáneas |
| 3.7 | Reproducción y límite de perfiles por plan (**implementado**) | CU-07, `PlaybackUIController`, RN-01 con el plan vigente, restricción de `GetMediaAssetByOwnerQuery` y `GetMovieByIdQuery`, 16 tests más y prueba de punta a punta contra una base descartable |
| 3.8 | Verificación (**implementado**) | Prueba de punta a punta con curl sobre una copia restaurada de StoreDB, migraciones y datos de ejemplo aplicados a StoreDB y comprobación de solo lectura |

## 7. Fuera de alcance y decisiones abiertas

**Fuera de alcance de la Fase 3**

- Pasarela de pago real. Antes de integrarla hay que reservar el alta antes de cobrar o reintegrar el cobro duplicado de dos altas simultáneas, y evitar que la simulada, que aprueba todo, llegue a producción.
- Reintegros, cambio de plan con prorrateo y renovación automática programada (no hay un proceso en segundo plano en la solución).
- Control de reproducciones simultáneas.
- URL de archivos firmadas o con vencimiento: la API deja de publicar las URL, pero quien ya tenga una puede seguir usándola si el almacenamiento es público.
- Pantallas web y mobile de la Fase 3. Van después y dependen de las pantallas de navegación del catálogo, que la web todavía no tiene.

**Decisiones abiertas** (la recomendación va primero)

| Tema | Recomendación | Alternativa |
|---|---|---|
| Archivos de video públicos en `api/catalog/media-assets` y en el detalle de la película | **Aplicada en 3.7.** Restringir a tráileres para los no administradores y entregar el resto por `playback` | Dejarlo como está y aceptar que la suscripción no protege los archivos |
| Respuesta al reproducir sin suscripción | **Aplicada en 3.7.** `ForbiddenAccessException` (403) existente | Una excepción nueva con el motivo en `ProblemDetails`, como `AccountInactiveException` |
| Pago rechazado | Registrar el intento y responder 400 | No registrar los rechazos |
| Filtro del catálogo por clasificación del perfil | Lo aplica el cliente con `MaxAgeRating` | Agregar `ProfileId` a `GetContentWithPagination` |
| Promedio de valoraciones en el detalle del contenido | Endpoint aparte `rating-summary` | Sumar `AverageScore` y `RatingCount` a `ContentDetailDto` |
