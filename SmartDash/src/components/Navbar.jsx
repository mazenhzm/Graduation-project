import React from 'react';
import { Link, useLocation } from 'react-router-dom';
import { LayoutDashboard, Trash2, PackageSearch, Hourglass, Menu } from 'lucide-react';

const Navbar = () => {
  const location = useLocation();
  
  // 1. جلب البيانات من localStorage (المسار الجديد بدلاً من التوكن)
  const isAuthenticated = localStorage.getItem('isAuthenticated') === 'true';
  const username = localStorage.getItem('username') || 'User';
  
  // جلب الصلاحيات كمصفوفة
  const userPermissions = JSON.parse(localStorage.getItem('user_permissions') || '[]');

  // 2. إخفاء الـ Navbar في صفحة تسجيل الدخول أو إذا لم يكن المستخدم مسجلاً
  if (location.pathname === '/login' || !isAuthenticated) {
    return null;
  }

  const isAdmin = userPermissions.includes('MANAGE_USERS');

  const handleLogout = () => {
    // تنظيف كل البيانات عند الخروج
    localStorage.clear();
    window.location.href = '/login'; 
  };
  
  const isActive = (path) => location.pathname === path ? 'text-cyan-400' : 'text-slate-300 hover:text-white';

  return (
    <nav className="bg-slate-900 border-b border-slate-800 sticky top-0 z-50">
      <div className="max-w-7xl mx-auto px-6">
        <div className="flex justify-between items-center h-16">
          
          {/* Logo */}
          <div className="flex items-center space-x-3">
            <div className="w-8 h-8 bg-gradient-to-br from-cyan-400 to-indigo-600 rounded-lg shadow-lg shadow-cyan-500/20"></div>
            <span className="text-xl font-extrabold tracking-tight text-white">
              SMART<span className="text-cyan-400">RETAIL</span>
            </span>
          </div>

          {/* Links (تعتمد الآن على المصفوفة المحلية) */}
          <div className="hidden md:flex items-center space-x-8 font-medium text-sm">
            {userPermissions.includes('MANAGE_USERS') && (
              <Link to="/dashboard" className={`flex items-center gap-2 transition-colors ${isActive('/dashboard')}`}>
                <LayoutDashboard size={18} /> Dashboard
              </Link>
            )}
            
            {userPermissions.includes('VIEW_WASTE') && (
              <Link to="/waste" className={`flex items-center gap-2 transition-colors ${isActive('/waste')}`}>
                <Trash2 size={18} /> Waste Alerts
              </Link>
            )}
            
            {userPermissions.includes('VIEW_FORECAST') && (
              <Link to="/shortage" className={`flex items-center gap-2 transition-colors ${isActive('/shortage')}`}>
                <PackageSearch size={18} /> Shortage
              </Link>
            )}
            
            {userPermissions.includes('MANAGE_USERS') && (
              <Link to="/deadstock" className={`flex items-center gap-2 transition-colors ${isActive('/deadstock')}`}>
                <Hourglass size={18} /> Dead Stock
              </Link>
            )}
          </div>

          {/* User Section */}
          <div className="flex items-center gap-4">
            <div className="text-right hidden sm:block">
              <p className="text-[10px] text-slate-400 uppercase font-black tracking-tighter">AI Status</p>
              <p className="text-[10px] text-green-400 flex items-center justify-end gap-1 font-bold">
                <span className="animate-pulse">●</span> Online
              </p>
            </div>
            
            <div className="w-10 h-10 rounded-xl bg-slate-800 border border-slate-700 flex items-center justify-center text-cyan-400 font-black shadow-inner">
              {username.charAt(0).toUpperCase()}
            </div>

            <div className="relative group">
                <button className="bg-slate-800 p-2.5 rounded-xl text-slate-300 hover:bg-slate-700 transition-all border border-slate-700">
                    <Menu size={18} />
                </button>
                
                {/* Dropdown Menu */}
                <div className="absolute right-0 hidden group-hover:block bg-white shadow-2xl rounded-2xl p-2 w-56 border border-slate-100 mt-2 z-[60] overflow-hidden animate-in fade-in slide-in-from-top-2">
                    <div className="px-4 py-3 border-b border-slate-50 mb-1">
                      <p className="text-[10px] font-black text-slate-400 uppercase">Current User</p>
                      <p className="text-sm font-bold text-slate-800 truncate">{username}</p>
                    </div>

                    {isAdmin && (
                      <Link to="/AssignPermissions" className="block px-4 py-2 text-sm text-slate-600 hover:bg-slate-50 hover:text-indigo-600 rounded-xl font-bold transition-colors">
                          Assign Permissions
                      </Link>
                    )}
                    
                    <Link to="/DecisionHistory" className="block px-4 py-2 text-sm text-slate-600 hover:bg-slate-50 hover:text-indigo-600 rounded-xl font-bold transition-colors">
                        Decision History
                    </Link>

                    <hr className="my-1 border-slate-50" />
                    
                    <button onClick={handleLogout} className="w-full text-left px-4 py-2 text-sm text-red-500 hover:bg-red-50 rounded-xl font-bold transition-colors">
                        Logout
                    </button>
                </div>
            </div>
          </div>

        </div>
      </div>
    </nav>
  );
};

export default Navbar;