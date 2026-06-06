        cursor.execute(f"""
            INSERT INTO {tables['DeadStockTable']} ({cols['ProductName']}, {cols['LastSaleDate']}, {cols['LockedCapital']}, {cols['AIDecision']})
            SELECT {cols['ProductName']}, {cols['LastSaleDate']}, 
            ({cols['CurrentStock']} * 15.0), -- حساب تقريبي لرأس المال (الكمية * سعر افتراضي)
            N'AI Strategy: Bundle with high-demand items'
            FROM {tables['Products']}
            WHERE {cols['LastSaleDate']} < GETDATE() - 30
        """)