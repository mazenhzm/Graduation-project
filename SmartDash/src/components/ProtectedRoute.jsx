import React from 'react';
import { Navigate } from 'react-router-dom';

const ProtectedRoute = ({ children, requiredPermission }) => {
    // 1. التحقق من حالة تسجيل الدخول عبر علامة بسيطة في localStorage
    const isAuthenticated = localStorage.getItem('isAuthenticated') === 'true';
    
    // جلب الصلاحيات التي خزنّاها كمصفوفة نصوص من الـ Login
    const storedPermissions = JSON.parse(localStorage.getItem('user_permissions') || '[]');

    // 2. إذا لم يكن مسجلاً، اطرده للوجن
    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    // 3. التحقق من الصلاحية المطلوبة (إذا كانت الصفحة تتطلب صلاحية معينة)
    if (requiredPermission) {
        const hasPermission = storedPermissions.includes(requiredPermission);

        if (!hasPermission) {
            return (
                <div className="min-h-screen flex items-center justify-center bg-slate-50 font-sans p-6">
                    <div className="bg-white p-10 rounded-[2rem] shadow-xl text-center max-w-md border border-slate-100">
                        <h1 className="text-4xl font-black text-rose-500 mb-4">403</h1>
                        <h2 className="text-xl font-bold text-slate-800 mb-2">Access Denied</h2>
                        <p className="text-slate-500 leading-relaxed">
                            عذراً، ليس لديك الصلاحيات الكافية للوصول إلى هذه الصفحة.
                        </p>
                    </div>
                </div>
            );
        }
    }

    // 4. إذا كان كل شيء تمام، اعرض المحتوى
    return children;
};

export default ProtectedRoute;