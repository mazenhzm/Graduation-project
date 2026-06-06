import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import basicSsl from '@vitejs/plugin-basic-ssl'

export default defineConfig({
  server: {
    https: true, // تشغيل React بنظام HTTPS
    proxy: {
      // أي طلب يبدأ بـ /api سيتم تحويله تلقائياً للباك أند
      '/api': {
        target: 'https://localhost:7234', // تأكد أن هذا هو بورت الباك أند عندك
        changeOrigin: true,
        secure: false, // هذه هي "الكلمة السحرية" التي تتجاهل خطأ الشهادة
      }
    }
  },
  plugins: [
    react(),
    basicSsl()
  ]
})