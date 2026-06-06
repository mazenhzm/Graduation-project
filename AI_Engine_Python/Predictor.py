import json
import pyodbc
import pandas as pd
from datetime import datetime, timedelta

def run_ai_engine():
    conn = None
    try:
        # 1. تحميل الإعدادات والخرائط (Mapping)
        # ملاحظة: تأكد من صحة المسار لملف الـ appsettings.json الخاص بمشروعك
        config_path = r'D:\SmartDecisionSystem\Backend_CSharp\SmartDecisionAPI\SmartDecisionAPI\appsettings.json'
        
        with open(config_path, 'r', encoding='utf-8') as f:
            config = json.load(f)
        
        mapping = config['ExternalSystemMapping']
        tables = mapping['Tables']
        cols = mapping['Columns']
        
        conn_str = config['ConnectionStrings']['DefaultConnection']
        # معالجة نص الاتصال ليتوافق مع بايثون (تغيير True إلى yes)
        full_conn_str = f"DRIVER={{ODBC Driver 17 for SQL Server}};{conn_str}".replace('True', 'yes').replace('true', 'yes')

        # 2. الاتصال بقاعدة البيانات
        print("🔄 جاري الاتصال بقاعدة البيانات...")
        conn = pyodbc.connect(full_conn_str)
        cursor = conn.cursor()
        print("✅ تم الاتصال بنجاح!")

        # 3. جلب بيانات المبيعات الحقيقية باستخدام الـ Mapping
        print("📊 جاري تحليل بيانات المبيعات...")
        source_sales_table = tables['Sales']
        products_table = tables['Products']
        p_id_col = cols['ProductId']
        p_name_col = cols['ProductName']
        qty_col = cols['SaleQty']
        date_col = cols['SaleDate']

        df_sales = pd.read_sql(f"""
                                    SELECT p.{p_name_col}, s.{qty_col}, s.{date_col}
                                    FROM {source_sales_table} s
                                    JOIN {products_table} p ON s.{p_id_col} = p.{p_id_col}
                                """, conn)
        df_sales[date_col] = pd.to_datetime(df_sales[date_col])

        # --- أ) تحديث جدول التوقعات (للـ Dashboard Chart) ---
        print("📈 تحديث الرسم البياني للمبيعات والتوقعات...")
        # #print("Mapping Tables found:", tables)
        cursor.execute(f"DELETE FROM {tables['SalesForecastTable']}") # تنظيف الجدول الحالي
        
        # تجميع المبيعات حسب اليوم لآخر 7 أيام
        daily_sales = df_sales.groupby(df_sales[date_col].dt.strftime('%a')).agg({qty_col: 'sum'}).reset_index()
        
        for _, row in daily_sales.iterrows():
            day = row[date_col]
            actual = float(row[qty_col])
            forecast = actual * 1.15 # معادلة بسيطة للتوقع (زيادة 15%)
            
            cursor.execute(f"""
                INSERT INTO {tables['SalesForecastTable']} 
                ({cols['DayName']}, {cols['ActualSales']}, {cols['PredictedSales']})
                VALUES (?, ?, ?)""", (day, actual, forecast))

        # --- ب) تحليل الهوالك (Waste Analysis) ---
        print("🍎 تحليل مخاطر انتهاء الصلاحية...")
        cursor.execute(f"DELETE FROM {tables['WasteTable']}")
                
        # المسميات من المابينج (تأكد من مطابقتها في appsettings.json)
        waste_table = tables['WasteTable']             # جدول الهوالك
        batches_table = tables['Inventory_BatchesTable'] # جدول الشحنات
        products_table = tables['Products']       # جدول المنتجات

        # الأعمدة المطلوبة
        p_id_col = cols['ProductId']      # العمود المشترك (الرابط)
        p_name_col = cols['ProductName']  # عمود الاسم (لجلب الاسم منه)
        expiry_col = cols['ExpiryDate']   # عمود تاريخ الانتهاء (لجلب التاريخ منه)
        decision_col = cols['AIDecision'] # عمود القرار في جدول الهوالك

        # تنفيذ الاستعلام
        cursor.execute(f"""
            INSERT INTO {waste_table} (Item_name, End_Date, {decision_col})
            SELECT 
                p.{p_name_col}, 
                b.{expiry_col}, 
                N'AI Suggestion: Expiring soon - Action Required'
            FROM {batches_table} AS b
            INNER JOIN {products_table} AS p ON b.{p_id_col} = p.{p_id_col}
            WHERE b.{expiry_col} <= GETDATE() + 10
        """)

        conn.commit()
        # 1. تعريف الجداول من المابينج
        inventory_table = tables['InventoryTable']       # الجدول الهدف (نقص المخزون)
        batches_table = tables['Inventory_BatchesTable']  # جدول الشحنات (مصدر الكمية)
        products_table = tables['Products']          # جدول المنتجات (مصدر الاسم)

        # 2. تعريف الأعمدة من المابينج
        p_id_col = cols['ProductId']      # العمود المشترك للربط (ProductID)
        p_name_col = cols['ProductName']  # عمود الاسم في جدول المنتجات (ProductName)
        qty_col = cols['CurrentStock']    # عمود الكمية في جدول الشحنات (Quantity)

        print("📦 جاري ربط الشحنات بالمنتجات لتحديث جدول نقص المخزون...")

        # تنظيف الجدول قبل التحديث
        cursor.execute(f"DELETE FROM {inventory_table}")

        # 3. الاستعلام المحدث بالربط الكامل
        cursor.execute(f"""
            INSERT INTO {inventory_table} (Item_Name, Stock_On_Hand, Refill_Amount)
            SELECT 
                p.{p_name_col}, 
                SUM(b.{qty_col}), 
                CASE 
                    WHEN (50 - SUM(b.{qty_col})) < 0 THEN 0 
                    ELSE (50 - SUM(b.{qty_col})) 
                END
            FROM {batches_table} AS b
            INNER JOIN {products_table} AS p ON b.{p_id_col} = p.{p_id_col}
            GROUP BY p.{p_name_col}
            HAVING SUM(b.{qty_col}) < 10
        """)

        conn.commit()
        print(f"✅ تم سحب الكميات من {batches_table} والأسماء من {products_table} وحفظها في {inventory_table}")

        # --- د) تحليل الركود (Dead Stock) ---
        print("❄️ تحليل البضائع المكدسة...")
        dead_table = tables['DeadStockTable']       # الجدول الهدف (نقص المخزون)
        sales_table = tables['Sales']  # جدول الشحنات (مصدر الكمية)
        products_table = tables['Products']          # جدول المنتجات (مصدر الاسم)

        # 2. تعريف الأعمدة من المابينج
        p_id_col = cols['ProductId']      # العمود المشترك للربط (ProductID)
        p_name_col = cols['ProductName']  # عمود الاسم في جدول المنتجات (ProductName)
        saleDate_col = cols['SaleDate']
        qty_col = cols['MinStockLevel'] 
        Price_col = cols['Price'] 
        cursor.execute(f"DELETE FROM {tables['DeadStockTable']}")
        
        cursor.execute(f"""
            INSERT INTO {dead_table} (Item_Name, Last_Sold_At, Frozen_Money_Value, AI_Action_Plan)
            SELECT p.{p_name_col},MAX(b.{saleDate_col}), 
            SUM(p.{qty_col} * p.{Price_col}), -- حساب تقريبي لرأس المال (الكمية * سعر افتراضي)
            N'AI Strategy: Bundle with high-demand items'
            FROM {sales_table} AS b
            INNER JOIN {products_table} AS p ON b.{p_id_col} = p.{p_id_col}
            GROUP BY p.{p_name_col}
            HAVING MAX(b.{saleDate_col}) < DATEADD(day, -2, GETDATE())
        """)

        conn.commit()
        print("🚀 تمت جميع عمليات المزامنة والذكاء الاصطناعي بنجاح!")

    except Exception as e:
        print(f"❌ خطأ في المحرك: {e}")
    finally:
        if conn: conn.close()

if __name__ == "__main__":
    run_ai_engine()