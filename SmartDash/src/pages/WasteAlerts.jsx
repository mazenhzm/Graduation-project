import React, { useEffect, useState } from 'react';
import { AlertTriangle, Tag, ArrowRightCircle, Loader2, CheckCircle2 } from 'lucide-react';
import { alertService } from '../services/dataService';
import axios from 'axios';

axios.defaults.withCredentials = true; 
axios.defaults.baseURL = 'https://localhost:7234/api';

const WasteAlerts = () => {
  const [alerts, setAlerts] = useState([]);
  const [loading, setLoading] = useState(true);

  // دالة جلب البيانات معزولة لنتمكن من استدعائها عند التحديث
  const fetchAlerts = async () => {
    try {
      const data = await alertService.getWasteAlerts();
      setAlerts(data);
    } catch (error) {
      console.error("Failed to fetch waste alerts", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAlerts();
  }, []);

  const handleApply = async (item) => {
    // التحقق من هوية المنتج لضمان عدم إرسال قيم فارغة للسيرفر (حل خطأ 400)
    const pId = item.productId || item.ProductID || item.id;
    
    if (!pId) {
      alert("Error: Product ID is missing in the data!");
      return;
    }

    const decisionData = {
        ProductId: pId,
        DecisionType: "Waste Liquidation",
        SuggestedAction: item.decision || "Apply Discount",
        AppliedAction: `Approved AI Suggestion`,
        Justification: item.justification || "Automated waste management plan"
    };

    try {
        console.log("Sending Decision:", decisionData); // للتأكد في الكونسول
        await axios.post('https://localhost:7234/api/Decisions/apply', decisionData);
        alert("Success: Decision Applied & Archived!");
        
        // تحديث القائمة بعد التطبيق
        fetchAlerts(); 
    } catch (error) {
        console.error("Apply failed", error.response?.data || error.message);
        alert("Error: Failed to apply decision. Check console for details.");
    }
  };

  if (loading) return (
    <div className="flex flex-col h-[60vh] items-center justify-center text-slate-500 gap-4">
      <Loader2 className="animate-spin text-orange-500" size={48} />
      <p className="font-bold">Analyzing Expiry Dates...</p>
    </div>
  );

  return (
    <div className="space-y-6 animate-in slide-in-from-bottom duration-700">
      <div className="flex justify-between items-end">
        <div>
          <h1 className="text-2xl font-black text-slate-900">Waste Management</h1>
          <p className="text-slate-500 font-medium text-sm">Products nearing expiration with AI liquidation plans.</p>
        </div>
        <span className="text-xs font-bold text-orange-500 bg-orange-50 px-3 py-1 rounded-full border border-orange-100">
          {alerts.length} Items at Risk
        </span>
      </div>

      <div className="grid gap-4">
        {alerts.map((item, index) => (
          /* حل مشكلة الـ key عبر استخدام الـ ID أو الـ Index كخيار أخير */
          <div key={item.productId || item.ProductID || item.id || index} 
               className="bg-white border border-slate-100 p-6 rounded-[2rem] shadow-sm hover:shadow-md transition-all flex flex-col md:flex-row items-center justify-between gap-6">
            
            <div className="flex items-center gap-4 flex-1">
              <div className={`p-4 rounded-2xl ${item.risk === 'Critical' ? 'bg-red-50 text-red-500' : 'bg-orange-50 text-orange-500'}`}>
                <AlertTriangle size={24} />
              </div>
              <div>
                <h3 className="font-bold text-slate-800 text-lg">{item.name || item.Name}</h3>
                <p className="text-sm text-slate-400">Expires on: <span className="text-slate-600 font-bold">{item.expiry || item.Expiry}</span></p>
              </div>
            </div>

            <div className="bg-slate-50 px-6 py-3 rounded-2xl border border-slate-100 min-w-[300px]">
              <p className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Decision Support</p>
              <p className="text-sm font-bold text-slate-700 mt-1 flex items-center gap-2">
                <Tag size={16} className="text-indigo-500" /> {item.decision || "Price Adjustment"}
              </p>
            </div>

            <button 
              onClick={() => handleApply(item)} 
              className="bg-slate-900 text-white px-6 py-3 rounded-xl text-sm font-bold flex items-center gap-2 hover:bg-indigo-600 transition-all active:scale-95"
            >
              Execute Action <ArrowRightCircle size={18} />
            </button>
          </div>
        ))}
      </div>
    </div>
  );
};

export default WasteAlerts;