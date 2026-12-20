# Monqiz Web

The React + TypeScript web frontend scaffold for the **Monqiz** blood donation platform.

This repository package currently contains the initial project setup, responsive application shell, client-side routing, and centralized API base URL configuration. Business pages and portals are intentionally excluded from this scaffold.

## Prerequisites

- **Node.js** `20.x` (tested with `v20.16.0`) or `22.x`
- **npm** `10.x` (bundled with Node.js)

## Installation

Navigate to the `monqiz-web` directory and install dependencies:

```bash
cd monqiz-web
npm install
```

## Environment Configuration

API base URL configuration is read from the `VITE_API_BASE_URL` environment variable via [`src/config/api.ts`](src/config/api.ts). No backend URL is hardcoded in the application.

1. Copy `.env.example` to `.env`:

   ```bash
   # macOS / Linux / Git Bash
   cp .env.example .env

   # Windows PowerShell
   Copy-Item .env.example .env
   ```

2. Set `VITE_API_BASE_URL` in `.env` to the backend API base URL for your environment (using `http://`, `https://`, or a relative path starting with `/`).

3. Restart the Vite dev server (or rebuild) after changing `.env` so the updated value is picked up.

If `VITE_API_BASE_URL` is missing or invalid:

- `apiConfig` reports `isConfigured: false` with a descriptive `error` message.
- A warning is logged to the console in development mode.
- The Home placeholder page displays a clear configuration notice.
- Calling `getApiBaseUrl()` throws an explicit error instead of falling back to a hardcoded URL.

## Development

Start the Vite development server:

```bash
npm run dev
```

Vite prints the local URL in the terminal. Open that URL in your browser to view the application.

## Build

Create a production build (runs TypeScript type checking first, then bundles with Vite):

```bash
npm run build
```

The production output is generated in `monqiz-web/dist/`.

To preview the production build locally:

```bash
npm run preview
```

To run only TypeScript type checking:

```bash
npm run typecheck
```

## Project Structure

```text
monqiz-web/
├── .env.example
├── .gitignore
├── index.html
├── package-lock.json
├── package.json
├── README.md
├── tsconfig.app.json
├── tsconfig.json
├── tsconfig.node.json
├── vite.config.ts
└── src/
    ├── App.tsx
    ├── main.tsx
    ├── vite-env.d.ts
    ├── components/
    │   ├── Footer.tsx
    │   └── Header.tsx
    ├── config/
    │   └── api.ts
    ├── layouts/
    │   └── AppLayout.tsx
    ├── pages/
    │   ├── HomePage.tsx
    │   └── NotFoundPage.tsx
    └── styles/
        └── global.css
```
