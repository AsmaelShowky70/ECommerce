# ECommerce ASP.NET MVC Store

مشروع متجر إلكتروني مبني باستخدام ASP.NET Core MVC وEntity Framework Core وSQL Server. يوفر واجهة مستخدم لعرض المنتجات والتصفح والشراء، بالإضافة إلى لوحة تحكم إدارية لإدارة المنتجات، الأقسام، الطلبات، المستخدمين، ورسائل العملاء.

## Overview

هذا المشروع يهدف إلى تقديم نموذج عملي لمتجر إلكتروني متكامل يشمل:

- عرض المنتجات والتصنيفات.
- صفحة تفاصيل للمنتج مع دعم أكثر من صورة.
- التسجيل وتسجيل الدخول باستخدام Cookie Authentication.
- سلة مشتريات وCheckout وإنشاء الطلبات.
- صفحة لعرض طلبات المستخدم.
- لوحة تحكم Admin لإدارة البيانات الأساسية.
- نظام رسائل تواصل من العملاء مع إمكانية الرد عبر SMTP أو الحفظ المحلي عند فشل الإرسال.

## Features

### Customer Side

- تصفح الأقسام والمنتجات من الصفحة الرئيسية.
- البحث عن المنتجات بالاسم.
- عرض تفاصيل المنتج مع صور متعددة.
- إنشاء حساب جديد وتسجيل الدخول.
- إضافة المنتجات إلى السلة وتعديل الكمية وحذف العناصر.
- Checkout مع أكثر من وسيلة دفع تجريبية مثل Visa وPayPal.
- متابعة الطلبات من صفحة My Orders.

### Admin Side

- Dashboard تحتوي على إحصائيات عن المستخدمين، المنتجات، الأقسام، والطلبات.
- إدارة الأقسام: إضافة، تعديل، حذف.
- إدارة المنتجات: إضافة، تعديل، حذف، ورفع صور رئيسية وإضافية.
- إدارة الطلبات ومتابعة حالتها.
- إدارة رسائل العملاء والرد عليها.
- إدارة المستخدمين والصلاحيات الإدارية.

## Tech Stack

- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10
- SQL Server
- Cookie Authentication
- Razor Views
- Bootstrap / Static Assets داخل `wwwroot`

## Project Structure

```text
ECommerce/
  Areas/Admin/         # لوحة التحكم الإدارية
  Controllers/         # Controllers الخاصة بالواجهة العامة
  Models/              # Entities + ViewModels + DbContext + DbInitializer
  Views/               # Razor Views الخاصة بالموقع
  wwwroot/             # ملفات CSS / JS / Images / Uploads
  OutboxEmails/        # رسائل محفوظة محلياً عند فشل SMTP
```

## Getting Started

### 1. Requirements

- Visual Studio 2022 أو أحدث، أو VS Code مع .NET SDK
- .NET SDK 10.0
- SQL Server أو LocalDB

### 2. Clone The Repository

```bash
git clone <your-repo-url>
cd ECommerce
```

### 3. Configure Application Settings

المشروع يقرأ الاتصال بقاعدة البيانات من واحد من المصادر التالية:

1. Environment Variable باسم `ConnectionStrings__DefaultConnection`
2. Environment Variable باسم `SQLCONNSTR_DefaultConnection`
3. `appsettings.json`
4. `appsettings.Development.json`

مثال مناسب محلياً:

```json
{
  "Database": {
    "AutoInitialize": true
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=sooqcom;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "Port": "587",
    "EnableSsl": "true",
    "SenderName": "Your Store",
    "SenderEmail": "your-email@example.com",
    "UserName": "your-email@example.com",
    "SenderPassword": "your-app-password",
    "UseFileEmailFallback": "true"
  }
}
```

يفضل عدم رفع بيانات الاتصال الحقيقية أو كلمات المرور إلى GitHub، واستخدام Environment Variables أو User Secrets بدلاً منها.

### 4. Run The Project

```bash
dotnet restore
dotnet run --project ECommerce/ECommerce.csproj
```

بعد التشغيل افتح المتصفح على الرابط الذي يظهر في الـ terminal.

## Database Initialization

عند تفعيل `Database:AutoInitialize` يقوم المشروع بمحاولة تجهيز قاعدة البيانات تلقائياً كالتالي:

1. إذا كانت القاعدة فارغة ويحصل على الملف `bak2.sql`، يحاول استيراد البيانات منه.
2. إذا لم يتمكن من الاستيراد، ينشئ الجداول الأساسية مباشرة من داخل الكود.
3. إذا لم يوجد مستخدم إداري، يتم إنشاء Admin افتراضي.

### Default Admin Account

- Email: `admin@gmail.com`
- Password: `1234567`

يفضل تغيير هذه البيانات فور التشغيل الأول إذا كنت ستستخدم المشروع خارج بيئة التطوير.

## Email Handling

لوحة التحكم تسمح بالرد على رسائل العملاء من خلال SMTP.

- إذا كانت إعدادات البريد صحيحة، يتم الإرسال مباشرة.
- إذا فشل SMTP وكان `UseFileEmailFallback=true`، يتم حفظ الرسالة داخل مجلد `OutboxEmails`.

هذه الآلية مفيدة أثناء التطوير أو عند تجربة النظام بدون إعداد بريد فعلي.

## Main Functional Flow

1. المستخدم يتصفح الأقسام والمنتجات.
2. يفتح صفحة تفاصيل المنتج.
3. يسجل الدخول أو ينشئ حساباً جديداً.
4. يضيف المنتجات إلى السلة.
5. ينفذ Checkout.
6. يتم إنشاء Order وOrder Items ثم عرضها في صفحة الطلبات الخاصة به.
7. مدير النظام يتابع العمليات من لوحة التحكم.

## Security Notes

قبل رفع المشروع بشكل عام على GitHub أو نشره Production، يفضل معالجة النقاط التالية:

- إزالة أي Connection Strings أو كلمات مرور حقيقية من ملفات الإعدادات.
- تغيير حساب الـ Admin الافتراضي.
- استبدال أسلوب تخزين كلمات المرور الحالي بآلية آمنة مثل ASP.NET Core Identity أو PasswordHasher.
- مراجعة إعدادات البريد الإلكتروني وعدم حفظ كلمات المرور داخل المستودع.
- إضافة حماية أفضل للنماذج والمدخلات عند تجهيز المشروع للإنتاج.

## Suggested Improvements

- إضافة ASP.NET Core Identity بدلاً من نظام المصادقة الحالي.
- إضافة Payments حقيقية بدلاً من نموذج الدفع التجريبي.
- تحسين إدارة المخزون وحالات الطلبات.
- إضافة Unit Tests وIntegration Tests.
- إضافة CI/CD workflow للنشر التلقائي.
- تحسين logging وerror handling.

## Screenshots

يمكنك لاحقاً إضافة لقطات شاشة للأقسام التالية لرفع جودة صفحة GitHub:

- الصفحة الرئيسية
- صفحة تفاصيل المنتج
- السلة وCheckout
- Dashboard الإدارية
- صفحات إدارة المنتجات والأقسام

## License

هذا المشروع للاستخدام التعليمي أو التطويري ما لم يتم تحديد ترخيص مختلف لاحقاً.