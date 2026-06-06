import React, { useEffect, useState } from 'react';
import { AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Line } from 'recharts';
import { Target, Award, BrainCircuit, Info, TrendingUp, Clock, RefreshCw } from 'lucide-react';
import { inventoryService } from '../services/inventoryService';
import api from '../services/api'; // استخدام الملف المركزي

const chartData = [
  { name: 'Mon', actual: 105, forecast: 120 },
  { name: 'Tue', actual: 90, forecast: 108 },
  { name: 'Wed', actual: 88, forecast: 100 },
  { name: 'Thu', actual: 95, forecast: 98 },
  { name: 'Fri', actual: 110, forecast: 118 },
  { name: 'Sat', actual: 85, forecast: 95 },
  { name: 'Sun', actual: 98, forecast: 105 },
];

const Dashboard = () => {
  const [data, setData] = useState({ currentBest: [], predictedBest: [], totalBest: [] });
  const [isAiLoading, setIsAiLoading] = useState(false);

  useEffect(() => {
    const loadData = async () => {
      try {
        // استخدام api بدلاً من axios مباشرة لضمان إرسال الكوكيز والـ Proxy
        const response = await api.get('/Analytics/dashboard-intelligent-v2');
        setData(response.data);
      } catch (error) {
        console.error("Error loading dashboard data:", error);
      }
    };
    loadData();
  }, []);

  // دالة التعامل مع تحديث الذكاء الاصطناعي
  const handleAIUpdate = async () => {
    if (!window.confirm("هل تريد تشغيل خوارزميات الذكاء الاصطناعي؟ سيتم تحديث كافة التوقعات بناءً على أحدث بيانات قاعدة البيانات.")) return;
    
    setIsAiLoading(true);
    try {
      const response = await inventoryService.triggerAIUpdate();
      alert(response.message || "تم بدء العملية في الخلفية بنجاح.");
    } catch (err) {
      // التعامل مع الخطأ القادم من الباك أند (مثل شرط المرة واحدة يومياً)
      alert(typeof err === 'string' ? err : "حدث خطأ أو تم الوصول للحد الأقصى للتحديثات اليوم.");
    } finally {
      setIsAiLoading(false);
    }
  };

  return (
    <div className="p-8 bg-[#f1f5f9] min-h-screen space-y-10">
      
      {/* 1. Stat Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <StatCard title="Total Last Week Sales" value={data.totalBest?.[0]?.last || 0} change="+15%" color="bg-indigo-600 text-white" />
        <StatCard title="AI Prediction Accuracy" value="94.2%" color="bg-white text-slate-800" showProgress />
        <StatCard title="Active Alerts" value="1 Pending" color="bg-white text-slate-800" showAlertIcon />
      </div>

      {/* 2. Main Chart Section */}
      <div className="bg-white p-8 rounded-[2.5rem] border border-slate-100 shadow-sm">
        <div className="flex flex-col md:flex-row items-start md:items-center justify-between mb-8 gap-4">
          <h3 className="text-xl font-bold text-slate-800 flex items-center gap-2">
            <TrendingUp className="text-indigo-500" /> Sales Performance vs AI Forecast
          </h3>
          <div className="flex gap-6 text-[10px] font-black uppercase tracking-widest text-slate-400">
            <div className="flex items-center gap-2">
              <span className="w-3 h-3 bg-indigo-500 rounded-full"></span> Actual Sales
            </div>
            <div className="flex items-center gap-2">
              <span className="w-3 h-[2px] bg-cyan-400 border-t border-dashed border-cyan-400"></span> AI Forecast
            </div>
          </div>
        </div>
        <div className="h-[400px] w-full">
          <ResponsiveContainer width="100%" height="100%">
            <AreaChart data={chartData}>
              <defs>
                <linearGradient id="colorSales" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#6366f1" stopOpacity={0.1}/>
                  <stop offset="95%" stopColor="#6366f1" stopOpacity={0}/>
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#f1f5f9" />
              <XAxis dataKey="name" axisLine={false} tickLine={false} tick={{fill: '#94a3b8', fontSize: 12, fontWeight: 600}} />
              <YAxis axisLine={false} tickLine={false} tick={{fill: '#94a3b8', fontSize: 12}} />
              <Tooltip contentStyle={{ borderRadius: '20px', border: 'none', boxShadow: '0 20px 25px rgba(0,0,0,0.05)' }} />
              <Area type="monotone" dataKey="actual" stroke="#6366f1" strokeWidth={4} fillOpacity={1} fill="url(#colorSales)" />
              <Line type="monotone" dataKey="forecast" stroke="#22d3ee" strokeWidth={3} strokeDasharray="8 5" dot={false} />
            </AreaChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* 3. Infographic Lists */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        <InfographicList title="Best Selling (Present)" icon={<Award />} color="bg-indigo-600" barColor="bg-cyan-400" items={data.currentBest || []} valueKey="totalSold" suffix=" piece" />
        <InfographicList title="Prediction (NEXT WEEK)" icon={<Target />} color="bg-emerald-500" barColor="bg-amber-400" items={data.predictedBest || []} valueKey="predictedSales" suffix=" predicted" />
      </div>

      {/* 4. AI Reasoning Hub & Trigger Button */}
      <div className="pt-16 border-t border-slate-200">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 mb-10">
          <div className="flex items-center gap-4 text-slate-900">
            <div className="p-3 bg-indigo-600 text-white rounded-2xl shadow-lg shadow-indigo-200">
              <BrainCircuit size={32} />
            </div>
            <div>
              <h2 className="text-3xl font-black tracking-tight">AI Reasoning Hub</h2>
              <p className="text-slate-500 font-bold text-xs uppercase tracking-widest mt-1">التحليل المنطقي وخوارزميات اتخاذ القرار</p>
            </div>
          </div>

          {/* الزر الاحترافي الجديد */}
          <button 
            onClick={handleAIUpdate}
            disabled={isAiLoading}
            className={`flex items-center gap-3 px-8 py-4 rounded-2xl font-black text-sm uppercase tracking-wider transition-all duration-300 shadow-xl border
              ${isAiLoading 
                ? 'bg-slate-100 text-slate-400 border-slate-200 cursor-not-allowed' 
                : 'bg-white text-indigo-600 border-indigo-100 hover:bg-indigo-600 hover:text-white hover:shadow-indigo-200'}`}
          >
            <RefreshCw size={18} className={isAiLoading ? "animate-spin" : ""} />
            {isAiLoading ? "Processing Algorithms..." : "Run AI Update"}
          </button>
        </div>

        {/* AI Cards Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
          {data.predictedBest?.map((item, index) => (
            <div key={index} className="group relative bg-white rounded-[2.5rem] p-8 shadow-xl border border-slate-50 hover:shadow-2xl hover:-translate-y-2 transition-all duration-500 overflow-hidden">
              <div className="absolute -right-10 -top-10 w-32 h-32 bg-indigo-50 rounded-full opacity-0 group-hover:opacity-100 transition-opacity duration-500 -z-0"></div>
              <div className="relative z-10">
                <div className="flex justify-between items-start mb-6">
                  <h3 className="text-xl font-black text-slate-800 group-hover:text-indigo-600 transition-colors">{item.name || item.Name}</h3>
                  <div className="bg-slate-50 p-2 rounded-xl text-slate-400 group-hover:bg-indigo-50 group-hover:text-indigo-500 transition-all"><Info size={18} /></div>
                </div>
                <div className="relative">
                  <div className="absolute left-0 top-0 bottom-0 w-1 bg-gradient-to-b from-indigo-500 to-cyan-400 rounded-full"></div>
                  <div className="pl-6">
                    <p className="text-sm text-slate-600 leading-relaxed font-medium italic">"{item.justification || item.logicJustification || "No justification available"}"</p>
                  </div>
                </div>
                <div className="mt-8 pt-6 border-t border-slate-50 flex items-center justify-between">
                  <div className="flex flex-col">
                    <span className="text-[10px] font-black text-slate-400 uppercase">Confidence</span>
                    <span className="text-sm font-black text-emerald-500">{item.confidence || "94.2%"}</span>
                  </div>
                  <div className="flex flex-col text-right">
                    <span className="text-[10px] font-black text-slate-400 uppercase">Trend Impact</span>
                    <span className="text-sm font-black text-indigo-500">{item.seasonImpact || "High"}</span>
                  </div>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

// StatCard Component
const StatCard = ({ title, value, change, color, showProgress, showAlertIcon }) => (
  <div className={`p-8 rounded-[2rem] shadow-xl border border-slate-50 ${color}`}>
    <p className="text-xs font-bold uppercase opacity-70 mb-2">{title}</p>
    <p className="text-4xl font-black">{value}</p>
    {change && <p className="text-sm font-medium text-emerald-400 mt-1">{change} ↑</p>}
    {showProgress && <div className="w-full h-2 bg-slate-100 rounded-full mt-4"><div className="w-[94%] h-full bg-cyan-400 rounded-full"></div></div>}
    {showAlertIcon && <div className="mt-4 text-emerald-400"><Clock size={20}/></div>}
  </div>
);

// InfographicList Component
const InfographicList = ({ title, icon, color, barColor, items, valueKey, suffix }) => (
  <div className="bg-white rounded-[2.5rem] shadow-xl p-8 border border-slate-50">
    <div className="flex items-center gap-4 mb-8 text-slate-900">
      <div className={`p-4 rounded-2xl ${color} text-white`}>{icon}</div>
      <h2 className="text-2xl font-black">{title}</h2>
    </div>
    <div className="space-y-5">
      {items.map((item, idx) => (
        <div key={idx} className="space-y-1">
          <div className="flex justify-between text-sm font-bold">
            <span>{item.name}</span>
            <span>{item[valueKey]?.toFixed(0)}{suffix}</span>
          </div>
          <div className="w-full h-2 bg-slate-100 rounded-full overflow-hidden">
            <div className={`h-full ${barColor} rounded-full`} 
                 style={{ width: items[0][valueKey] ? `${(item[valueKey] / items[0][valueKey]) * 100}%` : '0%' }}></div>
          </div>
        </div>
      ))}
    </div>
  </div>
);

export default Dashboard;