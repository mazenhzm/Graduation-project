import pandas as pd
import numpy as np
from scipy import stats
import pyodbc

def analyze_dead_stock():
    # 1. الاتصال بقاعدة البيانات
    conn = pyodbc.connect('DRIVER={SQL Server};SERVER=.;DATABASE=SmartDecisionDS;Trusted_Connection=yes;')
    
    # 2. جلب بيانات المبيعات التاريخية (آخر سنتين مثلاً)
    query = """
    SELECT ProductID, SaleTimestamp, QuantitySold 
    FROM Sales 
    WHERE SaleTimestamp >= DATEADD(year, -2, GETDATE())
    """
    sales_df = pd.read_sql(query, conn)
    sales_df['SaleTimestamp'] = pd.to_datetime(sales_df['SaleTimestamp'])
    
    # 3. تحديد المواسم (مثال: دفاتر = شهر 8 و 9، تمر = رمضان)
    # يمكن أتمتة هذا الجزء عبر كشف القمم (Peak Detection)
    
    dead_stock_list = []
    
    for product_id in sales_df['ProductID'].unique():
        prod_data = sales_df[sales_df['ProductID'] == product_id].copy()
        prod_data.set_index('SaleTimestamp', inplace=True)
        
        # مبيعات الشهر الحالي والشهر الماضي
        monthly_sales = prod_data['QuantitySold'].resample('ME').sum()
        
        # أخر موعد بيع
        last_sale = prod_data.index.max()
        days_inactive = (pd.Timestamp.now() - last_sale).days
        
        # --- تحليل الموسمية ---
        # نحسب الارتباط بين مبيعات نفس الشهر في السنوات المختلفة
        # إذا كانت المبيعات تزيد دائماً في أشهر معينة، فهو منتج موسمي
        month_avg = prod_data.groupby(prod_data.index.month)['QuantitySold'].mean()
        is_seasonal = month_avg.std() / month_avg.mean() > 0.5 # إذا كان الانحراف عالٍ فهو موسمي
        
        current_month = pd.Timestamp.now().month
        
        # منطق القرار:
        status = "Active"
        confidence = 0.0
        
        if days_inactive > 90: # لم يباع منذ 3 أشهر
            if is_seasonal:
                # إذا كان موسمي، هل نحن في موسمه؟
                if month_avg[current_month] < month_avg.mean():
                    status = "Seasonal_Wait" # انتظر، ليس وقته الآن
                else:
                    status = "Dead" # حتى في موسمه لا يباع!
                    confidence = 0.85
            else:
                status = "Dead" # منتج عادي ولا يتحرك
                confidence = 0.95

        if status == "Dead" or status == "Seasonal_Wait":
            dead_stock_list.append({
                'ProductID': int(product_id),
                'LastSaleDate': last_sale,
                'DaysSinceLastSale': days_inactive,
                'AverageMonthlySales': float(monthly_sales.mean()),
                'SeasonalityFactor': "High" if is_seasonal else "Low",
                'DeadStockConfidence': confidence,
                'Status': status,
                'IsApplied':0
            })

    # 4. تخزين النتائج في الجدول الجديد
    cursor = conn.cursor()
    cursor.execute("TRUNCATE TABLE AI.DeadStockAnalysis") # مسح التحليل القديم
    for item in dead_stock_list:
        cursor.execute("""
            INSERT INTO AI.DeadStockAnalysis (ProductID, LastSaleDate, DaysSinceLastSale, AverageMonthlySales, SeasonalityFactor, DeadStockConfidence, Status, IsApplied)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?)
        """, item['ProductID'], item['LastSaleDate'], item['DaysSinceLastSale'], 
           item['AverageMonthlySales'], item['SeasonalityFactor'], item['DeadStockConfidence'], item['Status'], item['IsApplied'])
    
    conn.commit()
    print("Dead Stock Analysis Completed!")

analyze_dead_stock()