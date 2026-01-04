RestaurantPOS (WinForms + SQLite) - نسخة احترافية (Stage PRO)

✅ 1: POS + منيو + طباعة + إعدادات + Import
✅ 2: DINEIN + Table + OPEN orders + Discount + Note + Load/Update/Pay open orders
✅ 3: KDS + Kitchen Ticket (KOT) + تحديث تلقائي
✅ 4: Reports + Export CSV + Z-Report Save/Print + Backup/Restore DB
✅ 5: إدارة المنتجات + إدارة المستخدمين + صلاحيات
✅ 6: Dashboard + Stock/Inventory + Profit (Cost)
✅ 7: Theme (Light/Dark) + تحسين واجهات
✅ 8: Branches (Multi-Branch) + Branch selector
✅ 9: WebKDS على التابلت (Browser)
✅ 10: License بسيط + Template Installer (Inno Setup)

تشغيل:
- Visual Studio 2022 -> Run
- Login: admin / 1234

Roles:
- MANAGER: كل شيء
- CASHIER: POS + Reports + KDS + WebKDS
- KITCHEN: يفتح KDS مباشرة بعد تسجيل الدخول

Theme + Strict Stock:
- Settings -> Theme (Light/Dark)
- Settings -> Strict Stock:
  - ON: يمنع البيع إذا المخزون غير كاف
  - OFF: يسمح بالبيع ويصفر المخزون

Multi-Branch:
- Settings -> Add Branch
- Settings -> Branch selector
- كل طلب جديد يسجل branch_id

Inventory:
- Stock / Inventory (MANAGER):
  - + Add Stock / - Remove Stock
  - سجل movements
  - Export Movements CSV
  - Print Low Stock

Dashboard (MANAGER):
- مبيعات اليوم + عدد الطلبات + CASH/CARD
- Top items
- Low stock
- Export Top Items CSV
- Print Low Stock

WebKDS (Tablet):
- من POS: Start WebKDS
- على التابلت افتح: http://PC-IP:8088/
- غير المنفذ من Settings -> WebKDS Port
- PC والتابلت نفس WiFi
- Allow Firewall إذا طلب

تفعيل (للاختبار):
- Settings -> License Key
- Key: RPOS-2026-PRO

Installer:
- ملف قالب Inno Setup: Installer/InnoSetup_RestaurantPOS.iss
- انشر (Publish) من Visual Studio إلى folder اسمها publish ثم شغّل Inno Setup.


Branding:
- Assets/logo.png (يمكن استبداله بشعار مطعمك)
- Assets/app.ico (أيقونة البرنامج)
- Splash Screen عند التشغيل
