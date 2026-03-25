# Research: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25

---

## R-001 — AutoMapper 13 for .NET 9

**Decision**: Add `AutoMapper` 13.0.1 (single NuGet package). Register via `services.AddAutoMapper(typeof(IApplicationAssemblyMarker).Assembly)` in the Application project. Validate at startup with `mapper.ConfigurationProvider.AssertConfigurationIsValid()` in `Program.cs` (development environment only, or always for safety).

**Rationale**:
- AutoMapper v13 merged the `AutoMapper.Extensions.Microsoft.DependencyInjection` extension package into the main `AutoMapper` package — only one NuGet reference is needed.
- `AddAutoMapper(assembly)` scans the given assembly for all classes inheriting `Profile` and registers them automatically. Placing all profiles in the Application layer keeps Infrastructure/Domain free of mapping concerns.
- `AssertConfigurationIsValid()` during startup catches missing or broken map configurations at boot time (satisfies FR-029) rather than surfacing as runtime exceptions on first use.
- Injection: services receive `IMapper` via constructor injection; domain entities never reference AutoMapper types.

**Alternatives considered**:
- `Mapster` — viable and faster at runtime, but AutoMapper is required by the user request; introducing a different library would add a competing dependency.
- Manual mapping helpers — current approach (private static `Map` method in each service). Remains correct for simple entities; AutoMapper reduces boilerplate as entity count grows. FR-030 (SHOULD) allows gradual migration rather than requiring immediate full replacement.

**Package version**: `13.0.1` (latest stable at 2026-03-25; .NET 9 compatible)  
**Layer placement**: `CravePlan.Application.csproj` — profiles live in Application layer; IMapper injected into Services.

---

## R-002 — PostGIS / Geographic Coordinates with EF Core 9

**Decision**: Use `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` (v9.0.3, matching existing Npgsql version) with the `NetTopologySuite.Geometries.Point` type for the Restaurant coordinates field. Configure the provider with `.UseNetTopologySuite()`. Set SRID 4326 (WGS84) by convention.

**Rationale**:
- PostGIS is the standard PostgreSQL spatial extension. `NetTopologySuite` (NTS) is the .NET spatial object model that Npgsql maps directly to PostGIS geometry/geography columns.
- `Point` (NTS) maps to a PostGIS `geometry(Point, 4326)` column; Npgsql handles serialization.
- Future spatial queries (distance-based search) work natively via LINQ against NTS-mapped columns with zero additional setup.
- SRID 4326 is the GPS/web-mapping standard (latitude/longitude in degrees).

**Alternatives considered**:
- `NpgsqlPoint` struct (plain decimal pair) — simpler but does not support PostGIS spatial functions; switching later would require a migration and code change. Since the spec explicitly calls for PostGIS Point, NTS is the correct choice.
- Storing as two `decimal` columns (Latitude + Longitude) — simple but loses PostGIS query capability entirely; a future feature that queries "restaurants within X km" would require a breaking schema change.

**Configuration notes**:
- `options.UseNpgsql(connStr, o => o.UseNetTopologySuite())` in `Program.cs`
- `migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS postgis;")` in an initial migration or a seeding step.
- EF Core entity config: `.HasColumnType("geometry(Point, 4326)")`
- Constructor: `new Point(longitude, latitude) { SRID = 4326 }` — NTS uses X=lon, Y=lat convention.

**Package version**: `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` `9.0.3` (version-locked to match existing Npgsql provider)

---

## R-003 — JSONB Column Mapping (features, featuresSnapshot, featuresOverrides)

**Decision**: Map each features column to `Dictionary<string, System.Text.Json.JsonElement>` with `.HasColumnType("jsonb")`. No value converter needed — Npgsql's built-in NodaTime-agnostic serializer handles `Dictionary<string, JsonElement>` natively for jsonb columns.

**Rationale**:
- The spec requires features to be "objects containing many key:value pairs" where values may be heterogeneous (bool, number, string). `Dictionary<string, JsonElement>` represents this exactly — each value retains its original JSON type.
- Npgsql 9 serializes/deserializes `Dictionary<string, JsonElement>` to/from jsonb automatically when the column type is `jsonb`; no additional configuration is needed beyond `.HasColumnType("jsonb")`.
- `JsonElement` is immutable and read-only; to merge snapshots and overrides at read time, the service layer creates a new merged dictionary. This avoids mutable state in entities.
- The `featuresSnapshot` and `featuresOverrides` columns on OwnerPlan follow the same pattern.

**Alternatives considered**:
- `JsonDocument` — equivalent power but less ergonomic to merge; `Dictionary<string, JsonElement>` is de-facto more idiomatic for key→value map access.
- Strongly-typed POCO with EF Core owned entity `.ToJson()` — appropriate when the schema is known and stable. The features map is explicitly open-ended ("many key:value"), so a schema-free dictionary is the correct fit.
- `string` column with manual serialization — works but loses the DB-level querying capabilities of jsonb (e.g., `features @> '{"analyticsEnabled": true}'`) and forces all serialization into the service layer.

**Merge semantics for OwnerPlan effective features** (FR-006):
```
effectiveFeatures = new Dictionary(featuresSnapshot);
foreach (var kv in featuresOverrides) effectiveFeatures[kv.Key] = kv.Value;
```
Implemented in `OwnerPlanService` or a domain method on `OwnerPlan`.

---

## R-004 — WorkSchedule Data Model (Best Practices)

**Decision**: Model WorkSchedule as a parent entity `WorkSchedule` (owned by one Restaurant, has its own table with FK to Restaurant) containing a collection of `WorkScheduleEntry` entities — one entry per `DayOfWeek` enum value (Monday through Sunday, 7 rows). Each entry has `OpenTime (TimeOnly?)`, `CloseTime (TimeOnly?)`, and `IsDayOff (bool)`. When `IsDayOff = true`, both time fields are null.

**Rationale for `WorkSchedule` as a separate table (not owned)**:
- An owned entity (`OwnsMany`) works but requires careful handling when the collection is enumerated for updates. A separate `WorkSchedules` table with a `WorkScheduleEntries` table provides cleaner navigation, individual entry updates, and straightforward migration.
- The `Restaurant` entity is already large; splitting schedule into its own table aligns with SRP.

**`TimeOnly` (.NET 6+)** maps to PostgreSQL `time` via Npgsql natively — no custom converter needed. Supports comparison and arithmetic. `TimeOnly?` (nullable) is used to cleanly represent "no time specified" for day-off entries.

**Pattern example**:
```
WorkSchedule
  Id: Guid
  RestaurantId: Guid (FK, one-to-one)

WorkScheduleEntry  
  Id: Guid
  WorkScheduleId: Guid (FK)
  DayOfWeek: DayOfWeek (int, 0=Sunday…6=Saturday)
  IsDayOff: bool
  OpenTime: TimeOnly? (null when IsDayOff = true)
  CloseTime: TimeOnly? (null when IsDayOff = true)
```

**Constraint**: `WorkSchedule` is created automatically when a Restaurant is created (seeded with 7 default entries, all `IsDayOff = false` with no times). Owner then patches individual entries to set hours or mark days off.

**Alternatives considered**:
- Single row per schedule with JSON array — loses individual-row queryability; harder to update one day without loading entire JSON blob.
- Flags per day (mon-open, mon-close, tue-open, …) — proliferates columns and makes adding days impossible. The normalized per-row approach is standard in restaurant management systems.
- RRULE/iCal format — overkill for the feature's scope; planned as an extension point.

---

## R-005 — axiosConfig + AuthContext 401 Redirect Pattern

**Decision**: Use a **mutable module-level ref** pattern. `axiosConfig.ts` exports the shared Axios instance and a setter `setAxiosAuthHandlers(clearUser, navigate)`. A lightweight [`AxiosSetup`](frontend/src/components/AxiosSetup.tsx) effect-only React component calls this setter once at app mount (inside the `AuthProvider` tree), wiring the `clearUser` function from `AuthContext` and the `navigate` function from `useNavigate`. The Axios response interceptor calls these refs when a 401 is received.

**Rationale**:
- The Axios instance is a module-level singleton (not a React component); React hooks cannot be used directly inside it.
- The mutable-ref setter pattern is the de facto industry approach for this problem — used by many production codebases. It creates a one-way wire from React's auth state into the Axios interceptor without circular imports or React Context API abuse.
- `clearUser()` (already on `AuthContext`) clears the session state. `navigate('/login')` redirects the user. Both are called only when a 401 is actually received.
- The `AxiosSetup` component contains zero JSX, just a `useEffect(() => { setAxiosAuthHandlers(clearUser, navigate); }, [])`. It sits inside `App.tsx` inside the `AuthProvider` + `BrowserRouter`.

**Token attachment**:
- Auth is **HttpOnly cookie-based** (established in feature 005). The cookie is sent automatically on every request when `withCredentials: true` is set on the Axios instance.
- "Reading token from AuthContext" (Q5 answer) is interpreted as: the interceptor **does not** read `localStorage`/`sessionStorage`; it relies on the cookie mechanism for auth. When a 401 arrives it calls `clearUser()` from `AuthContext` to sync React state. This is exactly what was selected in Q5.
- No `Authorization: Bearer` header attachment is needed or added — the HttpOnly cookie carries the JWT.

**Alternatives considered**:
- Using React Context to pass the Axios instance — creates tight coupling between HTTP layer and React tree; breaks when calling from outside components.
- localStorage token read inside interceptor — explicitly rejected (Q5 Option A), XSS risk.
- Passing token per call site — rejected (Q5 Option C), defeats the purpose of centralization.

---

## R-006 — OwnerPlan Active Uniqueness Constraint

**Decision**: Enforce "at most one active OwnerPlan per Owner" via a PostgreSQL **partial unique index** on `(owner_id) WHERE is_active = true`, configured in EF Core with `.HasIndex(e => e.OwnerId).HasFilter("\"is_active\" = true").IsUnique()`.

**Rationale**:
- A partial unique index is the idiomatic PostgreSQL solution: it applies uniqueness only to rows where `is_active = true`, meaning an owner can have many historical (cancelled) OwnerPlan records but only one active one at any time.
- This gives a DB-level safety net alongside the application-level check in `OwnerPlanService`.
- The constraint fires even in race conditions or direct DB manipulation, providing a true hard guarantee.

**Alternatives considered**:
- Application-only check — insufficient; concurrent requests could both pass the check before either commits.
- Full unique index on `(owner_id, is_active)` — would prevent an owner from having two inactive plans simultaneously, which is wrong; owners should be able to have multiple historical entries.

---

## R-007 — Table Code Generation Strategy

**Decision**: Generate the `Code` field as `{placementEnumIndex:D1}-{perRestaurantPerPlacementSequence:D2}`. The sequence (01, 02, …) is the count of existing Tables in the same Restaurant with the same placement type + 1, formatted with two digits. This is computed at the Application service layer when a Table is created, not at the DB level.

**Rationale**:
- The example format (`0-01`, `1-02`) is: placement enum integer (`TablePlacement` cast to int) + hyphen + zero-padded two-digit counter.
- Counter is per-restaurant per-placement-type, not global. This means two indoor tables are `0-01` and `0-02`; two bar tables are `1-01` and `1-02`.
- Computing at the service layer (not DB trigger or generated column) keeps the logic testable and visible.
- Race condition risk is low at this scale; a unique DB index on `(RestaurantId, Code)` is added as a safety net.

**Table placement enum** (values):
| Value | Index | Name |
|-------|-------|------|
| 0 | Indoor | Default enclosed seating |
| 1 | Bar | Counter/bar seating |
| 2 | Terrace | Exterior uncovered terrace |
| 3 | Patio | Enclosed/semi-enclosed outdoor |
| 4 | Rooftop | Rooftop / sky-level |
| 5 | Outdoor | General outdoor (not patio/terrace) |
| 6 | PrivateRoom | Private dining room |
| 7 | Lounge | Lounge / soft seating area |

---

## R-008 — AutoMapper Profile Placement & Structure

**Decision**: One `MappingProfile` class per entity group, all residing in `CravePlan.Application/Mapping/`. Each profile class inherits `AutoMapper.Profile` and configures maps in its constructor.

**Structure**:
```
CravePlan.Application/
└── Mapping/
    ├── OwnerMappingProfile.cs
    ├── PlanMappingProfile.cs
    ├── RestaurantMappingProfile.cs
    ├── MenuMappingProfile.cs
    └── TagMappingProfile.cs
```

**Conventions**:
- One `CreateMap<Entity, Dto>()` per public DTO direction. Reverse maps added explicitly with `.ReverseMap()` only when a create/update DTO maps back to an entity.
- Nested entities (e.g., `Restaurant` → `RestaurantDto` includes `Address` and `WorkSchedule`) use AutoMapper's automatic flattening for simple cases; explicit `.ForMember()` for non-trivial cases.
- The `IMapper` interface is injected into Application services that need it; Domain entities never reference AutoMapper.
- Validation `mapper.ConfigurationProvider.AssertConfigurationIsValid()` called once in `Program.cs` startup.
