import axios from 'axios';

const api = axios.create({
    baseURL: '/api', // تأكد من منفذ الـ API الخاص بك
    withCredentials: true // مهم جداً لاستقبال وإرسال الكوكيز المحمية
});

// إضافة "اعتراض" (Interceptor) لإدراج التوكين في الهيدر
api.interceptors.request.use((config) => {
    const token = localStorage.getItem('token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

export default api;