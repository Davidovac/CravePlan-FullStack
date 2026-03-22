# Data Model: UI Layout & Visual Fixes

**Branch**: `003-fix-ui-layout-bugs`  
**Date**: March 22, 2026

## N/A — No Data Entities

This feature consists entirely of frontend CSS/SCSS fixes. It introduces no new data entities, state structures, or data relationships. There are no:

- New props or component state beyond what already exists
- API contracts or service responses changed
- Persisted data or local storage interactions
- New TypeScript types or interfaces required

**Affected files** (SCSS changes only):

| File | Change Type |
|------|-------------|
| `frontend/src/components/Header/Header.module.scss` | Add `z-index` to `.mobileOverlay` and `.navDrawer` |
| `frontend/src/components/SearchBar/SearchBar.module.scss` | Replace `outline` focus ring with `box-shadow` ring |
| `frontend/src/pages/Home/HomePage.module.scss` | Update `heroSection::after` gradient overlay |
