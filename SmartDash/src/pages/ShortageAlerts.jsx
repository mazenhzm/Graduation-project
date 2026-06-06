import React, { useEffect, useState } from 'react';
import { PackageSearch, ShoppingCart, Loader2 } from 'lucide-react';
import { alertService } from '../services/dataService';
import axios from 'axios';

axios.defaults.withCredentials = true; 
axios.defaults.baseURL = 'https://localhost:7234/api';

const ShortageAlerts = () => {
  const [alerts, setAlerts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const data = await alertService.getShortageAlerts();
        setAlerts(data);
      } catch (error) {
        console.error("Failed to fetch shortage alerts", error);
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  const handleApply = async (item) => {
    const pId = item.productId || item.ProductID || item.id;
    const decisionData = {
        ProductId: pId,
        DecisionType: "Stock Requirements",
        SuggestedAction: String(item.orderQty),
        AppliedAction: `Approved AI Suggestion`,
        Justification: item.justification
    };

    try {
      console.log("Sending Decision:", decisionData); 
        await axios.post('https://localhost:7234/api/Decisions/apply', decisionData);
        alert("Decision Applied & Archived!");
        // تحديث البيانات محلياً لإخفاء الزر
        //loadData();
        fetchAlerts();  
    } catch (error) {
        console.error("Apply failed", error);
    }
};

  if (loading) return (
    <div className="flex flex-col h-[60vh] items-center justify-center text-slate-500 gap-4">
      <Loader2 className="animate-spin text-indigo-600" size={48} />
      <p className="font-bold">Calculating Stock Requirements...</p>
    </div>
  );



  return (
    <div className="space-y-6 animate-in slide-in-from-bottom duration-700">
      <h1 className="text-2xl font-black text-slate-900">Inventory Shortage Intelligence</h1>
      
      <div className="grid grid-cols-1 gap-4">
        {alerts.map((item) => (
          <div key={item.id} className="bg-white p-1 rounded-[2.5rem] border border-slate-100 shadow-sm overflow-hidden group">
            <div className="p-6 flex flex-col md:flex-row items-center gap-8">
              <div className="w-20 h-20 bg-indigo-50 rounded-3xl flex items-center justify-center text-indigo-600">
                <PackageSearch size={32} />
              </div>
              
              <div className="flex-1">
                <h3 className="text-xl font-black text-slate-800">{item.name}</h3>
                <div className="flex gap-4 mt-2">
                  <span className="text-xs font-bold text-red-500 bg-red-50 px-3 py-1 rounded-lg">Out in: {item.predictedOut}</span>
                  <span className="text-xs font-bold text-slate-400 font-mono tracking-tighter">Current Stock: {item.currentStock} units</span>
                </div>
              </div>

              <div className="flex items-center gap-10 px-8">
                <div className="text-center">
                  <p className="text-[10px] font-bold text-slate-400 uppercase">Suggested Order</p>
                  <p className="text-xs font-bold text-slate-400 font-mono tracking-tighter">{item.justification}</p>
                  <p className="text-2xl font-black text-indigo-600"> +{item.orderQty}</p>
                </div>
                <button
                onClick={() => handleApply(item)} 
                className="bg-indigo-600 text-white p-4 rounded-2xl shadow-lg shadow-indigo-200 hover:scale-105 transition-transform">
                  <ShoppingCart size={20} />
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default ShortageAlerts;