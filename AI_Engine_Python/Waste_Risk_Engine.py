import pyodbc
import pandas as pd
from sklearn.ensemble import RandomForestRegressor
from datetime import datetime

# إعدادات الاتصال (نفس الإعدادات السابقة لضمان الاستقرار)
conn_str = (
    "Driver={ODBC Driver 17 for SQL Server};"
    "Server=.;"
    "Database=SmartDecisionDS;"
    "Trusted_Connection=yes;"
)

def run_waste_risk_engine():
    try:
        conn = pyodbc.connect(conn_str)
        cursor = conn.cursor()

        # داخل كود البايثون
        cursor.execute("EXEC AI.PrepareComprehensiveData")
        conn.commit()

        # 1. سحب البيانات من الـ View المخصصة للهوالك التي أنشأناها
        print("📥 جاري سحب بيانات الصلاحية والمبيعات...")
        query = "SELECT * FROM AI.v_WastePredictionInput"
        df = pd.read_sql(query, conn)

        if df.empty:
            print("⚠️ لا توجد منتجات قابلة للتلف حالياً لمعالجتها.")
            return

        # 2. تحضير الميزات (Features)
        # نستخدم: متوسط المبيع، التذبذب، الكمية الحالية، والأيام المتبقية للصلاحية
        X = df[['AverageDailySales', 'SalesVolatility', 'StockOnHand', 'DaysToExpiry']]
        
        # الهدف (Target): هو الكمية التي ضاعت سابقاً (PastWaste) ليتعلم منها المودل
        y = df['PastWaste']

        # 3. تدريب المودل الثاني (محرك المخاطر)
        print("🧠 جاري تحليل أنماط الهوالك السابقة...")
        waste_model = RandomForestRegressor(n_estimators=100, random_state=42)
        waste_model.fit(X, y)

        # 4. التنبؤ بالهوالك المستقبلية (Potential Waste)
        predicted_waste = waste_model.predict(X)

        # 5. تصدير النتائج لجدول AI.WasteRiskAnalysis
        print("📤 تسجيل مؤشرات الخطر في قاعدة البيانات...")
        for index, row in df.iterrows():
            waste_val = predicted_waste[index]
            
            # حساب نسبة الخطر (Risk Score)
            # إذا كان الهالك المتوقع قريباً من الكمية الموجودة، فالخطر مرتفع
            risk_score = (waste_val / row['StockOnHand'] * 100) if row['StockOnHand'] > 0 else 0
            risk_score = min(risk_score, 100) # لضمان عدم تجاوز 100%

            # صياغة النصيحة بناءً على الأيام المتبقية ونسبة الخطر
            if risk_score > 50:
                action = f"⚠️ خطر مرتفع! اقتربت الصلاحية ({row['DaysToExpiry']} يوم). يرجى عمل خصم فوراً."
     

                cursor.execute("""
                    INSERT INTO AI.WasteRiskAnalysis (ProductID, RiskScore, PotentialWasteQty, AnalysisDate, SuggestedAction, Justification)
                    VALUES (?, ?, ?, ?, ?, ?)
                """, (row['ProductID'], risk_score, waste_val, row['DaysToExpiry'],"NotApplied" , action))
            
        conn.commit()
        print("✅ تم تحديث تحليل المخاطر بنجاح. النتائج جاهزة للوحة التحكم.")

    except Exception as e:
        print(f"❌ خطأ في محرك الهوالك: {e}")
    finally:
        if 'conn' in locals(): conn.close()

if __name__ == "__main__":
    run_waste_risk_engine()