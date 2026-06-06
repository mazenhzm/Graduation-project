import axios from 'axios';

// تأكد أن هذا الرابط هو نفس رابط تشغيل مشروع الـ Web API الخاص بك
const API_BASE_URL = '/api'; 

const api = axios.create({
    baseURL: API_BASE_URL,
    headers: { 'Content-Type': 'application/json' }
});

// export const dashboardService = {
//     // جلب بيانات المبيعات والتوقعات للرسم البياني
//     getAnalytics: async () => {
//         const response = await api.get('/Analytics/sales-forecast');
//         return response.data;
//     },
//     // جلب أرقام الـ KPI (إجمالي المبيعات، دقة الذكاء الاصطناعي)
//     getStats: async () => {
//         const response = await api.get('/Analytics/stats');
//         return response.data;
//     }
// };

// export const dashboardService = {
//     // جلب بيانات المبيعات والتوقعات للرسم البياني
//     getDashboardV2: async () => {
//         const response = await api.get('/Analytics/dashboard-intelligent-v2');
//         return response.data;
//     },
//     getAnalytics: async () => {
//         const response = await api.get('/Analytics/sales-forecast');
//         return response.data;
//     },
//     // جلب أرقام الـ KPI (إجمالي المبيعات، دقة الذكاء الاصطناعي)
//     getStats: async () => {
//         const response = await api.get('/Analytics/stats');
//         return response.data;
//     }
// };

export const alertService = {
    // جلب تنبيهات الهوالك (Waste)
    getWasteAlerts: async () => {
        const response = await api.get('/Alerts/waste');
        return response.data;
    },
    // جلب تنبيهات النقص (Shortage)
    getShortageAlerts: async () => {
        const response = await api.get('/Alerts/shortage');
        return response.data;
    },
    // جلب تنبيهات الركود (Dead Stock)
    getDeadStockAlerts: async () => {
        const response = await api.get('/Alerts/deadstock');
        return response.data;
    }
};