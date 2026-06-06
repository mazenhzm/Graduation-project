import React, { useEffect, useState } from 'react';
import { TrendingUp, TrendingDown, Lightbulb, Target, Award, ArrowUpRight } from 'lucide-react';
import { inventoryService } from '../services/inventoryService';

const AIInsights = () => {
    const [insights, setInsights] = useState([]);

    useEffect(() => {
        const loadData = async () => {
            const data = await inventoryService.getAIInsights(); // يتم تعريفه في الـ Service
            setInsights(data);
        };
        loadData();
    }, []);

    return (
        <div className="p-8 bg-[#f8fafc] min-h-screen font-sans">
            {/* Header */}
            <div className="mb-10">
                <h1 className="text-4xl font-black text-slate-900 mb-2">AI Market Intelligence</h1>
                <p className="text-slate-500 font-medium">التحليل التنبؤي للمبيعات وتفسير الموسمية المدعوم بالذكاء الاصطناعي</p>
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-2 gap-10">
                
                {/* قائمة الإنفوجرافيك: توقعات الأسبوع القادم */}
                <div className="bg-white rounded-[2.5rem] shadow-xl shadow-slate-200/50 p-8 border border-slate-100">
                    <div className="flex items-center gap-3 mb-8">
                        <div className="p-3 bg-indigo-600 rounded-2xl text-white">
                            <Target size={24} />
                        </div>
                        <h2 className="text-2xl font-black text-slate-800">توقعات الأسبوع القادم</h2>
                    </div>

                    <div className="space-y-4">
                        {insights.map((item, index) => (
                            <div key={index} className="group relative flex items-center gap-6 p-4 rounded-3xl hover:bg-slate-50 transition-all border border-transparent hover:border-slate-100">
                                {/* Rank Infographic */}
                                <div className={`w-12 h-12 flex-shrink-0 flex items-center justify-center rounded-2xl font-black text-xl 
                                    ${index === 0 ? 'bg-amber-100 text-amber-600' : 'bg-slate-100 text-slate-400'}`}>
                                    {item.rank}
                                </div>

                                <div className="flex-1">
                                    <h3 className="font-bold text-slate-800 text-lg">{item.productName}</h3>
                                    <div className="flex items-center gap-4 mt-1">
                                        <span className="text-sm font-bold text-indigo-600 bg-indigo-50 px-2 py-0.5 rounded-lg">
                                            متوقع: {item.predictedSales.toFixed(0)} قطعة
                                        </span>
                                        <div className={`flex items-center gap-1 text-sm font-black ${item.growthRate >= 0 ? 'text-emerald-500' : 'text-rose-500'}`}>
                                            {item.growthRate >= 0 ? <TrendingUp size={14}/> : <TrendingDown size={14}/>}
                                            {Math.abs(item.growthRate).toFixed(1)}%
                                        </div>
                                    </div>
                                </div>

                                {/* التحليل المنطقي المختصر عند التحويم */}
                                <div className="opacity-0 group-hover:opacity-100 transition-opacity absolute right-4 bg-slate-900 text-white text-[10px] p-3 rounded-2xl w-48 shadow-2xl z-10 pointer-events-none">
                                    <div className="flex gap-1 mb-1 text-amber-400 font-bold uppercase"><Lightbulb size={12}/> AI Logic:</div>
                                    {item.justification}
                                </div>
                            </div>
                        ))}
                    </div>
                </div>

                {/* بطاقة التفسير والذكاء (The Explainability) */}
                <div className="space-y-6">
                    <div className="bg-indigo-900 rounded-[2.5rem] p-8 text-white relative overflow-hidden">
                        <div className="relative z-10">
                            <h2 className="text-2xl font-bold mb-4">لماذا يجب أن تثق في هذا التوقع؟</h2>
                            <div className="space-y-4">
                                {insights.slice(0, 3).map((item, i) => (
                                    <div key={i} className="bg-white/10 backdrop-blur-md p-4 rounded-2xl border border-white/10">
                                        <p className="text-xs font-black text-indigo-300 uppercase mb-1">{item.productName}</p>
                                        <p className="text-sm leading-relaxed italic text-indigo-50 font-medium">
                                            "{item.justification}"
                                        </p>
                                    </div>
                                ))}
                            </div>
                        </div>
                        {/* Background Decoration */}
                        <div className="absolute top-[-20%] right-[-10%] w-64 h-64 bg-indigo-500/20 rounded-full blur-3xl"></div>
                    </div>
                    
                    {/* إحصائية دقة الموديل */}
                    <div className="bg-emerald-500 rounded-[2.5rem] p-8 text-white flex justify-between items-center">
                        <div>
                            <p className="text-sm font-bold uppercase opacity-80">AI Confidence Score</p>
                            <p className="text-4xl font-black">88.4%</p>
                        </div>
                        <div className="bg-white/20 p-4 rounded-3xl">
                            <Award size={40} />
                        </div>
                    </div>
                </div>

            </div>
        </div>
    );
};

export default AIInsights;