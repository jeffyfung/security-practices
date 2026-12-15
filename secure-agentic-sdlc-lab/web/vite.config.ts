import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// In local dev the Vite server proxies /api to the ASP.NET Core API.
// In Docker, nginx performs the same proxy (see web/nginx.conf).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5000',
    },
  },
})
