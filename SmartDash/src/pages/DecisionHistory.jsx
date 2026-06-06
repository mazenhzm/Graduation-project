import React, { useEffect, useState } from 'react';
import { History, CheckCircle, Calendar, Tag } from 'lucide-react';
import axios from 'axios';

const DecisionHistory = () => {
    const [history, setHistory] = useState([]);

    useEffect(() => {
        const fetchHistory = async () => {
            const res = await axios.get('https://localhost:7234/api/Decisions/history');
            setHistory(res.data);
        };
        fetchHistory();
    }, []);

    return (
        <div className="p-10 bg-[#f1f5f9] min-h-screen">
            <div className="flex items-center gap-4 mb-10">
                <div className="p-4 bg-white rounded-3xl shadow-xl text-indigo-600">
                    <History size={32} />
                </div>
                <div>
                    <h1 className="text-4xl font-black text-slate-900">Decision Archive</h1>
                    <p className="text-slate-500 font-bold">سجل تاريخي للقرارات المتخذة بناءً على توصيات الذكاء الاصطناعي</p>
                </div>
            </div>

            <div className="space-y-6">
                {history.map((log, index) => (
                    <div key={index} className="bg-white rounded-[2.5rem] p-8 shadow-xl border border-white flex flex-col md:flex-row justify-between items-center gap-6">
                        <div className="flex items-center gap-6">
                            <div className="w-16 h-16 bg-emerald-50 text-emerald-500 rounded-3xl flex items-center justify-center shadow-inner">
                                <CheckCircle size={30} />
                            </div>
                            <div>
                                <h3 className="text-xl font-black text-slate-800">{log.ProductName}</h3>
                                <div className="flex gap-4 mt-1 text-sm font-bold text-slate-400">
                                    <span className="flex items-center gap-1"><Calendar size={14}/> {new Date(log.ExecutionDate).toLocaleDateString()}</span>
                                    <span className="flex items-center gap-1"><Tag size={14}/> {log.DecisionType}</span>
                                </div>
                            </div>
                        </div>

                        <div className="flex-1 px-10 border-x border-slate-100 italic text-slate-500 text-sm">
                            "{log.JustificationSnapshot}"
                        </div>

                        <div className="text-right">
                            <p className="text-xs font-black text-slate-400 uppercase mb-1">Applied Action</p>
                            <p className="text-lg font-black text-indigo-600">{log.AppliedAction}</p>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default DecisionHistory;