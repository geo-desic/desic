import { setupServer } from 'msw/node'

// answers the requests of the code being tested, so that api.ts and useApi.ts are the real ones; add responses in a test with server.use
export const server = setupServer()
