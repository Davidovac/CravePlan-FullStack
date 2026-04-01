# Research: Owner Panel — Manage Tab Restaurant UI

**Branch**: `011-owner-manage-restaurant`
**Phase**: 0 — Unknowns resolved before Phase 1 design

---

## Decision 1: Custom Tag Value Storage in RestaurantTag

**Decision**: Extend `RestaurantTag` with a surrogate PK (`Id: Guid`), a nullable `TagId: Guid?`, a nullable `CustomTagTypeId: Guid?` (FK → `TagType`), and a nullable `CustomValue: string?`. The composite key `{RestaurantId, TagId}` is replaced by the surrogate PK to accommodate both cases in a single table.

| Case | TagId | CustomTagTypeId | CustomValue |
|------|-------|-----------------|-------------|
| Standard tag | populated | null | null |
| Custom (free-text) tag | null | populated | populated |

**Rationale**: Custom tags are free-text values — there is no `Tag` record to reference. The existing `RestaurantTag` entity must be extended to handle this second association type. Replacing the composite PK with a surrogate key is necessary because the composite `{RestaurantId, TagId}` cannot include nullable `TagId` as a key component in PostgreSQL without degenerate semantics.

**Alternatives considered**:
- Separate `RestaurantCustomTag` entity — Rejected: doubles the repository surface area, complicates `Restaurant.SetTags()`, and requires two separate queries or a union to list a restaurant's tags, for no meaningful gain at this scale.
- Tag records created on-the-fly for custom values — Rejected: pollutes the `Tag` lookup table with ephemeral user-entered data; breaks admin tag management; slug generation for free-text values is error-prone.

---

## Decision 2: Custom TagType Identification in Frontend

**Decision**: Frontend checks `tagType.name.toLowerCase() === "custom"` to decide whether to render the multi-select or the text input alongside the tag type picker. No `IsCustom` boolean is added to `TagType`.

**Rationale**: `TagType` is a pure name-keyed lookup table. Adding a presentation-layer boolean (`IsCustom`) to a Domain entity for a single frontend toggle violates Single Responsibility. The "Custom" type is inserted by migration with a deterministic name; the string comparison is stable.

**Alternatives considered**:
- `IsCustom: bool` on `TagType` entity — Rejected: presentation concern in Domain; requires entity change + migration + DTO update just to signal what the agreed name already signals.

---

## Decision 3: RestaurantDetailDto — Include Tags

**Decision**: Add `Tags: IReadOnlyList<RestaurantTagDto>` to `RestaurantDetailDto`. `RestaurantTagDto` carries: `tagId` (nullable), `tagName` (nullable), `tagTypeId`, `tagTypeName`, `customValue` (nullable).

**Rationale**: The manage tab must pre-populate tag chips when an existing restaurant is loaded. Without tags in the response, a second API call would be required. The DTO structure accommodates both standard and custom tag records.

**Infrastructure impact**: `RestaurantRepository.GetByIdAsync` and `GetAllAsync` must be extended with:
```csharp
.Include(r => r.RestaurantTags)
    .ThenInclude(rt => rt.Tag)
        .ThenInclude(t => t.TagType)
.Include(r => r.RestaurantTags)
    .ThenInclude(rt => rt.CustomTagType)
```

---

## Decision 4: Image Upload Storage Mechanism

**Decision**: Uploaded images are stored under `wwwroot/images/restaurant-uploads/` and served via ASP.NET Core static file middleware. The endpoint returns the relative URL `"/images/restaurant-uploads/{filename}"`. A new `IImageStorageService` interface in Application + `LocalImageStorageService` in Infrastructure encapsulates file I/O, maintaining the layered architecture (Constitution II & V).

| Concern | Keeps it in |
|---------|-------------|
| Interface contract | Application |
| File system write | Infrastructure |
| URL construction | Infrastructure (returns URL to controller) |

**Rationale**: No cloud storage is configured in this project. `wwwroot` already serves the frontend's static images (`public/images/`). A named `IImageStorageService` ensures that swapping to S3/Azure Blob in a future iteration requires only a new Infrastructure implementation, with no Application or API layer changes.

**Alternatives considered**:
- Direct file system write in controller — Rejected: violates Constitution II (no infrastructure concerns in API) and Constitution V (no direct I/O outside Infrastructure).
- Cloud blob storage (S3/Azure) — Rejected for this iteration: no credentials or SDK are configured; would introduce undifferentiated complexity.
- Base64 in DB — Rejected: catastrophic at scale; images do not belong in relational storage.

---

## Decision 5: Image Deletion Endpoint Design

**Decision**: `DELETE /restaurants/{id}/images` accepts a JSON body `{ "imageUrl": "..." }`. The backend removes the URL from `Restaurant.Images`, clears `Restaurant.Thumbnail` if it matches, and calls `IImageStorageService.DeleteAsync(imageUrl)` to remove the file. EF change tracking persists the updated list via the existing `UpdateAsync` path.

**Rationale**: Image URLs can contain slashes and query strings that require awkward double-encoding in URL path parameters. A JSON body is cleaner and consistent with the `Content-Type: application/json` pattern used by all other write endpoints in this project.

**Alternatives considered**:
- URL path parameter (`DELETE /restaurants/{id}/images/{imageUrl}`) — Rejected: URL encoding of full paths is fragile; path segment limit risk.
- Store-level delete only (no DB update) — Rejected: `Restaurant.Images` array would become stale, returning broken URLs on the next load.

---

## Decision 6: Tag Sync on PUT /restaurants/{id}

**Decision**: `UpdateRestaurantDto` is extended with `TagIds: IReadOnlyList<Guid>` (standard tag IDs) and `CustomTags: IReadOnlyList<UpdateCustomTagDto>` (each has `TagTypeId: Guid` and `Value: string`). `RestaurantService.UpdateAsync` syncs the restaurant's tag set by calling `restaurant.SetTags(newTagList)`, where `SetTags` clears and replaces the `_restaurantTags` private list. EF change tracking then handles deletes/inserts on `CommitAsync`.

This requires:
- A new `SetTags(IEnumerable<RestaurantTag> tags)` method on `Restaurant` entity.
- `RestaurantRepository.GetByIdAsync` to include `RestaurantTags` (for EF change tracking to detect removals).

**Rationale**: Full-replace semantics (identical to how `Images` is already handled) are simpler than diff-and-patch. The tag set per restaurant is small (typically < 20). `restaurant.SetTags()` keeps the mutation inside the domain entity, consistent with `restaurant.Update()`, `restaurant.Publish()`, etc. No new repository or new `IUnitOfWork` property is needed.

**Alternatives considered**:
- New `IRestaurantTagRepository` in `IUnitOfWork` — Rejected: unnecessary for a set-replacing operation that can be expressed through the existing aggregate root.
- Per-chip immediate API calls (`POST/DELETE /restaurants/{id}/tags/{tagId}`) — Rejected: more round trips; inconsistent with the agreed spec (FR-031, clarification answer A); spec confirmed tags are saved together with other details on Save.

---

## Decision 7: Frontend ManageTab Architecture

**Decision**: The Manage tab is a new folder `frontend/src/pages/Owner/ManageTab/` containing:

| Component | Responsibility |
|-----------|---------------|
| `ManageTab.tsx` | Top-level layout: CSS Grid (right sidebar + scrollable content) |
| `RestaurantSidebarCard.tsx` | Individual sidebar card (gradient hover, thumbnail, name, address) |
| `RestaurantDetailsSection.tsx` | Section 1 wrapper: images + fields + tags + Save |
| `ImageRow.tsx` | Horizontal image slider with Add tile, nav buttons, selection, removal |
| `ToggleSwitch.tsx` | Reusable toggle slider element (used for IsPublished and ReservationEnabled) |
| `TagManager.tsx` | Tag type picker + conditional multi-select/text input + chip row |
| `TagChip.tsx` | Individual removable tag chip |

Each component has a co-located `.module.scss` file. `OwnerDashboard.tsx` replaces its empty manage placeholder with `<ManageTab />`.

**Rationale**: Decomposing into single-responsibility components keeps each file under ~150 lines, ensures the image slider and tag manager are independently testable (if future frontend tests are added), and mirrors the component unit size pattern established in `PlanCard.tsx`, `PlanSelectionScreen.tsx`, etc.

**Alternatives considered**:
- Single `ManageTab.tsx` mega-component — Rejected: would exceed 500 lines; violates Constitution IV (single responsibility).
- Shared `ToggleSwitch` in `/components/` — Considered: deferred; this is its first use; if a second feature needs it, it can be promoted at that point.

---

## Decision 8: Gradient Card Hover / Active States

**Decision**: Restaurant sidebar cards use a CSS custom property `--gradient-start` and `--gradient-end` approach driven by the card's position index (computed in the parent and passed as inline style). Gradient colors cycle through warm-to-cool variants derived from the constitution's `$color-primary` (#E4572E) as anchor, blending through `$color-accent` (#6B8E23). Hover applies `transform: translateX(-4px) scale(1.02)` and increases gradient opacity. Active/selected state uses the full-opacity gradient plus a left-border accent.

**Rationale**: The spec calls for "satisfying to hover/click gradient color cards." Using CSS variables avoids hardcoded hex values in TSX (Constitution VI) while allowing per-card gradient variation. The transform-based hover avoids layout shifts.

**Alternatives considered**:
- Flat color hover — Rejected: does not meet spec requirement for gradient hover effect.
- JS-computed inline background on every mouse move — Rejected: unnecessary JS for an effect achievable in CSS alone; performance risk on lower-end devices.
