# API Contracts: Admin Panel UX Improvements and Registration Fields

**Feature Branch**: 009-admin-panel-ux-register
**Created**: 2026-03-27

## New Endpoints

### POST /admin/users/{id}/activate

**Purpose**: Reverse a previous deactivation and set the user account back to active.
**Authorization**: Administrator role required.

Request

  Method:  POST
  Path:    /api/admin/users/{id}/activate
  Body:    (empty)

Path Parameters

  id (string, required): The GUID of the user to activate.

Response

  204 No Content    — User successfully activated.
  400 Bad Request   — User is already active.
  404 Not Found     — User with given id does not exist.
  401 Unauthorized  — Caller is not authenticated.
  403 Forbidden     — Caller does not have Administrator role.

---

### POST /admin/users/{id}/demote

**Purpose**: Remove the Owner role from a user, reversing a previous promotion.
**Authorization**: Administrator role required.

Request

  Method:  POST
  Path:    /api/admin/users/{id}/demote
  Body:    (empty)

Path Parameters

  id (string, required): The GUID of the user to demote.

Response

  204 No Content    — Owner role removed successfully.
  400 Bad Request   — User does not have Owner role.
  404 Not Found     — User with given id does not exist.
  401 Unauthorized  — Caller is not authenticated.
  403 Forbidden     — Caller does not have Administrator role.

---

## Modified Endpoints

### POST /auth/register (modified)

**Change**: Request body now includes firstName (required), lastName (required), phoneNumber (optional).

Request Body (JSON)

  {
    email:           string  (required, valid email format)
    password:        string  (required)
    confirmPassword: string  (required, must match password)
    firstName:       string  (required, max 100 chars)
    lastName:        string  (required, max 100 chars)
    phoneNumber:     string? (optional, permissive format)
  }

Response (unchanged)

  200 OK
  {
    userId: string
    email:  string
    role:   string
  }

  400 Bad Request   — Validation failure (missing required fields, email already taken, password mismatch, etc.)
  { errors: string[] }
