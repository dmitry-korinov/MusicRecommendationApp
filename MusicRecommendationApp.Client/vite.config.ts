import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Any request starting with /api will be forwarded to your .NET backend
      '/api': {
        target: 'https://localhost:7047',
        changeOrigin: true,
        secure: false // needed because .NET uses a self-signed dev cert
      }
    }
  }
})