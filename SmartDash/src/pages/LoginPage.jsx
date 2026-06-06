import React, { useState } from 'react';
import api from '../services/api';
import { useNavigate } from 'react-router-dom';
import { Lock, User, ShieldCheck } from 'lucide-react';

const LoginPage = () => {
    const [credentials, setCredentials] = useState({ username: '', password: '' });
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleChange = (e) => {
        setCredentials({ ...credentials, [e.target.name]: e.target.value });
    };

    const handleLogin = async (e) => {
        e.preventDefault();
        try {
            const response = await api.post('/Login/login', credentials);
            
            // 1. وضع علامة النجاح (هذه هي المفتاح!)
            localStorage.setItem('isAuthenticated', 'true');
            
            // 2. حفظ اسم المستخدم والصلاحيات القادمة من السيرفر
            localStorage.setItem('username', response.data.username);
            localStorage.setItem('user_permissions', JSON.stringify(response.data.permissions));
    
            // 3. التوجيه للوحة التحكم
            navigate('/dashboard');
        } catch (err) {
            setError('خطأ في اسم المستخدم أو كلمة المرور');
        }
    
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-slate-50 font-sans p-4">
            <div className="bg-white p-8 md:p-12 rounded-[2.5rem] shadow-2xl w-full max-w-md border border-slate-100 transition-all">
                <div className="text-center mb-10">
                    <div className="inline-flex p-4 bg-blue-600 text-white rounded-3xl shadow-lg mb-4">
                        <ShieldCheck size={32} />
                    </div>
                    <h1 className="text-3xl font-black text-slate-900 tracking-tight">Smart System</h1>
                    <p className="text-slate-500 mt-2 font-medium uppercase text-[10px] tracking-widest">AI Inventory Management</p>
                </div>

                {error && (
                    <div className="bg-rose-50 text-rose-600 p-4 rounded-2xl mb-8 text-xs font-bold border border-rose-100 animate-pulse">
                        {error}
                    </div>
                )}

                <form onSubmit={handleLogin} className="space-y-6">
                    <div className="space-y-2">
                        <label className="text-xs font-black text-slate-400 uppercase ml-2">Username</label>
                        <div className="relative">
                            <User className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-400" size={18} />
                            <input
                                name="username"
                                type="text"
                                onChange={handleChange}
                                className="w-full pl-12 pr-4 py-4 rounded-2xl bg-slate-50 border-2 border-transparent focus:border-blue-500 focus:bg-white outline-none transition-all font-bold text-slate-700"
                                placeholder="Admin"
                                required
                            />
                        </div>
                    </div>

                    <div className="space-y-2">
                        <label className="text-xs font-black text-slate-400 uppercase ml-2">Password</label>
                        <div className="relative">
                            <Lock className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-400" size={18} />
                            <input
                                name="password"
                                type="password"
                                onChange={handleChange}
                                className="w-full pl-12 pr-4 py-4 rounded-2xl bg-slate-50 border-2 border-transparent focus:border-blue-500 focus:bg-white outline-none transition-all font-bold text-slate-700"
                                placeholder="••••••••"
                                required
                            />
                        </div>
                    </div>

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full bg-slate-900 hover:bg-blue-600 text-white font-black py-4 rounded-2xl shadow-xl shadow-slate-200 transition-all active:scale-95 disabled:opacity-50"
                    >
                        {loading ? "Authenticating..." : "Access System"}
                    </button>
                </form>
            </div>
        </div>
    );
};

export default LoginPage;