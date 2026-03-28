# Data Model: Admin Panel UX Improvements and Registration Fields

**Feature Branch**: 009-admin-panel-ux-register
**Created**: 2026-03-27

## Changed Entities

### ApplicationUser (modified)

Entity: ApplicationUser (inherits ASP.NET Core Identity IdentityUser)
Location: CravePlan.Infrastructure/Identity/ApplicationUser.cs

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| Id | string | Yes | Inherited from IdentityUser |
| Email | string | Yes | Inherited from IdentityUser |
| FirstName | string | Yes | Already on entity; not yet set during public registration |
| LastName | string | Yes | Already on entity; not yet set during public registration |
| PhoneNumber | string? | No | Inherited from IdentityUser (column already in schema); not yet set during registration |
| IsDeactivated | bool | Yes | Custom flag; already on entity |

**Schema change**: None. All fields are already present in the AspNetUsers table.
**Save-path change**: RegisterAsync in AuthService must now write FirstName, LastName, and PhoneNumber when creating the user via UserManager.

## New DTOs

### RegisterRequestDto (modified)

Location: CravePlan.Application/DTOs/Auth/RegisterRequestDto.cs

| Field | Type | Validation | Notes |
| --- | --- | --- | --- |
| Email | string | [Required] [EmailAddress] | Existing |
| Password | string | [Required] | Existing |
| ConfirmPassword | string | [Required] | Existing |
| FirstName | string | [Required] [MaxLength(100)] | New |
| LastName | string | [Required] [MaxLength(100)] | New |
| PhoneNumber | string? | none (optional) | New |

## New Service Methods

### IAdminUserService (modified)

Location: CravePlan.Application/Interfaces/IAdminUserService.cs

| Method | Signature | Notes |
| --- | --- | --- |
| ActivateAsync | Task ActivateAsync(string id) | Inverse of DeactivateAsync; sets IsDeactivated = false |
| DemoteToUserAsync | Task DemoteToUserAsync(string id) | Removes Owner role from user; inverse of PromoteToOwnerAsync |

### Validation Rules

- ActivateAsync: throw NotFoundException if user not found; throw InvalidOperationException if user is already active
- DemoteToUserAsync: throw NotFoundException if user not found; throw InvalidOperationException if user does not have Owner role
- RegisterRequestDto.FirstName/LastName: [Required] validation enforced by model binding; empty string rejected
- RegisterRequestDto.PhoneNumber: no server-side format validation beyond basic string storage (permissive — client-side format hint only)
