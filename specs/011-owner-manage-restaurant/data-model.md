# Data Model: Owner Panel — Manage Tab Restaurant UI

**Branch**: `011-owner-manage-restaurant`
**Phase**: 1 — Design & Contracts

---

## Modified Entities

### RestaurantTag
*Exists in `CravePlan.Domain/Entities/RestaurantTag.cs` — modified*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | **NEW** — surrogate PK (replaces composite key) |
| `RestaurantId` | `Guid` | FK → Restaurant |
| `TagId` | `Guid?` | **CHANGED: now nullable** — null for custom tags |
| `CustomTagTypeId` | `Guid?` | **NEW** — FK → TagType; populated only for custom tags |
| `CustomValue` | `string?` | **NEW** — free-text value; populated only for custom tags |

**Invariant** (enforced in constructor): Either `TagId` is non-null (standard tag) OR both `CustomTagTypeId` and `CustomValue` are non-null (custom tag). A `RestaurantTag` record is never valid with both or neither.

Two constructors:
```csharp
// Standard tag
RestaurantTag(Guid restaurantId, Guid tagId)

// Custom tag
RestaurantTag(Guid restaurantId, Guid customTagTypeId, string customValue)
```

**New method on `Restaurant` entity:**
```csharp
public void SetTags(IEnumerable<RestaurantTag> tags)
{
    _restaurantTags.Clear();
    _restaurantTags.AddRange(tags.ToList());
}
```

**DB migration required**: Rename existing composite PK, add surrogate `Id`, change `TagId` to nullable, add `CustomTagTypeId`, `CustomValue` columns, add FK constraint from `CustomTagTypeId` to `TagType.Id`.

---

## Existing Entities Referenced (No Schema Change)

### Restaurant
*`CravePlan.Domain/Entities/Restaurant.cs` — no schema change*

Key fields used by this feature:

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `Name` | `string` | Required |
| `PhoneNumber` | `string` | Required |
| `Description` | `string` | Required |
| `Website` | `string?` | Optional |
| `Email` | `string?` | Optional |
| `Images` | `List<string>` | URLs; full-replace on Update |
| `Thumbnail` | `string?` | URL of selected image; cleared if deleted image was thumbnail |
| `IsPublished` | `bool` | Toggled via dedicated publish/unpublish endpoints |
| `ReservationEnabled` | `bool` | Included in UpdateRestaurantDto |
| `IsSuspended` | `bool` | Admin-only; read-only from owner perspective |
| `Address` | `Address` | Value object (see below) |
| `RestaurantTags` | `IReadOnlyList<RestaurantTag>` | Managed via new `SetTags()` method |

New method added:
- `void SetTags(IEnumerable<RestaurantTag> tags)`

### Address (value object)
*Embedded in `Restaurant` — no change*

| Field | Type |
|-------|------|
| `StreetAndNumber` | `string` |
| `City` | `string` |
| `PostalCode` | `string` |
| `FormattedAddress` | `string` |

### Tag
*`CravePlan.Domain/Entities/Tag.cs` — no change*

| Field | Type |
|-------|------|
| `Id` | `Guid` |
| `TagTypeId` | `Guid` |
| `TagType` | `TagType` (nav) |
| `Name` | `string` |
| `Slug` | `string` |
| `Icon` | `string?` |
| `IsActive` | `bool` |

### TagType
*`CravePlan.Domain/Entities/TagType.cs` — no change*

| Field | Type |
|-------|------|
| `Id` | `Guid` |
| `Name` | `string` |

Seeded types: `Amenity`, `Cuisine`, `Descriptor`, `Dietary`, `Occasion`, `Price Range`, `Custom`

---

## New DTOs

### RestaurantTagDto
*New in `CravePlan.Application/DTOs/Restaurants/RestaurantTagDto.cs`*

```csharp
public sealed class RestaurantTagDto
{
    public Guid? TagId { get; init; }
    public string? TagName { get; init; }
    public Guid TagTypeId { get; init; }
    public string TagTypeName { get; init; } = string.Empty;
    public string? CustomValue { get; init; }
}
```

### UpdateCustomTagDto
*New in `CravePlan.Application/DTOs/Restaurants/UpdateCustomTagDto.cs`*

```csharp
public sealed class UpdateCustomTagDto
{
    [Required]
    public Guid TagTypeId { get; init; }

    [Required]
    public string Value { get; init; } = string.Empty;
}
```

---

## Modified DTOs

### RestaurantDetailDto
*`CravePlan.Application/DTOs/Restaurants/RestaurantDetailDto.cs` — add Tags property*

```diff
+ public IReadOnlyList<RestaurantTagDto> Tags { get; init; } = [];
```

### UpdateRestaurantDto
*`CravePlan.Application/DTOs/Restaurants/UpdateRestaurantDto.cs` — add Tag fields*

```diff
+ public IReadOnlyList<Guid> TagIds { get; init; } = [];
+ public IReadOnlyList<UpdateCustomTagDto> CustomTags { get; init; } = [];
```

### Frontend — types/index.ts additions

```typescript
// New
export interface RestaurantTagDto {
  tagId: string | null;
  tagName: string | null;
  tagTypeId: string;
  tagTypeName: string;
  customValue: string | null;
}

export interface UpdateCustomTagDto {
  tagTypeId: string;
  value: string;
}

// Modified — UpdateRestaurantDto extends CreateRestaurantDto extended inline
// Add to UpdateRestaurantDto:
//   tagIds: string[];
//   customTags: UpdateCustomTagDto[];
```

*Also add `tags: RestaurantTagDto[]` to `RestaurantDetailDto` in `types/index.ts`.*

---

## New Infrastructure Service

### IImageStorageService
*New in `CravePlan.Application/Interfaces/IImageStorageService.cs`*

```csharp
public interface IImageStorageService
{
    /// <summary>Stores the file and returns its public URL.</summary>
    Task<string> SaveAsync(IFormFile file, Guid restaurantId);

    /// <summary>Deletes the file identified by the stored URL. No-op if not found.</summary>
    Task DeleteAsync(string imageUrl);
}
```

### LocalImageStorageService
*New in `CravePlan.Infrastructure/Services/LocalImageStorageService.cs`*

- Saves files to `wwwroot/images/restaurant-uploads/{restaurantId}/{uniqueFilename}`
- Returns relative URL `/images/restaurant-uploads/{restaurantId}/{uniqueFilename}`
- `DeleteAsync` maps URL back to physical path and deletes file; swallows `FileNotFoundException` (idempotent)
- Restricts file extensions to `.jpg`, `.jpeg`, `.png`, `.webp` (validated in service, not controller)
- Maximum file size enforced via ASP.NET Core `RequestSizeLimitAttribute` on the endpoint (5 MB)

---

## Repository Changes

### RestaurantRepository
*`CravePlan.Infrastructure/Data/Repositories/RestaurantRepository.cs`*

`GetByIdAsync` and `GetAllAsync` updated to include tags:
```csharp
.Include(r => r.RestaurantTags)
    .ThenInclude(rt => rt.Tag)
        .ThenInclude(t => t.TagType)
.Include(r => r.RestaurantTags)
    .ThenInclude(rt => rt.CustomTagType)
```

### RestaurantMappingProfile
*`CravePlan.Application/Mapping/RestaurantMappingProfile.cs`*

Add mapping:
```csharp
CreateMap<Restaurant, RestaurantDetailDto>()
    .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.RestaurantTags));

CreateMap<RestaurantTag, RestaurantTagDto>()
    .ForMember(dest => dest.TagId, opt => opt.MapFrom(src => src.TagId))
    .ForMember(dest => dest.TagName, opt => opt.MapFrom(src => src.Tag != null ? src.Tag.Name : null))
    .ForMember(dest => dest.TagTypeId, opt => opt.MapFrom(src => src.Tag != null ? src.Tag.TagTypeId : src.CustomTagTypeId!.Value))
    .ForMember(dest => dest.TagTypeName, opt => opt.MapFrom(src => src.Tag != null ? src.Tag.TagType.Name : src.CustomTagType!.Name))
    .ForMember(dest => dest.CustomValue, opt => opt.MapFrom(src => src.CustomValue));
```

---

## Database Migration

One new migration: `<timestamp>_AddImageEndpointsAndRestaurantTagExtension`

Changes:
1. Drop composite PK `{RestaurantId, TagId}` on `RestaurantTags`
2. Add surrogate PK column `Id UUID NOT NULL DEFAULT gen_random_uuid()`
3. Change `TagId` to nullable (`UUID NULL`)
4. Add `CustomTagTypeId UUID NULL` — FK → `TagTypes(Id)` ON DELETE SET NULL
5. Add `CustomValue TEXT NULL`
6. Add DB check constraint: `(TagId IS NOT NULL AND CustomTagTypeId IS NULL AND CustomValue IS NULL) OR (TagId IS NULL AND CustomTagTypeId IS NOT NULL AND CustomValue IS NOT NULL)`

No data migration needed for existing `RestaurantTag` rows (all pre-existing rows have `TagId` set; new nullable columns default to NULL).
