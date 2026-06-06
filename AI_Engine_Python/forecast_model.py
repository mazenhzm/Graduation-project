import pyodbc
import pandas as pd
from statsmodels.tsa.holtwinters import SimpleExpSmoothing
from datetime import timedelta
import datetime

# 1. الاتصال بقاعدة البيانات
conn_str = (
    r'DRIVER={SQL Server};'
    r'SERVER=.;'  # تأكد من اسم السيرفر عندك
    r'DATABASE=SmartDecisionDS;' # تأكد من اسم قاعدة البيانات
    r'Trusted_Connection=yes;'
)

try:
    conn = pyodbc.connect(conn_str)
    
    # 2. جلب البيانات من جدول Sales
    query = "SELECT ProductID, QuantitySold, SaleTimestamp FROM Sales"
    df = pd.read_sql(query, conn)
    
    # تحويل التاريخ لصيغة مفهومة لبايثون
    df['SaleTimestamp'] = pd.to_datetime(df['SaleTimestamp'])
    
    predictions = []

    # 3. معالجة كل منتج على حدة للتنبؤ بمبيعاته
    for product_id in df['ProductID'].unique():
        product_data = df[df['ProductID'] == product_id].sort_values('SaleTimestamp')
        
        # تجميع المبيعات حسب اليوم (إذا كان هناك أكثر من عملية بيع لنفس المنتج في نفس اليوم)
        daily_sales = product_data.groupby('SaleTimestamp')['QuantitySold'].sum()
        
        if len(daily_sales) > 1:
            # استخدام نموذج Exponential Smoothing للتنبؤ (بسيط وفعال للبدايات)
            model = SimpleExpSmoothing(daily_sales, initialization_method="estimated").fit()
            forecast = model.forecast(1) # التنبؤ باليوم التالي فقط
            
            next_date = daily_sales.index.max() + timedelta(days=1)
            predictions.append((int(product_id), next_date, float(forecast.iloc[0])))

    # 4. مسح التوقعات القديمة وإضافة الجديدة
    cursor = conn.cursor()
   # الحصول على تاريخ اليوم
    today = datetime.date.today().strftime('%Y-%m-%d')

# حذف التوقعات من اليوم فصاعداً فقط
# هذا يترك توقعات الأمس وقبل أمس في الجدول لتتمكن من مقارنتها بالمبيعات
    cursor.execute(f"DELETE FROM AI_Predictions WHERE TargetDate >= '{today}'")
    conn.commit()
    for pred in predictions:
        cursor.execute("INSERT INTO AI_Predictions (ProductID, TargetDate, PredictedQty) VALUES (?, ?, ?)", 
                       pred[0], pred[1], pred[2])
    
    conn.commit()
    print("AI Forecast updated successfully!")

except Exception as e:
    # سيقوم هذا السطر بإنشاء ملف نصي صغير يكتب فيه الخطأ الحقيقي
    with open(r"D:\SmartDecisionSystem\AI_Engine_Python\error_log.txt", "w", encoding="utf-8") as f:
        f.write(str(e))
    print(f"Error: {e}")
finally:
    if 'conn' in locals():
        conn.close()