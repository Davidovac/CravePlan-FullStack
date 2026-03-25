# Tasks: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Input**: Design documents from `/specs/007-owner-restaurant-domain/`
**Prerequisites**: plan.md ✅ spec.md ✅ research.md ✅ data-model.md ✅ contracts/ ✅ quickstart.md ✅
**Branch**: `007-owner-restaurant-domain`

**Tests**: Backend tests (unit + integration) are REQUIRED for all backend service and controller work per Constitution Principle III. No frontend test tasks are included.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no blocking dependency)
- **[US#]**: Which user story this task belongs to
- Exact file paths included in every task description

---

## Phase 1: Setup

**Purpose**: Add new NuGet packages, register new roles and DI wiring — prerequisite for building any domain entity.

- [X] T001 Add `AutoMapper` `13.0.1` and `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` `9.0.3` to `backend/Directory.Packages.props`
- [X] T002 [P] Add `<PackageReference Include="AutoMapper" />` to `backend/src/CravePlan.Application/CravePlan.Application.csproj`
- [X] T003 [P] Add `<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" />` to `backend/src/CravePlan.Infrastructure/CravePlan.Infrastructure.csproj`
- [X] T004 [P] Add `Owner = "Owner"` constant to `backend/src/CravePlan.Application/Common/RoleNames.cs`
- [X] T005 Register AutoMapper (`builder.Services.AddAutoMapper(typeof(OwnerMappingProfile).Assembly)`), seed the Owner role, and call `mapper.ConfigurationProvider.AssertConfigurationIsValid()` after `builder.Build()` in `backend/src/CravePlan.Api/Program.cs`
- [X] T006 Enable `UseNetTopologySuite()` on the Npgsql EF Core provider call in `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs` (in `OnConfiguring` or `UseSqlServer`-equivalent call)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Domain interfaces, shared repository plumbing, and EF Core DbContext entries that ALL user-story phases depend on. No user-story work can begin until this phase is complete.

**⚠️ CRITICAL**: Complete all Phase 2 tasks before beginning Phase 3–7.

- [X] T007 [P] Create `TablePlacement` enum in `backend/src/CravePlan.Domain/Enums/TablePlacement.cs` (Indoor=0, Bar=1, Terrace=2, Patio=3, Rooftop=4, Outdoor=5, PrivateRoom=6, Lounge=7)
- [X] T008 [P] Create `Address` owned value object in `backend/src/CravePlan.Domain/Entities/Address.cs` (StreetAndNumber, City, PostalCode, FormattedAddress — no Id, no EF key)
- [X] T009 [P] Create `Allergen` owned value object in `backend/src/CravePlan.Domain/Entities/Allergen.cs` (Name, Ingredient — no Id, no EF key)
- [X] T010 Create `IOwnerRepository` interface in `backend/src/CravePlan.Domain/Interfaces/IOwnerRepository.cs` extending `IGenericRepository<Owner>`
- [X] T011 [P] Create `IPlanRepository` interface in `backend/src/CravePlan.Domain/Interfaces/IPlanRepository.cs` extending `IGenericRepository<Plan>`
- [X] T012 [P] Create `IOwnerPlanRepository` interface in `backend/src/CravePlan.Domain/Interfaces/IOwnerPlanRepository.cs` extending `IGenericRepository<OwnerPlan>` — add `GetActiveByOwnerIdAsync(Guid ownerId)`
- [X] T013 [P] Create `IRestaurantRepository` interface in `backend/src/CravePlan.Domain/Interfaces/IRestaurantRepository.cs` extending `IGenericRepository<Restaurant>` — add `CountByOwnerIdAsync(Guid ownerId)` and `GetPublicListAsync(int page, int pageSize)`
- [X] T014 [P] Create `ITableRepository` interface in `backend/src/CravePlan.Domain/Interfaces/ITableRepository.cs` extending `IGenericRepository<Table>` — add `CountByPlacementAsync(Guid restaurantId, TablePlacement placement)`
- [X] T015 [P] Create `IMenuRepository` interface in `backend/src/CravePlan.Domain/Interfaces/IMenuRepository.cs` extending `IGenericRepository<Menu>` — add `CountByRestaurantIdAsync(Guid restaurantId)`
- [X] T016 [P] Create `ITagRepository` interface in `backend/src/CravePlan.Domain/Interfaces/ITagRepository.cs` extending `IGenericRepository<Tag>` — add `GetBySlugAsync(string slug)`
- [X] T017 [P] Create `ITagTypeRepository` interface in `backend/src/CravePlan.Domain/Interfaces/ITagTypeRepository.cs` extending `IGenericRepository<TagType>`
- [X] T018 Add new repository properties to `IUnitOfWork` in `backend/src/CravePlan.Domain/Interfaces/IUnitOfWork.cs`: `IOwnerRepository Owners`, `IPlanRepository Plans`, `IOwnerPlanRepository OwnerPlans`, `IRestaurantRepository Restaurants`, `ITableRepository Tables`, `IMenuRepository Menus`, `ITagRepository Tags`, `ITagTypeRepository TagTypes`

**Checkpoint**: All interfaces and plumbing in Domain / Application layer. Compilation may fail until Infrastructure implementations are added — that is expected at this checkpoint.

---

## Phase 3: User Story 1 — Owner Registration & Plan Assignment (Priority: P1) 🎯 MVP

**Goal**: Owner entity, Plan entity, OwnerPlan join entity with active-plan enforcement and feature merging.

**Independent Test**: `POST /api/owners` → verify Owner record created; `POST /api/owner-plans` → verify OwnerPlan created with correct fields; `GET /api/owner-plans/{id}/features` → verify merged feature map returned.

### Implementation — Domain Entities (US1)

- [X] T019 [P] [US1] Create `Owner` entity in `backend/src/CravePlan.Domain/Entities/Owner.cs` — private ctor, `Owner(string userId)` public ctor validates non-null/whitespace, sets `Id = Guid.NewGuid()`, `UserId`, `CreatedAt = DateTime.UtcNow`; properties `Id`, `UserId`, `CreatedAt` all `private set`
- [X] T020 [P] [US1] Create `Plan` entity in `backend/src/CravePlan.Domain/Entities/Plan.cs` — all fields from data-model.md (`Id`, `Name`, `Description`, `MaxRestaurants`, `MaxMenusPerRestaurant`, `Price`, `ReservationEnabled`, `TrialDays`, `IsActive`, `CreatedAt`, `Features` as `Dictionary<string, JsonElement>`); private ctor + public factory constructor
- [X] T021 [US1] Create `OwnerPlan` entity in `backend/src/CravePlan.Domain/Entities/OwnerPlan.cs` — all fields from data-model.md including `FeaturesSnapshot`, `FeaturesOverrides` as `Dictionary<string, JsonElement>`; add `GetEffectiveFeatures()` method that merges overrides on top of snapshot (loop override keys into copy of snapshot); private ctor + public factory constructor

### Implementation — DTOs (US1)

- [X] T022 [P] [US1] Create DTO files in `backend/src/CravePlan.Application/DTOs/Owners/`: `OwnerDto.cs` (Id, UserId, CreatedAt)
- [X] T023 [P] [US1] Create DTO files in `backend/src/CravePlan.Application/DTOs/Plans/`: `PlanDto.cs` (all plan fields), `CreatePlanDto.cs`, `UpdatePlanDto.cs`
- [X] T024 [P] [US1] Create DTO files in `backend/src/CravePlan.Application/DTOs/OwnerPlans/`: `OwnerPlanDto.cs` (all fields including both feature dictionaries), `CreateOwnerPlanDto.cs` (OwnerId, PlanId, StartedAt, ExpiresAt?, TrialEndsAt?, AutoRenew), `ActiveOwnerPlanDto.cs` (OwnerPlanDto + computed EffectiveFeatures dictionary)

### Implementation — AutoMapper Profiles (US1)

- [X] T025 [P] [US1] Create `OwnerMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/OwnerMappingProfile.cs` — map `Owner → OwnerDto`
- [X] T026 [P] [US1] Create `PlanMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/PlanMappingProfile.cs` — map `Plan → PlanDto`; map `CreatePlanDto → Plan` (ignore Id, CreatedAt), `UpdatePlanDto → Plan` (ignore Id, CreatedAt)

### Implementation — Application Services (US1)

- [X] T027 [P] [US1] Create `IOwnerService` interface in `backend/src/CravePlan.Application/Interfaces/IOwnerService.cs`: `GetByIdAsync`, `GetByUserIdAsync`, `CreateAsync(string userId)`, `DeleteAsync(Guid id)`
- [X] T028 [P] [US1] Create `IPlanService` interface in `backend/src/CravePlan.Application/Interfaces/IPlanService.cs`: `GetAllAsync`, `GetByIdAsync`, `CreateAsync(CreatePlanDto)`, `UpdateAsync(Guid, UpdatePlanDto)`, `DeleteAsync(Guid)`
- [X] T029 [P] [US1] Create `IOwnerPlanService` interface in `backend/src/CravePlan.Application/Interfaces/IOwnerPlanService.cs`: `GetByIdAsync`, `GetActiveByOwnerIdAsync`, `CreateAsync(CreateOwnerPlanDto)`, `CancelAsync(Guid)`, `GetEffectiveFeaturesAsync(Guid ownerPlanId)`
- [X] T030 [US1] Create `OwnerService` in `backend/src/CravePlan.Application/Services/OwnerService.cs` — inject `IUnitOfWork`, `IMapper`; implement `GetByIdAsync` (returns `(OwnerDto?, error)`), `GetByUserIdAsync`, `CreateAsync` (new Owner entity, adds Owner role via `UserManager`), `DeleteAsync`
- [X] T031 [US1] Create `PlanService` in `backend/src/CravePlan.Application/Services/PlanService.cs` — inject `IUnitOfWork`, `IMapper`; implement all CRUD methods; `CreateAsync` maps `CreatePlanDto → Plan` via `IMapper`, `UpdateAsync` maps `UpdatePlanDto → entity`
- [X] T032 [US1] Create `OwnerPlanService` in `backend/src/CravePlan.Application/Services/OwnerPlanService.cs` — inject `IUnitOfWork`, `IMapper`; implement `CreateAsync` (enforces one-active check: return error if active plan exists), `CancelAsync` (sets IsCancelled=true, IsActive=false, CancelledAt=UtcNow), `GetEffectiveFeaturesAsync` (calls `ownerPlan.GetEffectiveFeatures()`)

### Implementation — Infrastructure (US1)

- [X] T033 [P] [US1] Create `OwnerRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/OwnerRepository.cs` extending `GenericRepository<Owner>` — implement `GetByUserIdAsync` using EF `FirstOrDefaultAsync`
- [X] T034 [P] [US1] Create `PlanRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/PlanRepository.cs` extending `GenericRepository<Plan>`
- [X] T035 [P] [US1] Create `OwnerPlanRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/OwnerPlanRepository.cs` extending `GenericRepository<OwnerPlan>` — implement `GetActiveByOwnerIdAsync` using `.FirstOrDefaultAsync(op => op.OwnerId == ownerId && op.IsActive)`
- [X] T036 [US1] Add DbSets and EF configuration to `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs`: `DbSet<Owner>`, `DbSet<Plan>`, `DbSet<OwnerPlan>`; configure in `OnModelCreating` — Owner unique index on UserId; OwnerPlan FK constraints; OwnerPlan partial unique index `.HasIndex(e => e.OwnerId).HasFilter("\"is_active\" = true").IsUnique()`; configure `Features`, `FeaturesSnapshot`, `FeaturesOverrides` as `.HasColumnType("jsonb")` with `JsonDocument` conversion
- [X] T037 [US1] Add new repository properties to `UnitOfWork` in `backend/src/CravePlan.Infrastructure/Data/UnitOfWork.cs`: implement `IOwnerRepository Owners`, `IPlanRepository Plans`, `IOwnerPlanRepository OwnerPlans` as lazy-initialized backing fields
- [X] T038 [US1] Register DI in `backend/src/CravePlan.Api/Program.cs`: `AddScoped<IOwnerService, OwnerService>()`, `AddScoped<IPlanService, PlanService>()`, `AddScoped<IOwnerPlanService, OwnerPlanService>()`

### Implementation — API Controllers (US1)

- [X] T039 [P] [US1] Create `OwnersController` in `backend/src/CravePlan.Api/Controllers/OwnersController.cs` — `[Authorize(Roles = RoleNames.Administrator)]`; endpoints: `GET /api/owners`, `GET /api/owners/{id}`, `POST /api/owners`, `DELETE /api/owners/{id}`; inject `IOwnerService`; return `200/201/404/422` as appropriate
- [X] T040 [P] [US1] Create `PlansController` in `backend/src/CravePlan.Api/Controllers/PlansController.cs` — `[Authorize(Roles = RoleNames.Administrator)]` on mutating actions; `GET /api/plans` and `GET /api/plans/{id}` allow authenticated access; `POST /api/plans`, `PUT /api/plans/{id}`, `DELETE /api/plans/{id}` require Administrator; inject `IPlanService`
- [X] T041 [US1] Create `OwnerPlansController` in `backend/src/CravePlan.Api/Controllers/OwnerPlansController.cs` — endpoints: `GET /api/owners/{ownerId}/plans` (list owner's plans, admin or self), `GET /api/owners/{ownerId}/plans/active` (active plan, admin or self), `POST /api/owners/{ownerId}/plans` (admin only — assign plan), `PUT /api/owners/{ownerId}/plans/{id}/cancel` (admin only — cancel plan), `GET /api/owner-plans/{id}/features` (admin or owner)

### Backend Tests (US1)

- [X] T042 [P] [US1] Write unit tests for `OwnerPlanService.GetEffectiveFeaturesAsync` (merge override keys, override wins on conflict) and `OwnerPlanService.CreateAsync` (blocks second active plan) in `backend/tests/CravePlan.Application.Tests/OwnerPlanServiceTests.cs`
- [X] T043 [P] [US1] Write unit tests for `PlanService.CreateAsync` and `UpdateAsync` (AutoMapper wires correctly, Plan fields populated) in `backend/tests/CravePlan.Application.Tests/PlanServiceTests.cs`
- [X] T044 [P] [US1] Write unit tests for `OwnerService.CreateAsync` (Owner entity constructor validates, role assigned) in `backend/tests/CravePlan.Application.Tests/OwnerServiceTests.cs`
- [X] T045 [US1] Write integration tests for `OwnersController` (POST creates owner, GET returns owner, 401 on unauthenticated, 403 for non-admin) and `PlansController` (admin CRUD works, owner gets 403 on mutations) in `backend/tests/CravePlan.Api.Tests/OwnersControllerTests.cs` and `PlansControllerTests.cs`

### Migration (US1)

- [X] T046 [US1] Generate and review EF Core migration for Owners, Plans, OwnerPlans tables (including PostGIS extension ensure and partial unique index): run `dotnet ef migrations add AddOwnerPlanDomain` in `backend/src/CravePlan.Api/`

**Checkpoint**: Owner registration → Plan assignment → effective features resolution all testable independently.

---

## Phase 4: User Story 2 — Restaurant Creation & Management (Priority: P2)

**Goal**: Restaurant entity with Address (owned), WorkSchedule, Tables (code-generated), Menu hierarchy, and publish/suspend lifecycle.

**Independent Test**: Create restaurant → add schedule → add tables → add menu with sections and items → publish → verify `GET /api/restaurants` returns it in published listing; verify suspended restaurant does not appear.

### Implementation — Domain Entities (US2)

- [X] T047 [P] [US2] Create `Restaurant` entity in `backend/src/CravePlan.Domain/Entities/Restaurant.cs` — all fields from data-model.md; `Address` navigation property of type `Address`; `private set` on all properties; public factory constructor; navigation props for `WorkSchedule`, `Tables`, `Menus`, `RestaurantTags`
- [X] T048 [P] [US2] Create `WorkSchedule` entity in `backend/src/CravePlan.Domain/Entities/WorkSchedule.cs` — `Id`, `RestaurantId` FK, `Entries` nav collection; constructor that seeds 7 `WorkScheduleEntry` rows (one per DayOfWeek, IsDayOff=false, times=null)
- [X] T049 [P] [US2] Create `WorkScheduleEntry` entity in `backend/src/CravePlan.Domain/Entities/WorkScheduleEntry.cs` — `Id`, `WorkScheduleId`, `DayOfWeek`, `IsDayOff`, `OpenTime?`, `CloseTime?`; validation: `OpenTime < CloseTime` when both set
- [X] T050 [P] [US2] Create `Table` entity in `backend/src/CravePlan.Domain/Entities/Table.cs` — all fields from data-model.md; `Code` must be set externally (service layer); expose `PlacedAt`, `MaxGuests`, `MinGuests?`, `SmokingArea`, `ReservableFrom?`, `ReservableTo?`
- [X] T051 [P] [US2] Create `Menu` entity in `backend/src/CravePlan.Domain/Entities/Menu.cs` — `Id`, `RestaurantId`, `Name`, nav collection `Sections`
- [X] T052 [P] [US2] Create `MenuSection` entity in `backend/src/CravePlan.Domain/Entities/MenuSection.cs` — `Id`, `MenuId`, `Name`, nav collection `Items`
- [X] T053 [US2] Create `MenuItem` entity in `backend/src/CravePlan.Domain/Entities/MenuItem.cs` — all fields from data-model.md including `Images List<string>`, `DietaryFlags List<string>`, `Allergens` nav (owned collection of `Allergen`), `SKU?`

### Implementation — DTOs (US2)

- [X] T054 [P] [US2] Create DTO files in `backend/src/CravePlan.Application/DTOs/Restaurants/`: `RestaurantSummaryDto.cs` (Id, OwnerId, Name, Thumbnail, AverageRating, RatingCount, City, IsPublished, IsSuspended, CreatedAt), `RestaurantDetailDto.cs` (all fields including Address, Coordinates as lat/lon doubles), `CreateRestaurantDto.cs`, `UpdateRestaurantDto.cs`
- [X] T055 [P] [US2] Create DTO files in `backend/src/CravePlan.Application/DTOs/WorkSchedules/`: `WorkScheduleDto.cs` (Id, RestaurantId, Entries list), `WorkScheduleEntryDto.cs` (Id, DayOfWeek, IsDayOff, OpenTime?, CloseTime?), `UpdateScheduleEntryDto.cs` (IsDayOff, OpenTime?, CloseTime?)
- [ ] T056 [P] [US2] Create DTO files in `backend/src/CravePlan.Application/DTOs/Tables/`: `TableDto.cs` (all table fields), `CreateTableDto.cs` (MaxGuests, MinGuests?, PlacedAt, SmokingArea, ReservableFrom?, ReservableTo?), `UpdateTableDto.cs`
- [ ] T057 [P] [US2] Create DTO files in `backend/src/CravePlan.Application/DTOs/Menus/`: `MenuDto.cs`, `CreateMenuDto.cs`, `UpdateMenuDto.cs`, `MenuSectionDto.cs`, `CreateMenuSectionDto.cs`, `MenuItemDto.cs`, `CreateMenuItemDto.cs`, `UpdateMenuItemDto.cs`, `AllergenDto.cs`

### Implementation — AutoMapper Profiles (US2)

- [ ] T058 [P] [US2] Create `RestaurantMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/RestaurantMappingProfile.cs` — map `Restaurant → RestaurantSummaryDto` (project Address.City), `Restaurant → RestaurantDetailDto` (map NTS `Point` to `Latitude`/`Longitude` doubles using `ForMember`), `CreateRestaurantDto/UpdateRestaurantDto → Restaurant`; include `WorkSchedule/WorkScheduleEntry` sub-profiles
- [ ] T059 [P] [US2] Create `MenuMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/MenuMappingProfile.cs` — map `Menu → MenuDto` (includes sections and items), `MenuSection → MenuSectionDto`, `MenuItem → MenuItemDto`, `Allergen → AllergenDto`; reverse maps for create DTOs

### Implementation — Application Services (US2)

- [X] T060 [P] [US2] Create `IRestaurantService` interface in `backend/src/CravePlan.Application/Interfaces/IRestaurantService.cs`: `GetPublicListAsync(int page, int pageSize)`, `GetByIdAsync(Guid)`, `GetByOwnerIdAsync(Guid ownerId)`, `CreateAsync(Guid ownerId, CreateRestaurantDto)`, `UpdateAsync(Guid, UpdateRestaurantDto)`, `PublishAsync(Guid)`, `SuspendAsync(Guid)`, `UnsuspendAsync(Guid)`, `DeleteAsync(Guid)`
- [ ] T061 [P] [US2] Create `ITableService` interface in `backend/src/CravePlan.Application/Interfaces/ITableService.cs`: `GetByRestaurantIdAsync`, `GetByIdAsync`, `CreateAsync(Guid restaurantId, CreateTableDto)`, `UpdateAsync(Guid, UpdateTableDto)`, `DeleteAsync(Guid)`
- [ ] T062 [P] [US2] Create `IMenuService` interface in `backend/src/CravePlan.Application/Interfaces/IMenuService.cs`: `GetByRestaurantIdAsync`, `GetByIdAsync`, `CreateAsync(Guid restaurantId, CreateMenuDto)`, `DeleteAsync(Guid)`; section methods: `AddSectionAsync`, `UpdateSectionAsync`, `DeleteSectionAsync`; item methods: `AddItemAsync`, `UpdateItemAsync`, `DeleteItemAsync`
- [X] T063 [US2] Create `RestaurantService` in `backend/src/CravePlan.Application/Services/RestaurantService.cs` — inject `IUnitOfWork`, `IMapper`, `IOwnerPlanService`; `CreateAsync` must: (1) look up owner's active OwnerPlan, (2) count existing restaurants for this owner `IUnitOfWork.Restaurants.CountByOwnerIdAsync`, (3) if count ≥ `MaxRestaurants` return 422 error, (4) else create Restaurant (with owned Address, create WorkSchedule with 7 entries); `PublishAsync`, `SuspendAsync`, `UnsuspendAsync` set respective bool flags; `GetPublicListAsync` excludes suspended or unpublished
- [ ] T064 [US2] Create `TableService` in `backend/src/CravePlan.Application/Services/TableService.cs` — inject `IUnitOfWork`, `IMapper`; `CreateAsync`: (1) derive `MinGuests` per rule (null if maxGuests≤4, else maxGuests-1 when not provided), (2) generate Code: count existing tables with same placement for restaurant then format `{(int)placement}-{count+1:D2}`
- [ ] T065 [US2] Create `MenuService` in `backend/src/CravePlan.Application/Services/MenuService.cs` — inject `IUnitOfWork`, `IMapper`, `IOwnerPlanService`; `CreateAsync` for Menu: check count against `MaxMenusPerRestaurant` → return 422 if exceeded; section and item CRUD delegates to unit of work

### Implementation — Infrastructure (US2)

- [X] T066 [P] [US2] Create `RestaurantRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/RestaurantRepository.cs` extending `GenericRepository<Restaurant>` — implement `CountByOwnerIdAsync` and `GetPublicListAsync` (filter `IsPublished && !IsSuspended`, include paginated `Skip/Take`)
- [X] T067 [P] [US2] Create `TableRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/TableRepository.cs` extending `GenericRepository<Table>` — implement `CountByPlacementAsync`
- [X] T068 [P] [US2] Create `MenuRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/MenuRepository.cs` extending `GenericRepository<Menu>` — implement `CountByRestaurantIdAsync`
- [X] T069 [US2] Add DbSets and EF configuration to `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs`: `DbSet<Restaurant>`, `DbSet<WorkSchedule>`, `DbSet<WorkScheduleEntry>`, `DbSet<Table>`, `DbSet<Menu>`, `DbSet<MenuSection>`, `DbSet<MenuItem>` ; configure: `OwnsOne` for Address with explicit column names (`address_street_and_number`, etc.), `OwnsMany` for `MenuItem.Allergens` with `.ToJson()`, `geometry(Point,4326)` column type for `Restaurant.Coordinates`, `text[]` for `Images` / `DietaryFlags`, unique index on `WorkScheduleEntry(WorkScheduleId, DayOfWeek)`, unique index on `Table(RestaurantId, Code)`
- [X] T070 [US2] Add repository properties to `UnitOfWork` in `backend/src/CravePlan.Infrastructure/Data/UnitOfWork.cs`: `IRestaurantRepository Restaurants`, `ITableRepository Tables`, `IMenuRepository Menus` as lazy-initialized backing fields
- [ ] T071 [US2] Register DI in `backend/src/CravePlan.Api/Program.cs`: `AddScoped<IRestaurantService, RestaurantService>()`, `AddScoped<ITableService, TableService>()`, `AddScoped<IMenuService, MenuService>()`

### Implementation — API Controllers (US2)

- [X] T072 [P] [US2] Create `RestaurantsController` in `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs` — `GET /api/restaurants` (public, paginated), `GET /api/restaurants/{id}` (public), `GET /api/restaurants/mine` (authenticated owner), `POST /api/restaurants` (Owner role), `PUT /api/restaurants/{id}` (owner of record), `DELETE /api/restaurants/{id}` (owner or admin); publish/suspend/unsuspend actions; inject `IRestaurantService`
- [ ] T073 [P] [US2] Create `ScheduleController` in `backend/src/CravePlan.Api/Controllers/ScheduleController.cs` — `GET /api/restaurants/{restaurantId}/schedule`, `PUT /api/restaurants/{restaurantId}/schedule/entries/{dayOfWeek}` (owner only)
- [ ] T074 [P] [US2] Create `TablesController` in `backend/src/CravePlan.Api/Controllers/TablesController.cs` — full CRUD under `/api/restaurants/{restaurantId}/tables`; inject `ITableService`
- [ ] T075 [US2] Create `MenusController` in `backend/src/CravePlan.Api/Controllers/MenusController.cs` — endpoints for Menu CRUD under `/api/restaurants/{restaurantId}/menus`; MenuSection CRUD under `/api/menus/{menuId}/sections`; MenuItem CRUD under `/api/menu-sections/{sectionId}/items`; inject `IMenuService`

### Backend Tests (US2)

- [X] T076 [P] [US2] Write unit tests for `RestaurantService.CreateAsync` (plan-limit 422 enforcement, schedule auto-created) and `PublishAsync` / `SuspendAsync` in `backend/tests/CravePlan.Application.Tests/RestaurantServiceTests.cs`
- [ ] T077 [P] [US2] Write unit tests for `TableService.CreateAsync` (MinGuests derivation: null when ≤4, maxGuests-1 when ≥5, provided value respected; Code format `{placement}-{seq:D2}`) in `backend/tests/CravePlan.Application.Tests/TableServiceTests.cs`
- [ ] T078 [P] [US2] Write unit tests for `MenuService.CreateAsync` (plan-limit 422 enforcement) in `backend/tests/CravePlan.Application.Tests/MenuServiceTests.cs`
- [X] T079 [US2] Write integration tests for `RestaurantsController` (public listing excludes unpublished/suspended, authenticated owner can create, plan-limit returns 422) in `backend/tests/CravePlan.Api.Tests/RestaurantsControllerTests.cs`

### Migration (US2)

- [ ] T080 [US2] Generate EF Core migration for Restaurant aggregate tables (Restaurants with Address columns and PostGIS Point, WorkSchedules, WorkScheduleEntries, Tables, Menus, MenuSections, MenuItems): run `dotnet ef migrations add AddRestaurantDomain` in `backend/src/CravePlan.Api/`

**Checkpoint**: Restaurant lifecycle (create → configure → publish) fully testable end-to-end.

---

## Phase 5: User Story 3 — Tag-Based Discovery (Priority: P3)

**Goal**: Tag and TagType entities, RestaurantTag join, tag-filtered restaurant listing.

**Independent Test**: Create TagType "cuisine", create "Italian" tag, associate with restaurant, query `GET /api/restaurants?tagSlug=italian` → only tagged restaurant returned; inactive tag excluded from public listing.

### Implementation — Domain Entities (US3)

- [X] T081 [P] [US3] Create `TagType` entity in `backend/src/CravePlan.Domain/Entities/TagType.cs` — `Id`, `Name`; no special lifecycle fields
- [X] T082 [P] [US3] Create `Tag` entity in `backend/src/CravePlan.Domain/Entities/Tag.cs` — `Id`, `Name`, `Slug`, `Icon?`, `IsActive`, `CreatedAt`, `TagTypeId` FK → TagType; nav property `TagType`
- [X] T083 [US3] Create `RestaurantTag` join entity in `backend/src/CravePlan.Domain/Entities/RestaurantTag.cs` — `RestaurantId` + `TagId` composite PK; FK → Restaurant (cascade), FK → Tag (restrict)

### Implementation — DTOs (US3)

- [ ] T084 [P] [US3] Create DTO files in `backend/src/CravePlan.Application/DTOs/Tags/`: `TagTypeDto.cs` (Id, Name), `CreateTagTypeDto.cs` (Name), `TagDto.cs` (Id, Name, Slug, Icon?, IsActive, CreatedAt, TagType: TagTypeDto), `CreateTagDto.cs` (Name, Slug, Icon?, TagTypeId), `UpdateTagDto.cs`, `RestaurantTagDto.cs` (RestaurantId, TagId)

### Implementation — AutoMapper Profile (US3)

- [ ] T085 [P] [US3] Create `TagMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/TagMappingProfile.cs` — map `TagType → TagTypeDto`, `Tag → TagDto` (includes nested TagType), reverse maps for create/update DTOs

### Implementation — Application Services (US3)

- [ ] T086 [P] [US3] Create `ITagService` interface in `backend/src/CravePlan.Application/Interfaces/ITagService.cs`: TagType CRUD methods; Tag CRUD methods: `GetAllAsync`, `GetByIdAsync`, `GetBySlugAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `GetActiveAsync`; restaurant association: `AddTagToRestaurantAsync(Guid restaurantId, Guid tagId)`, `RemoveTagFromRestaurantAsync(Guid restaurantId, Guid tagId)`, `GetTagsByRestaurantIdAsync(Guid restaurantId)`
- [ ] T087 [US3] Create `TagService` in `backend/src/CravePlan.Application/Services/TagService.cs` — inject `IUnitOfWork`, `IMapper`; implement all TagType CRUD; Tag CRUD; restaurant-tag association (add/remove `RestaurantTag`, check for duplicates before add); `GetActiveAsync` filters `IsActive == true`

### Implementation — Infrastructure (US3)

- [X] T088 [P] [US3] Create `TagTypeRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/TagTypeRepository.cs` extending `GenericRepository<TagType>`
- [X] T089 [P] [US3] Create `TagRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/TagRepository.cs` extending `GenericRepository<Tag>` — implement `GetBySlugAsync`
- [X] T090 [US3] Add DbSets and EF configuration to `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs`: `DbSet<TagType>`, `DbSet<Tag>`, `DbSet<RestaurantTag>`; configure `Tag → TagType` FK (restrict delete); `RestaurantTag` composite PK `.HasKey(rt => new { rt.RestaurantId, rt.TagId })`; Tag unique index on Slug
- [X] T091 [US3] Add repository properties to `UnitOfWork` in `backend/src/CravePlan.Infrastructure/Data/UnitOfWork.cs`: `ITagRepository Tags`, `ITagTypeRepository TagTypes` as lazy-initialized backing fields
- [ ] T092 [US3] Register DI in `backend/src/CravePlan.Api/Program.cs`: `AddScoped<ITagService, TagService>()`

### Implementation — API Controllers (US3)

- [ ] T093 [P] [US3] Create `TagTypesController` in `backend/src/CravePlan.Api/Controllers/TagTypesController.cs` — CRUD at `/api/tag-types` (admin only for mutations, anyone for GET)
- [ ] T094 [P] [US3] Create `TagsController` in `backend/src/CravePlan.Api/Controllers/TagsController.cs` — CRUD at `/api/tags` (admin only for mutations); `GET /api/tags?active=true` for public active listing; `POST /api/restaurants/{restaurantId}/tags/{tagId}`, `DELETE /api/restaurants/{restaurantId}/tags/{tagId}` (owner of restaurant)
- [ ] T095 [US3] Add `tagSlug` query parameter filter to `RestaurantsController.GetPublicListAsync` in `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs` — pass through to `IRestaurantService.GetPublicListAsync` and filter via join on `RestaurantTags`

### Backend Tests (US3)

- [ ] T096 [P] [US3] Write unit tests for `TagService`: associate tag with restaurant (duplicate blocked), `GetActiveAsync` excludes inactive, tag CRUD uses AutoMapper in `backend/tests/CravePlan.Application.Tests/TagServiceTests.cs`
- [ ] T097 [US3] Write integration tests for `TagsController` and tag-filtered restaurant listing in `backend/tests/CravePlan.Api.Tests/TagsControllerTests.cs`

### Migration (US3)

- [ ] T098 [US3] Generate EF Core migration for TagTypes, Tags, RestaurantTags tables: run `dotnet ef migrations add AddTagDomain` in `backend/src/CravePlan.Api/`

**Checkpoint**: Tag-based discovery fully testable — filter by slug returns only matching, active-only filter works.

---

## Phase 6: User Story 4 — Frontend API Communication Layer (Priority: P4)

**Goal**: Centralized `axiosConfig.ts` singleton; all service files use it; 401 interceptor clears session via `AuthContext`.

**Independent Test**: Call any authenticated endpoint through a refactored service → network tab shows `withCredentials: true`; simulate 401 → `clearUser()` called and router navigates to `/login`.

### Implementation — axiosConfig Module (US4)

- [X] T099 [US4] Create `frontend/src/services/axiosConfig.ts` — create `apiClient = axios.create({ baseURL: import.meta.env.VITE_API_BASE_URL, withCredentials: true })`; define `let _clearUser: (() => void) | null` and `let _navigate: ((path: string) => void) | null`; export `setAxiosAuthHandlers(clearUser, navigate)` function that assigns both refs; add response interceptor: on 401, call `_clearUser?.()` then `_navigate?.('/login')`; export `apiClient` as default; add error normalizer interceptor that maps to `{ errors: string[] }` (keeping parity with current authService interceptor)
- [X] T100 [US4] Refactor `frontend/src/services/authService.ts` — remove the local `axios.create(...)` call and local error interceptor; import `apiClient` from `./axiosConfig`; keep all existing exported functions unchanged (callers unaffected)
- [X] T101 [US4] Create `frontend/src/components/AxiosSetup.tsx` — functional component (returns null); inside `useEffect` calls `setAxiosAuthHandlers(clearUser, navigate)` using `useAuth()` and `useNavigate()`; depends only on `clearUser` ref stability (empty deps array acceptable)
- [X] T102 [US4] Mount `<AxiosSetup />` inside `AuthProvider` + `BrowserRouter` in `frontend/src/App.tsx` so that auth handlers are wired on mount

### Implementation — New Service Files (US4)

- [X] T103 [P] [US4] Create `frontend/src/services/ownerService.ts` — import `apiClient` from `./axiosConfig`; export `getOwners()`, `getOwnerById(id)`, `createOwner(userId: string)`, `deleteOwner(id)` typed with `OwnerDto`
- [X] T104 [P] [US4] Create `frontend/src/services/planService.ts` — import `apiClient`; export `getPlans()`, `getPlanById(id)`, `createPlan(dto: CreatePlanDto)`, `updatePlan(id, dto: UpdatePlanDto)`, `deletePlan(id)`
- [X] T105 [P] [US4] Create `frontend/src/services/ownerPlanService.ts` — import `apiClient`; export `getActivePlan(ownerId)`, `assignPlan(ownerId, dto: CreateOwnerPlanDto)`, `cancelPlan(ownerId, planId)`, `getEffectiveFeatures(ownerPlanId)`
- [X] T106 [P] [US4] Create `frontend/src/services/restaurantService.ts` — import `apiClient`; export `getRestaurants(page, pageSize, tagSlug?)`, `getRestaurantById(id)`, `getMyRestaurants()`, `createRestaurant(dto)`, `updateRestaurant(id, dto)`, `publishRestaurant(id)`, `suspendRestaurant(id)`, `deleteRestaurant(id)`
- [X] T107 [P] [US4] Create `frontend/src/services/scheduleService.ts` — import `apiClient`; export `getSchedule(restaurantId)`, `updateScheduleEntry(restaurantId, dayOfWeek, dto: UpdateScheduleEntryDto)`
- [X] T108 [P] [US4] Create `frontend/src/services/tableService.ts` — import `apiClient`; export `getTablesByRestaurant(restaurantId)`, `createTable(restaurantId, dto)`, `updateTable(restaurantId, tableId, dto)`, `deleteTable(restaurantId, tableId)`
- [X] T109 [P] [US4] Create `frontend/src/services/menuService.ts` — import `apiClient`; export menu CRUD, section CRUD, item CRUD functions all typed with corresponding DTOs
- [X] T110 [P] [US4] Create `frontend/src/services/tagService.ts` — import `apiClient`; export `getTagTypes()`, `createTagType(dto)`, `getTags(active?: boolean)`, `createTag(dto)`, `updateTag(id, dto)`, `addTagToRestaurant(restaurantId, tagId)`, `removeTagFromRestaurant(restaurantId, tagId)`, `getRestaurantTags(restaurantId)`

### TypeScript Types (US4)

- [X] T111 [US4] Create or update `frontend/src/types/index.ts` — export all TypeScript interfaces: `OwnerDto`, `PlanDto`, `CreatePlanDto`, `UpdatePlanDto`, `OwnerPlanDto`, `CreateOwnerPlanDto`, `ActiveOwnerPlanDto`, `RestaurantSummaryDto`, `RestaurantDetailDto`, `AddressDto`, `CreateRestaurantDto`, `UpdateRestaurantDto`, `WorkScheduleDto`, `WorkScheduleEntryDto`, `UpdateScheduleEntryDto`, `TableDto`, `CreateTableDto`, `UpdateTableDto`, `MenuDto`, `MenuSectionDto`, `MenuItemDto`, `AllergenDto`, `CreateMenuDto`, `CreateMenuItemDto`, `TagTypeDto`, `TagDto`, `CreateTagDto`, `UpdateTagDto`

**Checkpoint**: All frontend service files compile with shared `apiClient`; 401 redirects to login in browser.

---

## Phase 7: User Story 5 — AutoMapper Integration (Priority: P5)

**Goal**: Validate AutoMapper coverage and migrate any remaining manual `Map()` calls to `IMapper`.

**Independent Test**: Start the API (`dotnet run`) → no `AutoMapperConfigurationException` thrown at boot; call `GET /api/owners/{id}` and `GET /api/restaurants/{id}` and verify correctly mapped DTOs returned with no manual property-copy code in the service methods.

- [X] T112 [P] [US5] Update `CustomerService` in `backend/src/CravePlan.Application/Services/CustomerService.cs` — inject `IMapper` via constructor; replace the static `Map()` method call with `_mapper.Map<CustomerDto>(customer)` (and reverse map for create)
- [X] T113 [P] [US5] Create `CustomerMappingProfile.cs` in `backend/src/CravePlan.Application/Mapping/CustomerMappingProfile.cs` — map `Customer → CustomerDto`; map `CreateCustomerDto → Customer` (ignore Id, CreatedAt) following the same pattern used by OwnerMappingProfile
- [ ] T114 [US5] Verify `AssertConfigurationIsValid()` in `backend/src/CravePlan.Api/Program.cs` runs cleanly: all entity → DTO mappings (Owner, Plan, OwnerPlan, Restaurant, Address, WorkSchedule, WorkScheduleEntry, Table, Menu, MenuSection, MenuItem, Allergen, Tag, TagType, Customer) are registered and validated

### Backend Tests (US5)

- [ ] T115 [US5] Write unit tests confirming AutoMapper profile compilation: construct `MapperConfiguration` with all profiles and call `cfg.AssertConfigurationIsValid()` in `backend/tests/CravePlan.Application.Tests/AutoMapperProfileTests.cs`

**Checkpoint**: Zero manual property-copy code in service layer; startup throws on missing mapping.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Final wire-up, validation polish, and quickstart verification.

- [ ] T116 [P] Verify PostGIS extension enable statement is included in the initial migration or database seeder script per `specs/007-owner-restaurant-domain/quickstart.md`
- [ ] T117 [P] Add `[P]`-markable validation: confirm all controller action results use the consistent `(Dto? result, ErrorEnum? error)` tuple-to-response pattern matching existing `AuthController` / `CustomersController` style
- [ ] T118 [P] Add `Owner` role seed in `backend/src/CravePlan.Api/Program.cs` DatabaseSeeder call (alongside existing Customer and Administrator role seeds) using `RoleNames.Owner`
- [ ] T119 Run full quickstart smoke test sequence from `specs/007-owner-restaurant-domain/quickstart.md` (PostGIS check → migration → seed → Owner registration → Plan assign → Restaurant create → publish → tag filter); fix any integration gaps found

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 — Setup**: No dependencies. Start immediately.
- **Phase 2 — Foundational**: Depends on Phase 1 (packages must be added before interfaces compile).
- **Phase 3 — US1**: Depends on Phase 2. Can start as soon as foundational interfaces exist.
- **Phase 4 — US2**: Depends on Phase 2 + Phase 3 (needs Owner entity and OwnerPlan for plan-limit checks).
- **Phase 5 — US3**: Depends on Phase 2 + Phase 4 (needs Restaurant entity for RestaurantTag).
- **Phase 6 — US4**: Depends on Phase 3–5 for service file content, but `axiosConfig.ts` itself (T099–T102) can start after Phase 1 independently. Service stubs (T103–T110) can be written as soon as types are defined.
- **Phase 7 — US5**: Depends on Phase 3–5 (all mapping profiles must exist for `AssertConfigurationIsValid`).
- **Phase 8 — Polish**: Depends on all prior phases.

### User Story Dependencies

- **US1 (P1)**: No dependency on other stories — MVP scope.
- **US2 (P2)**: Depends on US1 for Owner entity and `IOwnerPlanService.GetActiveByOwnerIdAsync` (plan-limit check).
- **US3 (P3)**: Depends on US2 for Restaurant entity (RestaurantTag join target).
- **US4 (P4)**: Independent of US1–US3 for infrastructure. Service file CONTENT depends on US1–US3 DTOs.
- **US5 (P5)**: Depends on US1–US3 profiles all being written.

### Within Each Phase

- All `[P]`-marked tasks within a phase can be worked simultaneously.
- Entities before DTOs before mapping profiles before services before repositories before controllers.
- Unit tests can be written alongside services (same phase); integration tests after controllers.

---

## Parallel Execution Examples

### Phase 3 (US1) — can parallelize after T018

```
T019 Owner entity      T020 Plan entity     T021 OwnerPlan entity
     ↓                      ↓                       ↓
T022 OwnerDto          T023 PlanDtos        T024 OwnerPlanDtos
     ↓                      ↓                       ↓
T025 OwnerProfile      T026 PlanProfile         (feeds T032)
     └──────────────────────┴────────────────────────┘
                            ↓
                      T030+T031+T032 Services (sequential — cross-depend)
                            ↓
                 T033+T034+T035 Repositories [P]
```

### Phase 4 (US2) — can parallelize after T038

```
T047–T053 Domain entities [P]  →  T054–T057 DTOs [P]  →  T058–T059 Profiles [P]
                                                                ↓
                                              T063 RestaurantService
                                              T064 TableService
                                              T065 MenuService
                                                  (all parallel after profiles)
```

### Phase 6 (US4) — can parallelize after axiosConfig

```
T099 axiosConfig.ts  →  T100 Refactor authService.ts
                     →  T101 AxiosSetup.tsx  →  T102 App.tsx
                     →  T103–T110 Service files [P]
                     →  T111 types/index.ts
```

---

## Implementation Strategy

### MVP First (US1 Only)

1. Complete Phase 1 (Setup)
2. Complete Phase 2 (Foundational interfaces)
3. Complete Phase 3 (Owner + Plan + OwnerPlan)
4. **STOP AND VALIDATE**: `POST /api/owners`, `POST /api/plans`, `POST /api/owners/{id}/plans` all work end-to-end; partial-unique-index prevents second active plan
5. Deploy/demo Owner subscription layer

### Incremental Delivery

1. Phase 1+2+3 → Owner subscription layer (MVP)
2. Add Phase 4 (US2) → Restaurant management end-to-end
3. Add Phase 5 (US3) → Tag discovery
4. Add Phase 6 (US4) → Frontend service consolidation
5. Add Phase 7 (US5) → AutoMapper validation
6. Phase 8 polish → Production-ready

---

## Notes

- `[P]` tasks touch different files and have no dependency on each other within the same phase — safe to parallelize.
- `[US#]` label maps every task to its user story for traceability.
- Every phase ends with a **Checkpoint** — stop and verify independently before proceeding.
- Entity constructors follow the Customer pattern: private parameterless ctor + public constructor with validation.
- AutoMapper profiles are in `CravePlan.Application/Mapping/` — one class per entity group.
- EF Core JSON column config (`HasColumnType("jsonb")`) uses `System.Text.Json.JsonElement` with Npgsql's built-in conversion.
- PostGIS `Point` type requires `UseNetTopologySuite()` on the provider; SRID 4326; X = longitude, Y = latitude.
- The OwnerPlan partial unique index filter string must match the exact PostgreSQL column name: `"is_active"`.
