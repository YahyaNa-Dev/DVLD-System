# DVLD System 🚗

A Windows desktop application for Driving & Vehicle License Department management, built with **C# (.NET Framework / Windows Forms)**, **ADO.NET**, **SQL Server**, and a **3-Tier Architecture** (Presentation, Business, and Data Access Layers).

## 🌟 Features / الميزات

* **3-Tier Architecture:** Clean separation across `PresentationLayer`, `BusinessLayer` (including `clsApplication`, `clsInternationalLicense`, `clsLicense`, etc.), and `DataAccess` (ADO.NET data classes).
* **People & Users Management:** Add, edit, search, and manage person records and system users.
* **Local Driving License Applications:** Manage applications, schedule Vision, Written, and Street tests, and issue first-time local licenses.
* **International Driving Licenses:** Issue and view international licenses linked to valid local licenses (`clsInternationalLicense`).
* **License Services:** Renew licenses, replace lost or damaged licenses, detain/release licenses, and view full driver license histories.

## 📸 Preview / معاينة التطبيق

![DVLD System Preview](DVLD.png)

## 🚀 How to run the project / طريقة تشغيل المشروع

**English:**

1. Clone this repository or download the source code.
2. Restore the `DVLD.bak` database backup in **SQL Server Management Studio (SSMS)** and update the connection string in `DataAccess/clsDataAccessSettings.cs` if needed.
3. Open `DVLD-System.slnx` using **Visual Studio** and press **F5** to build and run the application.

**العربية:**

1. قم بتحميل أو عمل Clone للمستودع على جهازك.
2. استعد ملف قاعدة البيانات `DVLD.bak` في **SQL Server Management Studio (SSMS)**، وعدّل سلسلة الاتصال في `DataAccess/clsDataAccessSettings.cs` إذا لزم الأمر.
3. افتح ملف الحل `DVLD-System.slnx` باستخدام **Visual Studio** واضغط على زر **F5** لبناء التطبيق وتشغيله.
