import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// https://vite.dev/config/
// note: when run via the aspire apphost, the port is supplied by aspire (--port argument)
// and the browser uses the address of the bff, which forwards /api to the api and everything else to this server
export default defineConfig({
    plugins: [react()],
})
