import pyodbc
import pandas as pd
from prophet import Prophet

# 1. إعداد الاتصال
conn_str = (
    r'DRIVER={ODBC Driver 17 for SQL Server};'
    r'SERVER=.;'
    r'DATABASE=SmartDecisionDS;'
    r'Trusted_Connection=yes;'
)

def get_sales_data():
    try:
        conn = pyodbc.connect(conn_str)
        
        # 2. جلب مبيعات "الحليب" كمثال للتحليل
        query = """
        SELECT SaleTimestamp, QuantitySold 
        FROM Sales 
        WHERE ProductID = 1 
        ORDER BY SaleTimestamp ASC
        """
        
        # 3. استخدام Pandas لقراءة البيانات وتحويلها لجدول برمجي (DataFrame)
        df = pd.read_sql(query, conn)
        conn.close()
        
        if df.empty:
            print("لا توجد بيانات مبيعات كافية!")
            return None

        # 4. معالجة البيانات (Preprocessing)
        # تحويل التاريخ لصيغة مفهومة وتجميع المبيعات لكل يوم (Daily Aggregation)
        df['SaleTimestamp'] = pd.to_datetime(df['SaleTimestamp'])
        daily_sales = df.resample('D', on='SaleTimestamp').sum().reset_index()
        
        # إعادة تسمية الأعمدة لتناسب مكتبة التنبؤ Prophet لاحقاً
        # Prophet يحتاج عمودين باسم 'ds' للتاريخ و 'y' للكمية
        daily_sales.columns = ['ds', 'y']
        
        print("تم سحب ومعالجة البيانات بنجاح! ✅")
        print(daily_sales.head()) # عرض أول 5 أيام من المبيعات
        return daily_sales

    except Exception as e:
        print(f"خطأ في معالجة البيانات: {e}")
        return None

if __name__ == "__main__":
    sales_df = get_sales_data()


def run_sales_forecasting(df):
    """
    تأخذ هذه الدالة بيانات المبيعات المعالجة (ds, y) 
    وتعيد توقعات للأيام القادمة.
    """
    try:
        # 1. تعريف النموذج وتدريبه
        # يمكننا تفعيل الأعياد والمواسم هنا لاحقاً لزيادة الدقة
        model = Prophet(yearly_seasonality=True, daily_seasonality=True)
        model.fit(df)

        # 2. إنشاء "إطار زمني" للمستقبل (مثلاً نتوقع الـ 7 أيام القادمة)
        future = model.make_future_dataframe(periods=7)

        # 3. عملية التنبؤ
        forecast = model.predict(future)

        # 4. استخراج النتائج المهمة فقط (التاريخ، التوقع، الحد الأدنى، الحد الأعلى)
        result = forecast[['ds', 'yhat', 'yhat_lower', 'yhat_upper']].tail(7)
        
        print("تمت عملية التنبؤ بنجاح! 🚀")
        print(result)
        
        return result

    except Exception as e:
        print(f"خطأ في محرك التنبؤ: {e}")
        return None

# تنفيذ التنبؤ باستخدام البيانات التي سحبناها في الخطوة السابقة
if __name__ == "__main__":
    # نفترض أن sales_df هو المتغير الذي حصلنا عليه من كود Pandas السابق
    if 'sales_df' in locals() or 'sales_df' in globals():
        predictions = run_sales_forecasting(sales_df)


def save_predictions_to_sql(predictions_df, product_id):
    try:
        conn = pyodbc.connect(conn_str)
        cursor = conn.cursor()

        # مسح التوقعات القديمة لهذا المنتج لتجنب التكرار (اختياري حسب منطق مشروعك)
        cursor.execute("DELETE FROM AI_Predictions WHERE ProductID = ?", (product_id,))

        # 2. إدخال التوقعات الجديدة
        for index, row in predictions_df.iterrows():
            cursor.execute("""
                INSERT INTO AI_Predictions (ProductID, TargetDate, PredictedQty, ConfidenceScore)
                VALUES (?, ?, ?, ?)
            """, 
            (product_id, row['ds'].date(), float(row['yhat']), float(row['yhat_upper'] - row['yhat_lower']))
            )
        
        conn.commit()
        print(f"تم حفظ توقعات المنتج رقم {product_id} في قاعدة البيانات بنجاح! ✅")
        conn.close()
    except Exception as e:
        print(f"خطأ أثناء حفظ التوقعات: {e}")

# --- تشغيل المحرك بالكامل ---
if __name__ == "__main__":
    # أ. سحب البيانات (من الكود السابق)
    # ب. تشغيل التنبؤ (من الكود السابق)
    # ج. الحفظ (الخطوة الحالية)
    
    # مثال تشغيلي:
    # نمرر النتائج التي حصلنا عليها من Prophet مع معرف المنتج
    if 'predictions' in locals():
        save_predictions_to_sql(predictions, product_id=1)        