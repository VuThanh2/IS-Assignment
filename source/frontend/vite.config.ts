import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

const apiOrigin = process.env.API_ORIGIN ?? 'https://localhost:7080';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      // Same origin for the browser: cookies and CSRF behave exactly as in the built app.
      '/api': { target: apiOrigin, changeOrigin: true, secure: false },
    },
  },
  build: {
    outDir: fileURLToPath(new URL('../backend/UniversityRecords.Api/wwwroot', import.meta.url)),
    emptyOutDir: true,
  },
});
