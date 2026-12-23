# CoinHero — الإصدار الأول (Windows 10 / 11, 64-bit)

## خطوات استخراج ملف exe
1. فك الضغط، وارفع **محتويات** مجلد CoinHero إلى مستودع GitHub (ومنها المجلد المخفي `.github`). الأسهل باستخدام GitHub Desktop.
2. ثبّت Unity Hub وسجّل دخولك، ثم: Preferences > Licenses > Add > Get a free personal license.
3. افتح الملف `C:\ProgramData\Unity\Unity_lic.ulf` بالمفكرة وانسخ كل محتواه.
4. في المستودع: Settings > Secrets and variables > Actions، وأضف:
   - `UNITY_LICENSE` : محتوى الملف
   - `UNITY_EMAIL` : بريد حساب Unity
   - `UNITY_PASSWORD` : كلمة المرور
5. تبويب Actions > Build Windows EXE > Run workflow.
6. بعد النجاح نزّل `CoinHero-Windows` من أسفل الصفحة، فك الضغط وشغّل `CoinHero.exe` (أبقِ كل الملفات بجانبه).

## التحكم
WASD أو الأسهم للحركة، Space للقفز، R للإعادة، Esc للخروج.
اجمع 10 عملات خلال 60 ثانية وابتعد عن الأعداء الحمر.
