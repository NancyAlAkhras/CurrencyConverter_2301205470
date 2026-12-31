# تسليم المشروع على GitHub

1. نفّذ Build وRun في Visual Studio واختبارات القبول أولاً.
2. أنشئ مستودعاً جديداً بحساب GitHub الشخصي للطالبة، باسم مقترح CurrencyConverter-2301205470. اختر Public إذا سمح المحاضر بذلك أو Private مع منح المحاضر صلاحية الوصول.
3. افتح Terminal في المجلد الذي يحتوي CurrencyConverter.sln، ثم نفذ:
```bash
git init
git branch -M main
git add .
git commit -m "first upload - Currency Converter Application"
git remote add origin https://github.com/YOUR-USERNAME/CurrencyConverter-2301205470.git
git push -u origin main
```
استبدل YOUR-USERNAME باسم المستخدم الحقيقي (ليس اسم العرض أو البريد). عند تسجيل الدخول اختر Sign in with your browser. إذا احتاج Git تحديد الاسم والبريد، استعمل git config user.name وgit config user.email داخل المستودع.
4. افتح المستودع بعد الرفع وتأكد من وجود جميع الملفات: Solution، csproj، أكواد Forms وDesigner، Models وServices، ملفات Data الخمسة، README والتوثيق والاختبارات.
5. تأكد من صلاحية الرابط وإمكانية وصول المحاضر إليه، ثم سلّم رابط المستودع على Moodle.
6. راجع نموذج الموعد في Moodle؛ حسب وثيقة المشروع الخميس 31-12-2026 الساعة 12:00 مساءً. سلّم مبكراً لتجنب أي مشكلة.

لم يتم إنشاء أو نشر المستودع في حساب خارجي أثناء إعداد هذا الملف.

## البناء الآلي وملف التشغيل (GitHub Actions)
يوجد ملف `.github/workflows/windows-build.yml` ضمن المشروع. ارفع **محتويات** المجلد كاملة، بما فيها المجلد المخفي `.github`، إلى حساب الطالبة الصحيح.
- عند رفع main أو master لأول مرة، يبدأ الـ workflow تلقائياً. يمكن تشغيله أيضاً من Actions > Build and test Windows application > Run workflow.
- يعتمد على Windows وMSBuild و.NET Framework 4.7.2؛ يبني Release ويشغّل برنامج الاختبارات. إذا فشل البناء أو الاختبار فلا ينشر نسخة التطبيق.
- بعد ظهور نجاح التشغيل، افتح صفحة الـ run ثم Artifacts وحمّل CurrencyConverter-Windows. فك الضغط بالكامل وشغّل CurrencyConverter.exe؛ لا تفصل مجلد Data أو ملف .config عنه.
- تقرير الاختبارات متاح منفصلاً باسم CurrencyConverter-Test-Results.
- لا يعد نجاح CI اختباراً بصرياً لشاشات WinForms. اختبر الواجهات يدوياً بعد تنزيل التطبيق.
