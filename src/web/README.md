# Frontend

A minimal [React](https://react.dev) + TypeScript + [Vite](https://vite.dev) frontend: sign in, register, and show the current user and a list of countries. It has no router, state management or component library, so a project can choose its own.

Start the AppHost and open the address of the [BFF](../Bff/README.md), https://localhost:7077. Signing in and the api don't work with the address of the Vite dev server. See [development.md](../../development.md#keycloak) for the users to sign in with.

- [api.ts](src/api.ts) - sends requests to the api through the BFF, and turns error responses into an `ApiError`
- [useApi.ts](src/useApi.ts) - loads data for a component
- [App.tsx](src/App.tsx) - decides what to show from the response of `/v1/me`: 401 sign in, 403 (not registered) register, otherwise the home page

Permissions are only used to decide what to show. The api always checks them itself.

```powershell
npm run lint
npm run build
```

When deployed, the [BFF](../Bff/README.md#deployment) serves the built files.
