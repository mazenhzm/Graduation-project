import React, { useState } from 'react';
import api from '../services/api';

const AssignPermissions = () => {
    const [email, setEmail] = useState('');
    const [foundUser, setFoundUser] = useState(null);
    const [selectedRole, setSelectedRole] = useState(2);
    const [status, setStatus] = useState({ type: '', msg: '' });

    const handleSearch = async () => {
        try {
            const response = await api.get(`/users/find?email=${email}`);
            if (response.data) {
                setFoundUser(response.data);
                setStatus({ type: 'success', msg: 'User found!' });
            } else {
                setFoundUser(null);
                setStatus({ type: 'error', msg: 'User not found.' });
            }
        } catch (err) {
            setStatus({ type: 'error', msg: 'Search error.' });
        }
    };

    const handleAssign = async () => {
        try {
            await api.post('/users/assign-role', { userId: foundUser.userID, roleId: selectedRole });
            setStatus({ type: 'success', msg: 'Permissions updated successfully!' });
        } catch (err) {
            setStatus({ type: 'error', msg: 'Failed to update.' });
        }
    };

    // الدالة الجديدة لسحب الصلاحيات
    const handleRevoke = async () => {
        if (!window.confirm("Are you sure you want to remove all system access for this user?")) return;
        
        try {
            await api.delete(`/users/revoke-access/${foundUser.userID}`);
            setStatus({ type: 'success', msg: 'User access has been revoked. They are now a regular user.' });
            setFoundUser(null); // إخفاء الواجهة بعد السحب
            setEmail('');
        } catch (err) {
            setStatus({ type: 'error', msg: 'Failed to revoke access.' });
        }
    };

    return (
        <div className="min-h-screen bg-slate-50 p-8 font-sans">
            <div className="max-w-3xl mx-auto bg-white rounded-3xl shadow-2xl border border-slate-100 overflow-hidden">
                <div className="bg-gradient-to-r from-slate-900 to-slate-800 p-10 text-white">
                    <h2 className="text-3xl font-extrabold tracking-tight">Access Control Center</h2>
                    <p className="text-slate-400 mt-2">Manage, Update, or Revoke user permissions across the system</p>
                </div>

                <div className="p-10 space-y-10">
                    {/* Search Section */}
                    <div className="flex flex-col space-y-3">
                        <label className="text-sm font-bold text-slate-500 uppercase ml-1">Find System User</label>
                        <div className="flex gap-4">
                            <input 
                                type="email" 
                                placeholder="Enter user email..."
                                className="flex-1 p-4 bg-slate-50 border-2 border-slate-100 rounded-2xl outline-none focus:border-blue-500 transition-all text-lg"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                            />
                            <button onClick={handleSearch} className="bg-blue-600 hover:bg-blue-700 text-white px-10 py-4 rounded-2xl font-bold shadow-lg shadow-blue-100 transition-all active:scale-95">
                                Search
                            </button>
                        </div>
                    </div>

                    {foundUser && (
                        <div className="border-2 border-slate-100 rounded-[2rem] p-8 space-y-8 animate-in slide-in-from-bottom-5 duration-500">
                            <div className="flex items-center justify-between">
                                <div>
                                    <h3 className="text-2xl font-bold text-slate-800">{foundUser.username}</h3>
                                    <p className="text-slate-500 font-medium">{foundUser.email}</p>
                                </div>
                                <div className="h-14 w-14 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-bold">
                                    ID
                                </div>
                            </div>

                            <div className="grid grid-cols-1 gap-6 pt-6 border-t border-slate-100">
                                <div className="space-y-3">
                                    <label className="text-sm font-bold text-slate-500 uppercase ml-1">Assign or Change Role</label>
                                    <select 
                                        className="w-full p-4 bg-slate-50 border-2 border-slate-100 rounded-2xl outline-none focus:border-blue-500 transition-all font-semibold"
                                        value={selectedRole}
                                        onChange={(e) => setSelectedRole(parseInt(e.target.value))}
                                    >
                                                    <option value="1">Full Administrator (Access All 4 Panels + Security)</option>
                                                    <option value="2">Inventory Supervisor (Waste, Shortage & Dead Stock)</option>
                                                    <option value="3">Assistant (Dashboard & Shortage Only)</option>
                                                    <option value="4">Viewer (Dashboard Only)</option>
                                    </select>
                                </div>

                                <div className="flex gap-4 pt-4">
                                    <button 
                                        onClick={handleAssign}
                                        className="flex-1 bg-slate-900 hover:bg-black text-white py-5 rounded-2xl font-bold shadow-xl transition-all"
                                    >
                                        Update Permissions
                                    </button>
                                    
                                    {/* زر سحب الصلاحيات */}
                                    <button 
                                        onClick={handleRevoke}
                                        className="px-8 bg-red-50 hover:bg-red-100 text-red-600 py-5 rounded-2xl font-bold border border-red-200 transition-all"
                                    >
                                        Revoke Access
                                    </button>
                                </div>
                            </div>
                        </div>
                    )}

                    {status.msg && (
                        <div className={`p-5 rounded-2xl text-center font-bold text-sm ${status.type === 'success' ? 'bg-green-50 text-green-700 border border-green-100' : 'bg-red-50 text-red-700 border border-red-100'}`}>
                            {status.msg}
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
};

export default AssignPermissions;