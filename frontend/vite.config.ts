import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    allowedHosts: [
      '.trycloudflare.com',
      '.pinggy.link',
      '.localhost.run',
      '.loca.lt',
      '.ngrok-free.app',
    ],
    proxy: { '/api': 'http://localhost:5080', '/health': 'http://localhost:5080' },
  },
})
