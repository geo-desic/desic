import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// https://vite.dev/config/
// note: when run via the aspire apphost, the port is supplied by aspire (--port argument)
// and the browser uses the address of the bff, which forwards /api to the api and everything else to this server
export default defineConfig({
    plugins: [react()],
    test: {
        environment: 'jsdom',
        include: ['src/**/*.test.{ts,tsx}'], // the tests in e2e use playwright
        setupFiles: './src/test/setup.ts',
        coverage: {
            include: ['src/**/*.{ts,tsx}'], // also files that no test uses
            exclude: ['src/main.tsx', 'src/test/**', 'src/**/*.test.{ts,tsx}'],
        },
    },
})
