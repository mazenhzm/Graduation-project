import api from './api'; // استخدام الملف المركزي المهيأ بالـ Proxy والـ Credentials

const API_URL = '/Alerts'; // المسار سيكتمل تلقائياً عبر الـ baseURL الموجود في api.js

export const inventoryService = {
    /**
     * جلب قائمة المنتجات الراكدة (Dead Stock)
     */
    getDeadStock: async () => {
        try {
            // لا حاجة لجلب التوكن يدوياً ولا حاجة لإضافة Headers
            // المتصفح سيرسل كوكيز AuthToken تلقائياً بفضل withCredentials: true
            const response = await api.get(`${API_URL}/deadstock`);

            return response.data;
        } catch (error) {
            console.error("Error fetching dead stock data:", error);
            throw error.response ? error.response.data : new Error("فشل الاتصال بالسيرفر");
        }
    },

    /**
     * تطبيق خصم التصفية على منتج معين
     */
    applyLiquidationDiscount: async (productId, discountPercent) => {
        try {
            const response = await api.post(`${API_URL}/apply-discount`, { 
                productId, 
                discountPercent 
            });
            return response.data;
        } catch (error) {
            console.error("Error applying discount:", error);
            throw error;
        }
    },

    /**
     * زر التحديث اليدوي لتشغيل محرك الذكاء الاصطناعي (بايثون)
     * سنربطه لاحقاً بـ Hangfire
     */
    triggerAIUpdate: async () => {
        try {
            const response = await api.post('/Forecast/trigger-update');
            return response.data;
        } catch (error) {
            console.error("AI Trigger Error:", error);
            throw error;
        }
    },
    triggerAIUpdate: async () => {
        try {
            const response = await api.post('/AIOrchestrator/trigger-full-update');
            return response.data;
        } catch (error) {
            // نمرر رسالة الخطأ القادمة من الباك أند (مثل شرط الـ 24 ساعة)
            throw error.response?.data?.message || "حدث خطأ غير متوقع";
        }
    }
};

export default inventoryService;