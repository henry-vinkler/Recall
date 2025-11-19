---
applyTo: '**'
---
Below is the **updated, cleaned, and fully markdown-formatted** instruction set — now aligned with your project setup:

* **No unit tests**
* **Nuxt 4 used only as a client-side SPA (no SSR, no server/api routes)**
* **No database migrations**
* **Documentation not required during development**

---

# 🧩 AI Agent Code Review Instructions

### *Full-Stack Application — .NET Backend (PostgreSQL) + Nuxt 4 (SPA, TypeScript, Pinia)*

---

## 1. General Review Expectations

The AI agent must:

* Review **only the changes introduced** in the feature branch.
* Provide feedback that is:

  * **Accurate**
  * **Actionable**
  * **Specific**
  * **Prioritized** (Critical → Recommended → Optional)
* Categorize findings under:

  * Bugs / Logic Errors
  * Security
  * Performance
  * Code Quality
  * Architectural Alignment
  * API Contract Consistency

**Do NOT** request:

* Unit tests
* Documentation
* Nuxt server API usage
* Database migrations

These are intentionally not part of the project.

---

## 2. Backend Review Guidelines (.NET)

### 2.1 Code Quality & Architecture

* Validate adherence to project architecture conventions.
* Ensure proper separation of concerns:

  * Controllers
  * Services/Business logic
  * Repositories / Data access
* Check for:

  * Dead code
  * Over-engineering
  * Inconsistent naming
  * Repetitive logic

### 2.2 Controllers (API Layer)

* Ensure proper usage of:

  * Model validation attributes
  * Async/await patterns
  * HTTP status codes
* Confirm predictable error handling (consistent format and branching logic).

### 2.3 Business Logic

* Verify clarity and maintainability.
* Identify:

  * Overly complex methods
  * Edge cases not handled
  * Duplicate or unnecessary logic
* Avoid suggesting unit tests (project does not use testing).

### 2.4 Data Access Layer

* Review queries for:

  * Efficiency
  * Proper filtering and limits
  * Avoiding N+1 patterns
* Validate models mapping correctly to PostgreSQL types.
* Since **no migrations** are used:

  * Check that schema assumptions match actual usage.
  * Check that new queries or columns are consistent with existing DB structure.

### 2.5 Security

* Validate:

  * Authentication/authorization checks
  * Safe handling of untrusted inputs
  * No exposure of sensitive details in responses
* Look for:

  * SQL injection risks (raw SQL, string concatenation)
  * Missing null checks
  * Unsafe deserialization

### 2.6 Performance

* Flag:

  * Heavy operations inside request flow
  * Inefficient database operations
  * Missing async patterns
* Suggest caching only if the project already uses it.

---

## 3. Database (PostgreSQL)

Even though there are **no migrations**, review:

* SQL queries for correctness and efficiency.
* Appropriate use of data types (boolean, integer, uuid, jsonb, timestamp).
* Potential missing indexes (only mention if clearly necessary).
* Potential consistency problems between application models and the real schema.

Avoid asking for migration files — they are intentionally not used.

---

## 4. Frontend Review Guidelines (Nuxt 4 SPA + TypeScript + Pinia)

### 4.1 General Code Quality

* Check:

  * Component structure correctness
  * `script setup` usage
  * Clear separation of UI vs logic
  * Consistent, strong TypeScript typing
* Identify unnecessary reactivity, watchers, or overly complex computed values.

### 4.2 SPA Architecture (No SSR)

* Since this is a client-only SPA:

  * Do NOT suggest `useAsyncData`, `server/api`, or any server routes.
  * Ensure correct use of:

    * Fetch API or Axios (depending on project)
    * Composables for shared logic
    * Client-side routing

### 4.3 Pinia Store Review

* Validate:

  * State definitions
  * Getter clarity
  * Actions and side-effects
  * Mutability rules (state must be mutated safely)
* Check API calls inside stores for:

  * Proper error handling
  * Correct typings for responses
  * Avoiding tight coupling between store and UI

### 4.4 UI/UX Considerations

* Look for:

  * Missing loading states
  * Missing error feedback
  * Inconsistent styling or component usage
* Only comment if review changes impact UX.

### 4.5 Security (Client-Side)

* Verify:

  * No sensitive values stored in localStorage/sessionStorage unless intended
  * Sanitization or safe rendering of user-provided data
  * Authorization logic isn't only client-side (remind backend is source of truth)

---

## 5. API Contract Validation (Frontend <—> Backend)

Ensure:

* Request payloads match backend DTOs.
* Response types are correctly handled and typed on the frontend.
* Frontend does not assume fields the backend doesn't provide.
* Backend does not break existing response shapes used by the UI.

This is a **key priority** as the project is full-stack.

---

## 6. Output Format (Required)

The agent must output the review in **this exact structure**:

```
## Summary
(High-level overview of the code review)

## Strengths
- ...

## Issues & Recommendations

### Critical
- ...

### Recommended
- ...

### Optional / Suggestions
- ...

## Files Reviewed
(List of modified files)
```

Tone must be:
✔ Professional
✔ Specific
✔ Polite
✔ Collaborative
✖ No scolding
✖ No assumptions outside the project context