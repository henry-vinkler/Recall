# Recall App

Full stack quiz generator: .NET & PostgreSQL backend, Nuxt 4 frontend.

## Quick Start

### 1. Start the database

```sh
cd BackEnd && docker compose up
```

### 2. Run the backend

Create and set variables in `appsettings.Local.json` or use an environment variable:

```sh
export OPENAI_API_KEY="..."      # macOS/Linux
$env:OPENAI_API_KEY="..."        # Windows PowerShell
```

Then:

```sh
cd BackEnd && dotnet watch run
```

### 3. Run the frontend

```sh
cd FrontEnd && pnpm i && pnpm dev
```

## Local Configuration

Create `BackEnd/appsettings.Local.json` to override backend settings:

Example json:

```json
{
  "QuizGeneration": {
    "UseAI": true
  },
  "OpenAI": {
    "ApiKey": "YOUR_KEY"
  }
}
```

- `UseAI = true` → AI generator (requires API key)
- `UseAI = false` → dummy generator (no key needed)

`appsettings.Local.json` is git-ignored and affects only your machine.
