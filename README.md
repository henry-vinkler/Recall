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

**Optional Setup:**

1. Copy `BackEnd/.env.example` to `BackEnd/.env` and fill in your OpenAI API key:

   ```sh
   cp BackEnd/.env.example BackEnd/.env
   ```

   Then edit `BackEnd/.env` and add your actual API key.

   Now you won't need to set environmental variables before running backend
