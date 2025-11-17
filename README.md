# Recall App

Full stack quiz generator: .NET & PostgreSQL backend, Nuxt 4 frontend.

## Quick Start

**Run each command in a separate terminal:**

1. Start database:
   ```sh
   cd BackEnd && docker compose up
   ```
2. Run backend:
   **For macOS/Linux:**
   ```sh
   cd BackEnd && export OPENAI_API_KEY="<OPENAI_API_KEY>" && dotnet watch run
   ```
   **For windows**
   ```sh
   cd BackEnd && $env:OPENAI_API_KEY="<OPENAI_API_KEY>" && dotnet watch run
   ```
3. Run frontend:
   ```sh
   cd FrontEnd && pnpm i && pnpm dev
   ```
