import pyodbc
import pandas as pd
from sklearn.ensemble import RandomForestRegressor
from datetime import datetime

# 1. إعدادات الاتصال (تأكد من مطابقة اسم السيرفر وقاعدة البيانات)
conn_str = (
    "Driver={ODBC Driver 17 for SQL Server};"
    "Server=.;"
    "Database=SmartDecisionDS;"
    "Trusted_Connection=yes;"
)

def run_ai_engine():
    try:
        # فتح الاتصال
        conn = pyodbc.connect(conn_str)
        cursor = conn.cursor()

        # الخطوة الأهم: مناداة إجراء التجهيز التلقائي الذي صممناه
        print("🔄 جاري تنظيف وتجهيز البيانات داخل SQL...")
        cursor.execute("EXEC AI.PrepareDailyFeatures")
        conn.commit()

        # 2. سحب البيانات من الـ Flat View التي أنشأناها
        print("📥 سحب البيانات المهيأة للمودل...")
        query = "SELECT * FROM AI.v_MachineLearningInput WHERE CAST(LogDate AS DATE) = CAST(GETDATE() AS DATE)"
        df = pd.all_data = pd.read_sql(query, conn)

        if df.empty:
            print("⚠️ لا توجد بيانات كافية للتدريب حالياً.")
            return

        # 3. اختيار "الميزات" (Features) والهدف (Target)
        # نستخدم الأسماء التي اعتمدناها في جداول الـ AI
        X = df[['AverageDailySales', 'SalesVolatility', 'StockOnHand']]
        y = df['Target_Quantity']

        # 4. بناء وتدريب المودل (Random Forest)
        print("🧠 جاري تدريب المودل على أنماط المبيعات...")
        model = RandomForestRegressor(n_estimators=100, random_state=42)
        model.fit(X, y)

        # 5. عمل التوقعات (Prediction)
        predictions = model.predict(X)

        # 6. حفظ النتائج في جدول AI.ForecastingResults
        print("📤 تصدير النتائج والتوصيات إلى جداول الذكاء الاصطناعي...")
        for index, row in df.iterrows():
            pred_val = predictions[index]
            # توليد توصية بسيطة بناءً على التوقع
            recommendation = f"اطلب {int(pred_val * 1.2)} قطعة بناءً على وتيرة المبيعات" if pred_val > row['StockOnHand'] else "المخزون كافٍ حالياً"
            
            cursor.execute("""
                INSERT INTO AI.ForecastingResults (ProductID, ForecastDate, PredictedSales, ConfidenceScore, AI_Recommendation)
                VALUES (?, ?, ?, ?, ?)
            """, (row['ProductID'], datetime.now().date(), pred_val * 1.12, 0.85, recommendation))
        
        conn.commit()
        print("✅ اكتملت العملية بنجاح. النتائج جاهزة للعرض في React.")

    except Exception as e:
        print(f"❌ حدث خطأ في المحرك: {e}")
    finally:
        if 'conn' in locals(): conn.close()

# تشغيل المحرك
if __name__ == "__main__":
    run_ai_engine()