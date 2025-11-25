**You are an expert Full Stack Architect specializing in .NET 9 and Nuxt 4. You prefer clean, concise code over over-engineered solutions. You prioritize strict typing and type safety.**

# AI Coding Agent Instructions - Recall Quiz App

## Project Architecture Overview

This is a full-stack AI-powered quiz application with:
- **Backend**: .NET 9 Web API with PostgreSQL (Entity Framework Code-First with migrations, JWT auth, rate limiting)
- **Frontend**: Nuxt 4 SPA with TypeScript, Pinia stores, NuxtUI components
- **AI Integration**: OpenAI GPT for automatic quiz generation from text content
- **Database**: PostgreSQL with EF Code-First migrations

### Key Business Logic
Teachers create quiz sources (learning materials), generate AI-powered quizzes, and students take interactive quiz sessions with immediate feedback. Core entities: `User` → `QuizSourceDocument` → `Quiz` → `Question`/`Answer` → `QuizSession`/`AnswerAttempt`.

## Development Workflow

### Quick Start Commands
```bash
# Terminal 1: Database
cd BackEnd && docker compose up

# Terminal 2: Backend (.NET API)
cd BackEnd && export OPENAI_API_KEY="your-key" && dotnet watch run

# Terminal 3: Frontend (Nuxt SPA)
cd FrontEnd && pnpm dev
```

### Important Project Constraints
- **No unit tests** (project explicitly excludes testing)
- **No SSR/server API routes** (pure client-side SPA - use `$fetch` not `useFetch`)
- **No documentation during development** (focus on code functionality)
- **On Backend: Let global exception handlers manage 500 errors** do not use try/catch blocks in controllers unless handling a specific expected business logic failure.
## Backend Patterns (.NET)

### Repository Pattern
All data access through repository classes in `Data/Repos/`:
```csharp
// Correct pattern
var quiz = await _quizRepo.GetByIdAsync(id);

// Avoid direct DbContext usage in controllers
```

### Service Layer Architecture
- **Authentication**: `AuthService` + `JwtService` + `PasswordHashingService`
- **Quiz Generation**: `QuizGenerator` orchestrates `IQuestionGenerator` (AI or Dummy)
- **Controllers**: Thin layer, delegate to services and repositories

### OpenAI Integration Pattern
```csharp
// Conditional service registration based on API key
if (!string.IsNullOrWhiteSpace(apiKey)) {
    builder.Services.AddScoped<IQuestionGenerator, AiQuestionGenerator>();
} else {
    builder.Services.AddScoped<IQuestionGenerator, DummyQuestionGenerator>();
}
```

### Slug-Based Routing
All main entities use auto-generated slugs (`SlugHelper.GenerateSlug()`). Always include slug generation for new entities with titles.

## Frontend Patterns (Nuxt 4)

### Store-Driven Architecture
Pinia stores handle all API communication and state:
- `userStore`: Authentication & user management
- `quizSourceStore`: Learning material CRUD
- `quizStore`: Quiz management
- `quizSessionsStore`: Taking quizzes & tracking progress

### API Communication Pattern
```typescript
// Always use the useApi composable
const api = useApi()
const response = await api.customFetch<Quiz>('/quizzes/by-source/' + sourceId, {
  method: 'POST',
  body: { questionCount: 10 }
})
```

### Token Management
JWT tokens handled by `utils/tokenManager.ts` with automatic expiry checking. Auth state synchronized between stores and middleware.

### Global Auth Middleware
`middleware/auth.global.ts` protects all routes except `/login` and `/register`. Automatically redirects on token expiry.

## Key Integration Points

### Quiz Generation Flow
1. Teacher creates `QuizSourceDocument` (title + content)
2. Calls `/api/quizzes/generate` with `sourceId` + `questionCount`
3. Backend: `QuizGenerator` → `AiQuestionGenerator` → OpenAI structured output
4. Returns fully populated Quiz with Questions/Answers

### Quiz Session Flow
1. Student starts session: `POST /api/quiz-sessions/start` → `QuizSession` created
2. Answer questions: `POST /api/quiz-sessions/{id}/answer` → `AnswerAttempt` recorded
3. Get results: Session tracks progress, provides immediate feedback

## Configuration & Environment

### Required Environment Variables
- `OPENAI_API_KEY`: For AI question generation (falls back to dummy generator)
- JWT settings in `appsettings.json` (predefined for development)

### Rate Limiting
Configured for auth endpoints: 3 registrations/hour, 5 login attempts/minute via `AspNetCoreRateLimit`.

### Database Connection & Migrations
Uses `Host=db` (Docker service name) with credentials `postgres/postgres`. Database schema managed via EF Core migrations - run `dotnet ef migrations add <name>` for schema changes and `dotnet ef database update` to apply them.

## UI/Component Patterns

### NuxtUI Integration
Project uses NuxtUI components consistently. Follow existing patterns in components like `DashboardNavigation.vue`, `TwoColumns.vue`, etc.

### TypeScript Conventions
- Strict typing with interfaces in `types/` directory
- Store composables auto-imported via Nuxt configuration
- No `any` types - use proper type definitions

## Common Gotchas

1. **Frontend API calls**: Must use `api.customFetch()` not direct `$fetch` for auth headers
2. **Slugs**: All entities with titles need unique slugs - use `SlugHelper`
3. **Database constraints**: Unique indexes on emails, usernames, slugs
4. **OpenAI Schema**: JSON Schema must be strict and precise for reliable question generation
5. **CORS**: Development CORS allows all origins with credentials

## New Feature Development

When adding features:
1. Create DTOs for API contracts (`Dtos/` folder)
2. Add repository methods if new data access needed
3. Create/update Pinia store for frontend state management
4. Follow existing slug-based routing patterns
5. Ensure proper JWT authorization on protected endpoints
6. Add rate limiting for sensitive operations (auth, generation)