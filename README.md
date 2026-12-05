# TweakBit – Ultimate PC Booster

A Windows desktop utility that gathers PC cleanup, optimization, network and reporting tools in one modern Material-style interface, with a built-in **FPS Boost** pack of scripts and registry tweaks for gaming.

[English](#english) | [العربية](#العربية)

---

## English

### Features

| Tab | What it does |
|---|---|
| **Tweak** | Optimize memory (working set), clear DNS cache, and *Optimize All* (temp files + DNS + Recycle Bin in one click) |
| **FPS Boost** | Ready-made `.cmd` / `.bat` scripts and `.reg` files for gaming: input delay reduction, GPU priority, power throttling, Nagle's algorithm, Game DVR, and more |
| **Files** | Clean temp files (with preview and confirmation), run Disk Cleanup, empty the Recycle Bin, defragment disk |
| **Tools** | Change power plan (High Performance / Balanced), manage startup programs, disable mouse pointer acceleration, open Windows Update, system restore point, driver update (Device Manager) |
| **Network** | Show network info, reset network settings, speed test, connection diagnostics, active connections, ping test |
| **Reports** | Disk space, memory usage, and full system information reports |
| **Settings** | Switch between **English / Arabic**, dark / light mode, About |

### Screenshots

> Add screenshots here, for example: `![Main window](docs/screenshot-main.png)`

### Requirements

- Windows 10 / 11
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework/net472) (runtime)
- Administrator rights are recommended, since many tweaks modify system settings and the registry

### Download and run

1. Go to the **Releases** page and download the latest build.
2. Extract the files and run `TweakBit.exe` as administrator.

### Build from source

1. Clone the repository:
   ```bash
   git clone https://github.com/Abu5lel/TweakBit.git
   ```
2. Open the **`.sln`** (or `WindowsFormsApp1.csproj`) file in **Visual Studio 2019/2022** with the *.NET desktop development* workload and the .NET Framework 4.7.2 Developer Pack.
   > Do not open `Form1.cs` directly. It will open as a *Miscellaneous File* and the Designer will fail with "not contained within a project that supports code".
3. Restore NuGet packages (right-click the solution, then **Restore NuGet Packages**).
4. Build and run (`F5`).

### Tech stack

- C# / Windows Forms (.NET Framework 4.7.2)
- [MaterialSkin.2](https://github.com/leocb/MaterialSkin) for the UI
- Krypton Toolkit, MetroFramework, LiveCharts, FontAwesome.Sharp
- ILMerge for packaging into a single executable

### Project structure

```
WindowsFormsApp1/
├── Form1.cs / Form1.Designer.cs    # main window and logic
├── NetworkInfoForm.cs              # network info window
├── PowerPlanForm.cs                # power plan picker
├── FPS_Boost/
│   ├── cmds/                       # batch scripts
│   └── regedits/                   # registry tweaks
├── Properties/
└── TweakBit.ico
```

### ⚠️ Disclaimer

Some FPS Boost tweaks change low-level system behavior (for example disabling Spectre/Meltdown mitigations, DEP, Prefetch/Superfetch, telemetry or services). They may reduce security or stability on some machines.

- **Create a restore point first** (Tools tab, then *System Backup*).
- Read a script or `.reg` file before running it.
- You use this software at your own risk; the author is not responsible for any damage or data loss.

### Contributing

Issues and pull requests are welcome. For larger changes, please open an issue first to discuss what you would like to change.

### License

Add your license here (for example MIT) and include a `LICENSE` file.

---

## العربية

### نبذة

**TweakBit – Ultimate PC Booster** أداة لنظام ويندوز تجمع أدوات التنظيف والتحسين والشبكة والتقارير في واجهة عصرية واحدة، مع حزمة **FPS Boost** من السكربتات وتعديلات الريجستري لتحسين أداء الألعاب.

### المميزات

| التبويب | الوظيفة |
|---|---|
| **التعديلات** | تحسين الذاكرة، مسح ذاكرة DNS، و«تحسين الكل» بضغطة واحدة |
| **تحسين FPS** | سكربتات `.cmd` / `.bat` وملفات `.reg` جاهزة لتحسين الألعاب وتقليل تأخر الإدخال |
| **الملفات** | تنظيف الملفات المؤقتة (مع معاينة وتأكيد)، تنظيف القرص، تفريغ سلة المحذوفات، تجزئة القرص |
| **الأدوات** | تغيير خطة الطاقة، إدارة برامج بدء التشغيل، تعطيل تسارع الماوس، تحديث النظام، نقطة استعادة، تحديث التعريفات |
| **الشبكة** | معلومات الشبكة، إعادة ضبطها، فحص السرعة، التشخيص، الاتصالات النشطة، اختبار Ping |
| **التقارير** | تقارير مساحة القرص واستخدام الذاكرة ومعلومات النظام |
| **الإعدادات** | تغيير اللغة (عربي / إنجليزي)، الوضع الداكن والفاتح، حول التطبيق |

### المتطلبات

- Windows 10 / 11
- .NET Framework 4.7.2
- يُفضّل التشغيل **كمسؤول (Run as administrator)**

### التشغيل

حمّل آخر إصدار من صفحة **Releases**، فك الضغط، ثم شغّل `TweakBit.exe` كمسؤول.

### البناء من المصدر

1. حمّل المشروع بـ `git clone https://github.com/Abu5lel/TweakBit.git`
2. افتح ملف **`.sln`** أو `.csproj` في Visual Studio (لا تفتح `Form1.cs` مباشرة).
3. نفّذ **Restore NuGet Packages** ثم شغّل المشروع.

### ⚠️ تنبيه

بعض تعديلات FPS Boost تغيّر سلوك النظام بعمق (مثل تعطيل حمايات Spectre/Meltdown وDEP وبعض الخدمات والتتبع)، وقد تؤثر على الأمان أو الاستقرار. أنشئ **نقطة استعادة** قبل التطبيق، واقرأ أي سكربت قبل تشغيله. الاستخدام على مسؤوليتك الشخصية.

### المساهمة

الـ Issues والـ Pull Requests مرحّب بها.

### الترخيص

أضف الترخيص المناسب هنا مع ملف `LICENSE`.
