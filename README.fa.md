# الگوهای طراحی در سی‌شارپ

[English](README.md) · [Tests](Tests.cs)

<div dir="rtl">

۲۳ الگوی طراحی کلاسیک در برنامه‌های مستقل. با تغییر وضعیت پرداخت در State شروع کنید، روش ارسال اعلان را در Strategy ببینید و سپس Decorator و Proxy را مقایسه کنید. همهٔ مثال‌ها در حافظه اجرا می‌شوند.

هر فایل نمونه یک برنامهٔ مستقل است. برای اجرای آن به کیت توسعهٔ دات‌نت ۱۰ نیاز دارید. دستور دوم همهٔ تست‌های مخزن را اجرا می‌کند و بار اول بسته‌های تست را از NuGet می‌گیرد.

</div>

```sh
dotnet run -p:PublishAot=false --file FactoryMethod.cs
dotnet test Examples.Tests.csproj
```

<div dir="rtl">

### کدام الگو مناسب است؟

| پرسش | مقایسه |
| --- | --- |
| چه کسی شیء را می‌سازد؟ | در Factory Method زیرکلاس محصول را انتخاب می‌کند. Abstract Factory چند محصول هم‌خانواده می‌سازد. |
| چه کسی رفتار را تعیین می‌کند؟ | در Strategy انتخاب با فراخواننده است. در State رفتار با وضعیت پرداخت تغییر می‌کند. |
| چرا دور سرویس پوشش می‌گذاریم؟ | Adapter قرارداد را تبدیل می‌کند، Decorator رفتار می‌افزاید و Proxy دسترسی را کنترل می‌کند. |
| چه کسی کار را هماهنگ می‌کند؟ | Observer رویداد را به مشترکان می‌رساند و Mediator گام بعدی را تعیین می‌کند. |
| چه چیزی بیشتر تغییر می‌کند؟ | Composite برای دادهٔ تودرتو و Visitor برای افزودن عملیات روی نوع‌های ثابت مناسب است. |

</div>

## سازنده

[Factory Method](#factorymethod) · [Abstract Factory](#abstractfactory) · [Builder](#builder) · [Prototype](#prototype) · [Singleton](#singleton)

### FactoryMethod

<div dir="rtl">

**متد کارخانه** — حلقهٔ خروجی گرفتن در کلاس پایه است. هر زیرکلاس با CreateFormatter قالب سطر را تعیین می‌کند. خروجی جداشده با تب را بدون تکرار حلقه اضافه کنید. برای یک قالب، تابع ساده کافی است.

</div>

[FactoryMethod.cs](FactoryMethod.cs) · `dotnet run -p:PublishAot=false --file FactoryMethod.cs` → `id=42`

### AbstractFactory

<div dir="rtl">

**کارخانهٔ انتزاعی** — عنوان و بدنهٔ اعلان باید هم‌زبان باشند. یک کارخانه هر دو را می‌سازد. زبان سومی اضافه کنید و هر دو بخش را بسنجید. اگر تفاوت فقط در متن باشد، فایل ترجمه معمولاً کافی است.

</div>

[AbstractFactory.cs](AbstractFactory.cs) · `dotnet run -p:PublishAot=false --file AbstractFactory.cs` → `Paid | Receipt 12`

### Builder

<div dir="rtl">

**سازندهٔ مرحله‌ای** — خروجی CRM به شناسهٔ سازمان و اندازهٔ صفحه نیاز دارد. هر مرحله ورودی را بررسی می‌کند و نتیجه تغییرناپذیر است. بعد از ساخت درخواست اول، اندازهٔ صفحه را تغییر دهید و مقدار قبلی را بررسی کنید.

</div>

[Builder.cs](Builder.cs) · `dotnet run -p:PublishAot=false --file Builder.cs` → `acme / 50`

### Prototype

<div dir="rtl">

**نمونهٔ اولیه** — برای ساخت کمپین، برچسب‌های الگو را در فهرست تازه کپی می‌کنیم. اگر خود برچسب‌ها هم تغییرپذیر شوند، کپی فهرست به‌تنهایی کافی نیست. یک برچسب به نسخهٔ دوم اضافه کنید و اصل را بررسی کنید.

</div>

[Prototype.cs](Prototype.cs) · `dotnet run -p:PublishAot=false --file Prototype.cs` → `Template: 1, copy: 2`

### Singleton

<div dir="rtl">

**تک‌نمونه** — یک واژه‌نامهٔ ثابت وضعیت‌ها در فرایند مشترک است. مقداردهی ایستا نمونه را می‌سازد. دادهٔ کاربر را اینجا نگه ندارید. در برنامهٔ بزرگ، مدیریت طول عمر از طریق تزریق وابستگی تست را ساده‌تر می‌کند.

</div>

[Singleton.cs](Singleton.cs) · `dotnet run -p:PublishAot=false --file Singleton.cs` → `Settled`

## ساختاری

[Adapter](#adapter) · [Bridge](#bridge) · [Composite](#composite) · [Decorator](#decorator) · [Facade](#facade) · [Flyweight](#flyweight) · [Proxy](#proxy)

### Adapter

<div dir="rtl">

**مبدل** — درگاه قدیمی مبلغ را به سنت و سرویس جدید به دلار می‌گیرد. تبدیل در مرز دو سیستم انجام می‌شود و کسری از سنت رد می‌شود. یک مقدار خارج از محدودهٔ عدد صحیح را هم امتحان کنید.

</div>

[Adapter.cs](Adapter.cs) · `dotnet run -p:PublishAot=false --file Adapter.cs` → `Sent: 1234 cents`

### Bridge

<div dir="rtl">

**پل** — فوریت اعلان و کانال ارسال مستقل از هم تغییر می‌کنند. اعلان متن را می‌سازد و کانال مسئول تحویل است. چهار ترکیب را امتحان کنید و سپس کانال سومی بسازید.

</div>

[Bridge.cs](Bridge.cs) · `dotnet run -p:PublishAot=false --file Bridge.cs` → `SMS / Urgent: overdue`

### Composite

<div dir="rtl">

**ترکیب درختی** — صورت‌حساب می‌تواند شامل هزینهٔ تکی یا بسته‌های تودرتو باشد. هر دو Total دارند. یک هزینه را در دو بسته بگذارید تا ببینید چرا این مدل هر بار حضور آن را جدا حساب می‌کند.

</div>

[Composite.cs](Composite.cs) · `dotnet run -p:PublishAot=false --file Composite.cs` → `Total: 17`

### Decorator

<div dir="rtl">

**دکوراتور** — قیمت پایه را با کارمزد ثابت و تخفیف ترکیب کنید. هر دو پوشش همان رابط قیمت را دارند. با جابه‌جایی ترتیب، خروجی از ۹۵ به ۱۰۰ می‌رسد. ترتیب اعمال بخشی از قانون قیمت‌گذاری است.

</div>

[Decorator.cs](Decorator.cs) · `dotnet run -p:PublishAot=false --file Decorator.cs` → `Price: 95`

### Facade

<div dir="rtl">

**نما** — رابط کاربری خلاصه‌ای از اطلاعات مشتری و سفارش‌ها را می‌خواهد. نما خواندن این دو منبع و وضعیت مشتری ناشناس را هماهنگ می‌کند. یک فیلد تازه اضافه کنید بدون اینکه رابط کاربری مستقیماً منبع سوم را بخواند.

</div>

[Facade.cs](Facade.cs) · `dotnet run -p:PublishAot=false --file Facade.cs` → `Mina / 2 orders`

### Flyweight

<div dir="rtl">

**اشتراک اشیای سبک** — متن ثابت پیام بین گیرندگان مشترک است و نام هر شخص هنگام نمایش وارد می‌شود. یکسان بودن ارجاع دو قالب را بررسی کنید. اگر تعداد قالب‌ها نامحدود است، برای مخزن سقف بگذارید.

</div>

[Flyweight.cs](Flyweight.cs) · `dotnet run -p:PublishAot=false --file Flyweight.cs` → `Hello, Mina`

### Proxy

<div dir="rtl">

**واسط دسترسی** — واسط پیش از بارگذاری گزارش مجوز را بررسی می‌کند. بعد از رد درخواست تعداد خواندن‌ها را ببینید. در API واقعی مجوز باید از سرویس معتبر کنترل دسترسی گرفته شود.

</div>

[Proxy.cs](Proxy.cs) · `dotnet run -p:PublishAot=false --file Proxy.cs` → `Denied / reads: 0`

## رفتاری

[Chain of Responsibility](#chainofresponsibility) · [Command](#command) · [Interpreter](#interpreter) · [Iterator](#iterator) · [Mediator](#mediator) · [Memento](#memento) · [Observer](#observer) · [State](#state) · [Strategy](#strategy) · [Template Method](#templatemethod) · [Visitor](#visitor)

### ChainOfResponsibility

<div dir="rtl">

**زنجیرهٔ مسئولیت** — تیکت بین تیم‌ها می‌چرخد تا یک تیم آن را بپذیرد. اولین انطباق برنده است. تیم تخصصی را پیش از تیم عمومی بگذارید و سپس مسیر پیش‌فرض را حذف کنید.

</div>

[ChainOfResponsibility.cs](ChainOfResponsibility.cs) · `dotnet run -p:PublishAot=false --file ChainOfResponsibility.cs` → `Billing`

### Command

<div dir="rtl">

**فرمان** — درخواست واگذاری تیکت را به شکل یک فرمان در صف بگذارید. مالک را قبل و بعد از اجرای فرمان بررسی کنید. این صف در حافظه است و با توقف برنامه از بین می‌رود.

</div>

[Command.cs](Command.cs) · `dotnet run -p:PublishAot=false --file Command.cs` → `Owner: Sara`

### Interpreter

<div dir="rtl">

**مفسر** — یک زبان کوچک فیلتر مشتری را به شکل درخت عبارت بسازید. هر گره شرط خودش را روی مشتری می‌سنجد. گره Or را اضافه کنید. ورودی این مثال درخت آماده است و متن را تجزیه نمی‌کند.

</div>

[Interpreter.cs](Interpreter.cs) · `dotnet run -p:PublishAot=false --file Interpreter.cs` → `Matches: True`

### Iterator

<div dir="rtl">

**پیمایشگر** — صفحات نتیجه را به صورت یک دنباله با ارزیابی تنبل ارائه کنید. شمارنده نشان می‌دهد با خواندن اولین رکورد چند صفحه مصرف شده است. صفحهٔ اول را خالی بگذارید و دوباره آزمایش کنید.

</div>

[Iterator.cs](Iterator.cs) · `dotnet run -p:PublishAot=false --file Iterator.cs` → `First: 1, pages: 1`

### Mediator

<div dir="rtl">

**میانجی** — میانجی رزرو کالا و صدور رسید را هماهنگ می‌کند. دو جزء به هم وابسته نیستند. موجودی را تمام کنید و بررسی کنید رسید دوم صادر نمی‌شود. در محیط واقعی باید خطاهای میان دو مرحله را هم مدیریت کرد.

</div>

[Mediator.cs](Mediator.cs) · `dotnet run -p:PublishAot=false --file Mediator.cs` → `Receipts: 1`

### Memento

<div dir="rtl">

**یادگاری** — پیش از تغییر پیش‌نویس یک تصویر از وضعیت آن نگه دارید. پشتهٔ تاریخچه از جزئیات متن بی‌خبر است. دو تغییر را به عقب برگردانید و برای مصرف حافظه سقف تاریخچه تعیین کنید.

</div>

[Memento.cs](Memento.cs) · `dotnet run -p:PublishAot=false --file Memento.cs` → `Draft: Hello`

### Observer

<div dir="rtl">

**ناظر** — تسویه یک رویداد محلی به مشترک‌ها اعلام می‌کند. یکی از ناظران را پیش از تسویه حذف کنید و تعداد فراخوانی‌ها را مقایسه کنید. این رویداد در همان فرایند و به شکل همگام اجرا می‌شود.

</div>

[Observer.cs](Observer.cs) · `dotnet run -p:PublishAot=false --file Observer.cs` → `Notifications: 1`

### State

<div dir="rtl">

**وضعیت** — بازپرداخت فقط پس از برداشت مجاز است. هر وضعیت تعیین می‌کند گام بعدی چیست. بازپرداخت تکراری را امتحان کنید و وضعیت نهایی را بسنجید. برای جریان ساده یک enum و switch هم کافی است.

</div>

[State.cs](State.cs) · `dotnet run -p:PublishAot=false --file State.cs` → `Refunded`

### Strategy

<div dir="rtl">

**راهبرد** — شیوهٔ انتخاب مسیر یادآوری در زمان اجرا تعیین می‌شود. فرستنده برای هر دو سیاست یک قرارداد دارد. با State مقایسه کنید که خود شیء وضعیت بعدی را تعیین می‌کند.

</div>

[Strategy.cs](Strategy.cs) · `dotnet run -p:PublishAot=false --file Strategy.cs` → `SMS`

### TemplateMethod

<div dir="rtl">

**متد قالب** — در تمام واردسازی‌ها فاصله‌های اضافی و سطرهای خالی حذف می‌شوند. هر زیرکلاس فقط فیلد خودش را یکدست می‌کند. حذف فاصله را به یک زیرکلاس منتقل کنید و تفاوت رفتار را ببینید.

</div>

[TemplateMethod.cs](TemplateMethod.cs) · `dotnet run -p:PublishAot=false --file TemplateMethod.cs` → `CRM,VIP`

### Visitor

<div dir="rtl">

**بازدیدکننده** — درآمد خالص را از پرداخت و بازپرداخت محاسبه کنید. هر نوع تراکنش متد متناظر را فراخوانی می‌کند. گزارش دوم را بدون تغییر تراکنش‌ها بسازید. افزودن نوع تراکنش جدید نیازمند تغییر همهٔ بازدیدکننده‌ها است.

</div>

[Visitor.cs](Visitor.cs) · `dotnet run -p:PublishAot=false --file Visitor.cs` → `Net: 75`

---

[شیءگرایی در سی‌شارپ](https://github.com/H-Amini/csharp-oop) · [اصول SOLID در سی‌شارپ](https://github.com/H-Amini/csharp-solid)
