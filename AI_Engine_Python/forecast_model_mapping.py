import pandas as pd
import pyodbc # للمكتبة المسؤولة عن الاتصال بـ SQL Server
from prophet import Prophet # مكتبة التنبؤ من فيسبوك
import sqlalchemy # لتسهيل التعامل مع قاعدة البيانات

# 1. إعداد الاتصال بقاعدة بياناتك (نظام القرار الذكي)
# استبدل البيانات ببيانات سيرفرك المحلي
conn_str = (
    "DRIVER={SQL Server};"
    "SERVER=.;"
    "DATABASE=SmartDecisionDB;"
    "Trusted_Connection=yes;"
)
engine = sqlalchemy.create_engine(f"mssql+pyodbc:///?odbc_connect={conn_str}")

def run_forecast(product_id):
    # 2. هنا يظهر دور الـ Mapping! 
    # نحن نسحب من جدولنا الموحد (Sales) الذي رتبناه في C#
    query = f"""
    SELECT SaleDate as ds, Quantity as y 
    FROM Sales 
    WHERE ProductID = {product_id}
    ORDER BY SaleDate ASC
    """
    
    df = pd.read_sql(query, engine)

    if len(df) < 5: # تأكد من وجود بيانات كافية للتنبؤ
        print(f"بيانات غير كافية للمنتج {product_id}")
        return

    # 3. تدريب النموذج (Prophet)
    model = Prophet(yearly_seasonality=True, daily_seasonality=True)
    model.fit(df)

    # 4. التنبؤ للأيام الـ 7 القادمة
    future = model.make_future_dataframe(periods=7)
    forecast = model.predict(future)

    # 5. حفظ التوقعات في جدولنا (AI_Predictions) ليعرضها الـ React
    # نأخذ فقط التوقعات المستقبلية (آخر 7 أيام)
    predictions = forecast[['ds', 'yhat']].tail(7)
    predictions['ProductID'] = product_id
    predictions.rename(columns={'ds': 'TargetDate', 'yhat': 'PredictedQty'}, inplace=True)
    
    predictions.to_sql('AI_Predictions', engine, if_exists='append', index=False)
    print(f"تم تحديث توقعات المنتج {product_id}")

# تشغيل التنبؤ لمنتج معين كمثال
run_forecast(101)