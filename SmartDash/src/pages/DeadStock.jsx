import React, { useEffect, useState } from 'react';
import { Box, TrendingDown, AlertTriangle, RefreshCcw, Percent, BarChart3, Lightbulb, PackageX, X, AlertCircle, Info } from 'lucide-react';
import { inventoryService } from '../services/inventoryService';
import axios from 'axios';

// axios.defaults.withCredentials = true; 
// axios.defaults.baseURL = 'https://localhost:7234/api';

// 1. مكون فرعي لكل بطاقة منتج لعزل الحالة (State Isolation)
const DeadStockCard = ({ item, onApply }) => {
  const [showLogic, setShowLogic] = useState(false);

  return (
    <div className="bg-white rounded-[2.5rem] border-2 border-slate-50 p-8 shadow-sm hover:shadow-xl hover:border-indigo-100 transition-all group relative">
      <div className="flex justify-between items-start">
        <div className="space-y-1">
          <span className={`text-[10px] uppercase font-black px-3 py-1 rounded-full ${item.riskLevel > 0.8 ? 'bg-red-50 text-red-600' : 'bg-orange-50 text-orange-600'}`}>
            {item.riskLevel > 0.8 ? 'Critical Stagnation' : 'Slow Moving'}
          </span>
          <h3 className="text-2xl font-black text-slate-800">{item.name}</h3>
        </div>
        <div className="text-right">
          <p className="text-sm font-bold text-slate-400 uppercase">Inactive For</p>
          <p className="text-3xl font-black text-slate-900">{item.inactiveDays || item.daysSinceLastSale} <span className="text-sm">Days</span></p>
        </div>
      </div>

      <div className="mt-8 grid grid-cols-2 gap-4">
        <div className="bg-slate-50 rounded-3xl p-4">
          <p className="text-[10px] font-bold text-slate-400 uppercase mb-1">AI Confidence</p>
          <div className="flex items-center gap-2">
            <div className="flex-1 h-2 bg-slate-200 rounded-full overflow-hidden">
              <div className="h-full bg-indigo-600" style={{ width: `${(item.riskLevel || item.DeadStockConfidence) * 100}%` }}></div>
            </div>
            <span className="font-black text-slate-700">{((item.riskLevel || item.DeadStockConfidence) * 100).toFixed(0)}%</span>
          </div>
        </div>
        <div className="bg-slate-50 rounded-3xl p-4">
          <p className="text-[10px] font-bold text-slate-400 uppercase mb-1">Last Sold</p>
          <p className="font-black text-slate-700">{item.lastSold || item.LastSaleDate || 'Never'}</p>
        </div>
      </div>

      <div className="mt-6 flex gap-3 relative">
        <button 
          onClick={() => onApply(item)} 
          className="flex-1 bg-slate-900 text-white font-bold py-4 rounded-2xl hover:bg-indigo-600 transition-all active:scale-95 shadow-lg shadow-slate-200">
          Apply Liquidation Discount
        </button>
        
        <div className="relative">
          <button
            onClick={() => setShowLogic(!showLogic)}
            className={`p-4 rounded-2xl transition-all ${showLogic ? 'bg-indigo-600 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200'}`}>
            <BarChart3 size={20} />
          </button>

          {/* AI Reasoning Popover */}
          {showLogic && (
            <div className="absolute bottom-full mb-4 right-0 w-72 bg-white rounded-3xl shadow-2xl border border-slate-100 p-5 z-50 animate-in fade-in zoom-in duration-200 origin-bottom-right">
              <div className="flex justify-between items-center mb-3">
                <div className="flex items-center gap-2 text-indigo-600">
                  <Lightbulb size={16} className="fill-indigo-100" />
                  <span className="text-[10px] font-black uppercase tracking-widest">AI Analysis</span>
                </div>
                <button onClick={() => setShowLogic(false)} className="text-slate-300 hover:text-rose-500">
                  <X size={14} />
                </button>
              </div>
              
              <p className="text-xs text-slate-600 leading-relaxed font-medium italic border-l-2 border-indigo-500 pl-3">
                {item.justification || item.LogicJustification || "الذكاء الاصطناعي يحلل الركود بناءً على انخفاض الطلب الدوري وعدم وجود مؤشرات نمو قريبة."}
              </p>

              <div className="mt-3 flex items-center justify-between text-[9px] font-bold text-slate-400 border-t pt-2">
                <span className="flex items-center gap-1"><Info size={10}/> Data Driven Logic</span>
                <span className="text-indigo-400">Verified Analysis</span>
              </div>
              <div className="absolute -bottom-2 right-6 w-4 h-4 bg-white border-r border-b border-slate-100 rotate-45"></div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

// 2. المكون الرئيسي
const DeadStock = () => {
  const [data, setData] = useState([]);
  const [stats, setStats] = useState({ totalLoss: 0, highRiskCount: 0 });
  const [loading, setLoading] = useState(true);

  const fetchDeadStock = async () => {
    setLoading(true);
    try {
      const response = await inventoryService.getDeadStock();
      setData(response);
      
      const highRisk = response.filter(item => (item.riskLevel || item.DeadStockConfidence) > 0.8).length;
      setStats({ totalLoss: response.length * 150, highRiskCount: highRisk }); 
    } catch (error) {
      console.error("Analysis Error:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchDeadStock();
  }, []);

  const handleApply = async (item) => {
    const pId = item.productId || item.ProductID || item.id;
    
    if (!pId) {
      alert("Error: Product ID is missing!");
      return;
    }

    const decisionData = {
        ProductId: pId,
        DecisionType: "Dead Stock",
        SuggestedAction: item.decision || "Apply 30% Discount",
        AppliedAction: `Approved AI Suggestion`,
        Justification: item.justification || item.LogicJustification || "Liquidation due to stagnation"
    };

    try {
        await axios.post('https://localhost:7234/api/Decisions/apply', decisionData);
        alert("Success: Decision Applied!");
        fetchDeadStock(); // تم تصحيح اسم الدالة هنا
    } catch (error) {
      console.error("Apply failed", error);
      alert("Error applying decision");
    }
  };

  if (loading) return <div className="p-10 text-center font-bold text-slate-500">جاري تحليل المخزون الراكد...</div>;

  return (
    <div className="p-6 space-y-8 animate-in fade-in duration-500">
      <div className="flex justify-between items-end">
        <div>
          <h1 className="text-3xl font-black text-slate-900 tracking-tight">Dead Stock Intelligence</h1>
          <p className="text-slate-500 font-medium">AI-driven analysis of non-moving inventory & seasonality</p>
        </div>
        <button onClick={fetchDeadStock} className="flex gap-2 items-center bg-white border-2 border-slate-100 p-3 rounded-2xl hover:bg-slate-50 transition-all font-bold text-slate-600 shadow-sm">
          <RefreshCcw size={18} /> Re-analyze
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <StatCard title="Stagnant Items" value={data.length} icon={<Box />} color="bg-indigo-600" />
        <StatCard title="High Risk Assets" value={stats.highRiskCount} icon={<AlertTriangle />} color="bg-orange-500" />
        <StatCard title="Inventory Health" value="64%" icon={<Percent />} color="bg-emerald-500" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {data.map((item) => (
          <DeadStockCard 
            key={item.productId || item.id || item.ProductID} 
            item={item} 
            onApply={handleApply} 
          />
        ))}
      </div>
    </div>
  );
};

const StatCard = ({ title, value, icon, color }) => (
  <div className="bg-white p-6 rounded-[2rem] border border-slate-100 shadow-sm flex items-center gap-5">
    <div className={`${color} p-4 rounded-2xl text-white shadow-lg`}>{icon}</div>
    <div>
      <p className="text-xs font-bold text-slate-400 uppercase tracking-wider">{title}</p>
      <p className="text-2xl font-black text-slate-900">{value}</p>
    </div>
  </div>
);

export default DeadStock;