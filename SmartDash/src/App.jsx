import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import Navbar from './components/Navbar';
import Dashboard from './pages/Dashboard';
import DecisionHistory from './pages/DecisionHistory';
import WasteAlerts from './pages/WasteAlerts';
import ShortageAlerts from './pages/ShortageAlerts';
import DeadStock from './pages/DeadStock';
import AssignPermissions from './pages/AssignPermissions';
import ProtectedRoute from './components/ProtectedRoute';

function App() {
  // التعديل الأمني: التحقق من العلامة التي وضعناها في LoginPage
  const checkAuth = () => {
    return localStorage.getItem('isAuthenticated') === 'true';
  };

  return (
    <Router>
      <div className="min-h-screen bg-slate-50">
        
        {/* إظهار الهيدر فقط إذا كان المستخدم مسجل دخول */}
        {checkAuth() && <Navbar />}
        
        <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
          <Routes>
            {/* المسارات العامة */}
            <Route path="/login" element={<LoginPage />} />
            <Route path="/" element={<Navigate to="/login" replace />} />

            {/* المسارات المحمية - تأكد من مطابقة الروابط لما هو موجود في الـ Navbar */}
            <Route 
              path="/dashboard" 
              element={
                <ProtectedRoute requiredPermission="MANAGE_USERS">
                  <Dashboard />
                </ProtectedRoute>
              }
            />
            
            <Route 
              path="/waste" 
              element={
                <ProtectedRoute requiredPermission="VIEW_WASTE">
                  <WasteAlerts />
                </ProtectedRoute>
              }
            />

            <Route 
              path="/shortage" 
              element={
                <ProtectedRoute requiredPermission="VIEW_FORECAST">
                  <ShortageAlerts />
                </ProtectedRoute>
              }
            />

            <Route 
              path="/deadstock" 
              element={
                <ProtectedRoute requiredPermission="MANAGE_USERS">
                  <DeadStock />
                </ProtectedRoute>
              }
            />

            <Route 
              path="/AssignPermissions" 
              element={
                <ProtectedRoute requiredPermission="MANAGE_USERS">
                  <AssignPermissions />
                </ProtectedRoute>
              } 
            />

            <Route 
              path="/DecisionHistory" 
              element={
                <ProtectedRoute requiredPermission="MANAGE_USERS">
                  <DecisionHistory />
                </ProtectedRoute>
              } 
            />

            {/* مسار للطوارئ في حال كتابة رابط خطأ */}
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </main>
      </div>
    </Router>
  );
}

export default App;