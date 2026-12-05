using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Win32;
using WindowsFormsApp1.Properties;
using System.Resources;
using System.Linq;
using System.Reflection;
using System.Collections;  // لحل مشكلة DictionaryEntry

namespace UltimatePCBooster
{
    public partial class Form1 : MaterialForm
    {
        // متغير لتخزين حالة الثيم (true = داكن، false = فاتح)

        private string currentLanguage = "English";  // افتراضيًا تكون اللغة الإنجليزية

        private string scriptsPath = Path.Combine(Application.StartupPath, "Scripts");
        private string regEditsPath = Path.Combine(Application.StartupPath, "RegEdits");

        private readonly MaterialSkinManager materialSkinManager;

        // استدعاء دالة EmptyWorkingSet من psapi.dll لتحسين الذاكرة
        [DllImport("psapi.dll")]
        public static extern bool EmptyWorkingSet(IntPtr hProcess);

        // تعريف SendMessageTimeout وبث التغييرات للنظام
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessageTimeout(
            IntPtr hWnd, uint Msg, UIntPtr wParam, string lParam,
            uint fuFlags, uint uTimeout, out UIntPtr lpdwResult);

        const uint WM_SETTINGCHANGE = 0x001A;


        public Form1()
        {
            InitializeComponent();

            // إعداد MaterialSkinManager وتطبيق الإعدادات الأساسية
            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);

            ExtractFiles();
            LoadScripts();
            LoadRegEdits();

            // تعيين الثيم الافتراضي إلى الوضع الداكن
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;

            // تعيين مخطط الألوان باستخدام ألوان محددة
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Purple600,
                Primary.Purple700,
                Primary.Purple200,
                Accent.Purple200,
                TextShade.WHITE
            );

            // يمكنك هنا إضافة المزيد من الإعدادات، مثل تحميل تفضيلات المستخدم (مثال):
            // LoadUserPreferences(); // دالة اختيارية لتحميل الإعدادات المخزنة (اللغة، الثيم، إلخ)
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

            if (currentLanguage == "English")
                SetEnglishLanguage();
            else
                SetArabicLanguage();

            // استدعاء الدالة لتعيين الثيمات
            SetTheme(); // استدعاء الدالة هنا

            // إخفاء شريط التقدم عند تحميل النموذج
            progressBarCleanTemp.Visible = false;

        }

        private void SetTheme() // هذا هو الكود الصحيح للدالة
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;

            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Indigo700,
                Primary.Indigo900,
                Primary.Indigo500,
                Accent.Pink200,
                TextShade.WHITE
            );
        }





        #region Utility Methods

        // دالة لحساب حجم المجلد (باحتساب الملفات والمجلدات الفرعية)
        private long GetDirectorySize(DirectoryInfo directory)
        {
            long size = 0;
            try
            {
                foreach (FileInfo file in directory.GetFiles())
                {
                    size += file.Length;
                }
                foreach (DirectoryInfo dir in directory.GetDirectories())
                {
                    size += GetDirectorySize(dir);
                }
            }
            catch
            {
                // يمكن تسجيل الخطأ أو تجاهله
            }
            return size;
        }

        // دالة تحديث شريط التقدم (تعمل سواء من خيوط واجهة المستخدم أو غيرها)
        private void UpdateProgressBar(int value)
        {
            if (progressBarCleanTemp.InvokeRequired)
            {
                progressBarCleanTemp.Invoke(new Action(() => progressBarCleanTemp.Value = value));
            }
            else
            {
                progressBarCleanTemp.Value = value;
            }
        }

        // دالة للحصول على مخرجات أوامر النظام بشكل غير متزامن
        private async Task<string> GetCommandOutputAsync(string fileName, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process process = new Process())
            {
                process.StartInfo = psi;
                process.Start();
                string output = await process.StandardOutput.ReadToEndAsync();
                process.WaitForExit();
                return output;
            }
        }

        #endregion

        #region Event Handlers

        private async void btnCleanTemp_Click(object sender, EventArgs e)
        {
            // تعطيل الزر أثناء المعالجة
            btnCleanTemp.Enabled = false;
            progressBarCleanTemp.Visible = true;
            progressBarCleanTemp.Value = 0;

            try
            {
                string tempPath = Path.GetTempPath();
                DirectoryInfo tempDir = new DirectoryInfo(tempPath);
                // الحصول على جميع الملفات داخل المجلد ومجلداته الفرعية
                FileInfo[] files = tempDir.GetFiles("*", SearchOption.AllDirectories);
                if (files.Length == 0)
                {
                    MessageBox.Show("No temporary files found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                long totalSize = 0;
                foreach (FileInfo fi in files)
                    totalSize += fi.Length;
                double totalMB = totalSize / (1024.0 * 1024.0);

                // إعداد ملخص بسيط لعينة من الملفات (مثلاً أول 10 ملفات)
                int displayCount = Math.Min(files.Length, 10);
                string fileListSummary = "";
                for (int i = 0; i < displayCount; i++)
                {
                    fileListSummary += $"{files[i].Name} - {files[i].Length / 1024.0:F2} KB\n";
                }
                if (files.Length > 10)
                    fileListSummary += $"... and {files.Length - 10} more files.";

                // عرض تأكيد مع ملخص الملفات
                DialogResult dr = MessageBox.Show(
                    $"Found {files.Length} files totaling {totalMB:F2} MB in the Temp folder.\n\nSample:\n{fileListSummary}\n\nDo you want to delete these files?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.No)
                    return;

                // حذف الملفات
                int deletedCount = 0;
                long freedSize = 0;
                int totalItems = files.Length;
                int currentItem = 0;
                await Task.Run(() =>
                {
                    foreach (FileInfo file in files)
                    {
                        try
                        {
                            long fileSize = file.Length;
                            file.Delete();
                            deletedCount++;
                            freedSize += fileSize;
                        }
                        catch { } // تجاهل الأخطاء إذا كان الملف قيد الاستخدام مثلاً
                        currentItem++;
                        // تحديث شريط التقدم
                        int progress = totalItems > 0 ? (int)((double)currentItem / totalItems * 100) : 100;
                        this.Invoke(new Action(() => progressBarCleanTemp.Value = progress));
                    }
                });
                double freedMB = freedSize / (1024.0 * 1024.0);
                MessageBox.Show($"{deletedCount} files deleted successfully!\nTotal freed: {freedMB:F2} MB.",
                                "Temporary Files Cleaned",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while cleaning temporary files: {ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                progressBarCleanTemp.Visible = false;
                btnCleanTemp.Enabled = true;
            }
        }

        private void btnOptimizeMemory_Click(object sender, EventArgs e)
        {
            try
            {
                Process currentProcess = Process.GetCurrentProcess();
                currentProcess.Refresh();
                long before = currentProcess.WorkingSet64;
                long prev = before;

                // حلقة متعددة التكرار لمحاولة تقليل استهلاك الذاكرة
                for (int i = 0; i < 20; i++)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    currentProcess.Refresh();
                    long curr = currentProcess.WorkingSet64;

                    // استدعاء EmptyWorkingSet عدة مرات
                    for (int j = 0; j < 5; j++)
                    {
                        EmptyWorkingSet(currentProcess.Handle);
                        currentProcess.Refresh();
                    }

                    if (Math.Abs(prev - curr) < 10 * 1024)
                        break;
                    prev = curr;
                }
                long after = currentProcess.WorkingSet64;
                double freedMB = (before - after) / (1024.0 * 1024.0);
                MessageBox.Show($"Memory optimized successfully.\nFreed approximately {freedMB:F2} MB.",
                                "Optimize Memory",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }



        // زر تغيير خطة الطاقة
        private void btnSetPowerPlan_Click(object sender, EventArgs e)
        {
            using (PowerPlanForm planForm = new PowerPlanForm())
            {
                // عرض النموذج كنموذج حوار
                if (planForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (planForm.SelectedPlan == "High")
                    {
                        Process.Start("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
                        MessageBox.Show("High Performance power plan activated.", "Power Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (planForm.SelectedPlan == "Balanced")
                    {
                        Process.Start("powercfg", "/setactive 381b4222-f694-41f0-9685-ff5bb260df2e");
                        MessageBox.Show("Balanced power plan activated.", "Power Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }



        // زر إيقاف تشغيل برامج بدء التشغيل (فتح Task Manager)
        private void btnDisableStartup_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("taskmgr");
                MessageBox.Show("Task Manager opened. Disable startup programs manually.",
                    "Startup Programs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // زر تنظيف سلة المحذوفات
        private void btnCleanRecycleBin_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("cmd.exe", "/c echo Y | PowerShell.exe -Command Clear-RecycleBin");
                MessageBox.Show("Recycle Bin cleaned successfully.",
                    "Recycle Bin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر فحص مساحة القرص
        private void btnCheckDiskSpace_Click(object sender, EventArgs e)
        {
            try
            {
                DriveInfo[] drives = DriveInfo.GetDrives();
                string info = "";
                foreach (DriveInfo drive in drives)
                {
                    if (drive.IsReady)
                    {
                        info += $"Drive {drive.Name}: {drive.TotalFreeSpace / (1024 * 1024 * 1024)} GB free of {drive.TotalSize / (1024 * 1024 * 1024)} GB.\n";
                    }
                }
                MessageBox.Show(info, "Disk Space Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر تحديث النظام (فتح إعدادات Windows Update)
        private void btnUpdateSystem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("ms-settings:windowsupdate");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر مسح ذاكرة DNS المؤقتة
        private void btnClearDNSCache_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("cmd.exe", "/c ipconfig /flushdns");
                MessageBox.Show("DNS Cache cleared successfully.",
                    "DNS Cache", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر عرض معلومات النظام
        private void btnShowSystemInfo_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("msinfo32");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر تشغيل Disk Cleanup
        private void btnRunDiskCleanup_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("cleanmgr");
                MessageBox.Show("Disk Cleanup launched.",
                    "Disk Cleanup", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر تجزئة (Defragment) القرص
        private void btnDefragDisk_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("defrag", "C:");
                MessageBox.Show("Disk defragmentation started.",
                    "Defragment Disk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر إنشاء تقرير لمعلومات النظام
        private void btnBackupSysInfo_Click(object sender, EventArgs e)
        {
            try
            {
                string reportPath = Path.Combine(Application.StartupPath, "SystemReport.txt");
                Process.Start("msinfo32", $"/report \"{reportPath}\"");
                MessageBox.Show($"System information report generated at:\n{reportPath}",
                    "Backup System Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر إعادة ضبط إعدادات الشبكة
        private void btnResetNetwork_Click(object sender, EventArgs e)
        {
            try
            {
                // إعادة تعيين بروتوكول IP
                Process.Start("cmd.exe", "/c netsh int ip reset");
                // تجديد إعدادات الشبكة
                Process.Start("cmd.exe", "/c ipconfig /renew");

                MessageBox.Show("Network settings reset. Please restart your computer for changes to take effect.",
                    "Reset Network", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر تنفيذ جميع مهام التحسين دفعة واحدة
        private async void btnOptimizeAll_Click(object sender, EventArgs e)
        {
            btnOptimizeAll.Enabled = false;
            progressBarCleanTemp.Visible = true;
            progressBarCleanTemp.Value = 0;
            try
            {
                // تنظيف الملفات المؤقتة
                var (itemsDeleted, sizeFreed) = await CleanTemporaryFilesAsync();
                MessageBox.Show($"Temporary files cleaned: {itemsDeleted} items deleted, {sizeFreed:F2} MB freed.",
                    "Optimize All", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // مسح ذاكرة DNS
                Process.Start("cmd.exe", "/c ipconfig /flushdns");

                // تنظيف سلة المحذوفات
                Process.Start("cmd.exe", "/c echo Y | PowerShell.exe -Command Clear-RecycleBin");

                MessageBox.Show("Optimization tasks completed.", "Optimize All", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBarCleanTemp.Value = 100;
                await Task.Delay(500);
                progressBarCleanTemp.Visible = false;
                btnOptimizeAll.Enabled = true;
            }
        }

        // زر عرض معلومات الشبكة (يفتح نافذة NetworkInfoForm)
        private async void btnShowNetworkInfo_Click(object sender, EventArgs e)
        {
            try
            {
                // تنفيذ ipconfig /all والحصول على المخرجات
                string output = await GetCommandOutputAsync("ipconfig", "/all");

                // افتح النموذج لعرض معلومات الشبكة
                NetworkInfoForm infoForm = new NetworkInfoForm(output);
                infoForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // تعطيل تحسين دقة المؤشر للماوس
        private void btnDisableMouseEnhance_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح مفتاح الريجستري الخاص بإعدادات الماوس
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Mouse", true))
                {
                    if (key != null)
                    {
                        // لتعطيل تحسين دقة المؤشر نحدد القيم إلى "0"
                        key.SetValue("MouseSpeed", "0", RegistryValueKind.String);
                        key.SetValue("MouseThreshold1", "0", RegistryValueKind.String);
                        key.SetValue("MouseThreshold2", "0", RegistryValueKind.String);
                    }
                }

                // بث التغييرات للنظام لتطبيقها فوراً
                UIntPtr result;
                SendMessageTimeout((IntPtr)0xffff, WM_SETTINGCHANGE, UIntPtr.Zero, "Control Panel\\Mouse", 0, 100, out result);

                MessageBox.Show("تم تعطيل تحسين دقة المؤشر للماوس.", "إعدادات الماوس", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر About لعرض حقوق المتجر
        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ultimate PC Booster\nحقوق النشر © TweakBit\nمتجر TweakBit: https://salla.sa/TweakBit",
                            "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Asynchronous Methods

        // دالة تنظيف الملفات المؤقتة (مُستدعاة من أكثر من زر)
        private async Task<(int itemsDeleted, double sizeFreed)> CleanTemporaryFilesAsync()
        {
            int itemsDeleted = 0;
            long totalSizeDeleted = 0;
            string tempPath = Path.GetTempPath();

            DirectoryInfo tempDir = new DirectoryInfo(tempPath);
            FileInfo[] files = tempDir.GetFiles();
            DirectoryInfo[] dirs = tempDir.GetDirectories();

            int totalItems = files.Length + dirs.Length;
            int currentItem = 0;

            await Task.Run(() =>
            {
                // حذف الملفات
                foreach (FileInfo file in files)
                {
                    long fileSize = file.Length;
                    try
                    {
                        file.Delete();
                        itemsDeleted++;
                        totalSizeDeleted += fileSize;
                    }
                    catch
                    {
                        // تجاهل أو يمكنك تسجيل الخطأ
                    }
                    currentItem++;
                    UpdateProgressBar(totalItems > 0 ? (int)((double)currentItem / totalItems * 100) : 100);
                }

                // حذف المجلدات
                foreach (DirectoryInfo dir in dirs)
                {
                    try
                    {
                        long dirSize = GetDirectorySize(dir);
                        dir.Delete(true);
                        itemsDeleted++;
                        totalSizeDeleted += dirSize;
                    }
                    catch
                    {
                        // تجاهل أو يمكنك تسجيل الخطأ
                    }
                    currentItem++;
                    UpdateProgressBar(totalItems > 0 ? (int)((double)currentItem / totalItems * 100) : 100);
                }
            });

            double sizeInMB = totalSizeDeleted / (1024.0 * 1024.0);
            return (itemsDeleted, sizeInMB);



        }


        #endregion

        private void materialTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void progressBarCleanTemp_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        private void arabicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // تغيير اللغة إلى العربية (تحديث واجهة المستخدم)
            MessageBox.Show("تم تغيير اللغة إلى العربية!");

            // مثال لتغيير النصوص
            // أضف تغييرات أخرى على النصوص هنا إن أردت
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // تغيير اللغة إلى الإنجليزية (تحديث واجهة المستخدم)
            MessageBox.Show("Language changed to English!");

            // مثال لتغيير النصوص
            // أضف تغييرات أخرى على النصوص هنا إن أردت
        }


        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            // عرض القائمة عند موضع الزر
        }




        private void SetDefaultTheme()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Indigo700, Primary.Indigo900, Primary.Indigo500, Accent.Pink200, TextShade.WHITE);
        }

        private void SetDarkTheme()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Purple600, Primary.Purple700, Primary.Purple200, Accent.Purple200, TextShade.WHITE);
        }

        private void SetLightTheme()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue700, Primary.Blue900, Primary.Blue500, Accent.Yellow200, TextShade.WHITE);
        }


        private void SetArabicLanguage()
        {
            // عناوين التبويبات
            Tweak.Text = "التعديلات";
            tabFrame.Text = "تحسين FPS";
            Files.Text = "الملفات";
            Tools.Text = "الأدوات";
            Network.Text = "الشبكة";
            Reports.Text = "التقارير";
            Settings.Text = "الإعدادات";

            // تبويب Tweak
            btnOptimizeMemory.Text = "تحسين الذاكرة";
            toolTip1.SetToolTip(btnOptimizeMemory, "تحسين الذاكرة للحصول على أداء أفضل.");

            btnClearDNSCache.Text = "مسح ذاكرة DNS";
            toolTip1.SetToolTip(btnClearDNSCache, "مسح ذاكرة DNS المؤقتة لتحسين الاتصال.");

            btnOptimizeAll.Text = "تحسين الكل";
            toolTip1.SetToolTip(btnOptimizeAll, "تنفيذ كل مهام التحسين دفعة واحدة.");

            // زر About في تبويب Tweak (مثال: materialButton4)
            materialButton4.Text = "حول التطبيق";
            toolTip1.SetToolTip(materialButton4, "عرض معلومات حول التطبيق وحقوق النشر.");

            // زر About في تبويب FPS Boost (مثال: materialButton1)
            materialButton1.Text = "حول التطبيق";
            toolTip1.SetToolTip(materialButton1, "عرض معلومات حول التطبيق وحقوق النشر.");

            // تبويب Files
            btnCleanTemp.Text = "تنظيف الملفات المؤقتة";
            btnRunDiskCleanup.Text = "تشغيل تنظيف القرص";
            btnCleanRecycleBin.Text = "تنظيف سلة المحذوفات";
            btnDefragDisk.Text = "تجزئة القرص";

            toolTip1.SetToolTip(btnCleanTemp, "تنظيف الملفات المؤقتة لتحرير المساحة.");
            toolTip1.SetToolTip(btnRunDiskCleanup, "تشغيل أداة تنظيف القرص لإزالة الملفات غير الضرورية.");
            toolTip1.SetToolTip(btnCleanRecycleBin, "تفريغ محتويات سلة المحذوفات.");
            toolTip1.SetToolTip(btnDefragDisk, "إعادة تنظيم البيانات على القرص لتحسين سرعة القراءة والكتابة.");

            // زر About في تبويب Files (مثال: materialButton5)
            materialButton5.Text = "حول التطبيق";
            toolTip1.SetToolTip(materialButton5, "عرض معلومات حول التطبيق وحقوق النشر.");

            // تبويب Tools
            btnSetPowerPlan.Text = "تغيير خطة الطاقة";
            btnDisableStartup.Text = "تعطيل برامج بدء التشغيل";
            btnDisableMouseEnhance.Text = "تعطيل تحسين الماوس";
            btnUpdateSystem.Text = "تحديث النظام";
            BtnSystemBackup.Text = "النسخ الاحتياطي للنظام";
            BtnDriverUpdate.Text = "تحديث التعريفات";

            toolTip1.SetToolTip(btnSetPowerPlan, "تغيير خطة الطاقة (مثال: أداء عالي أو متوازن).");
            toolTip1.SetToolTip(btnDisableStartup, "تعطيل البرامج التي تعمل تلقائيًا عند بدء التشغيل.");
            toolTip1.SetToolTip(btnDisableMouseEnhance, "تعطيل تحسين دقة الماوس.");
            toolTip1.SetToolTip(btnUpdateSystem, "التحقق من تحديثات النظام وتثبيتها.");
            toolTip1.SetToolTip(BtnSystemBackup, "إنشاء نقطة استعادة أو نسخ احتياطي للنظام.");
            toolTip1.SetToolTip(BtnDriverUpdate, "فتح إدارة الأجهزة لتحديث التعريفات.");

            // زر About في تبويب Tools (مثال: materialButton3)
            materialButton3.Text = "حول التطبيق";
            toolTip1.SetToolTip(materialButton3, "عرض معلومات حول التطبيق وحقوق النشر.");

            // تبويب Network
            btnShowNetworkInfo.Text = "عرض معلومات الشبكة";
            btnResetNetwork.Text = "إعادة ضبط الشبكة";
            BtnCheckConnectionSpeed.Text = "فحص سرعة الاتصال";
            BtnDiagnoseConnection.Text = "تشخيص الاتصال";
            BtnViewActiveConnections.Text = "عرض الاتصالات النشطة";
            BtnPingTest.Text = "اختبار Ping";

            toolTip1.SetToolTip(btnShowNetworkInfo, "عرض معلومات الشبكة مثل عنوان IP وحالة الاتصال.");
            toolTip1.SetToolTip(btnResetNetwork, "إعادة ضبط إعدادات الشبكة.");
            toolTip1.SetToolTip(BtnCheckConnectionSpeed, "فحص سرعة الاتصال بالإنترنت.");
            toolTip1.SetToolTip(BtnDiagnoseConnection, "تشغيل مستكشف أخطاء الشبكة.");
            toolTip1.SetToolTip(BtnViewActiveConnections, "عرض الاتصالات النشطة.");
            toolTip1.SetToolTip(BtnPingTest, "إجراء اختبار Ping وعرض النتائج.");

            // زر About في تبويب Network (مثال: materialButton2)
            materialButton2.Text = "حول التطبيق";
            toolTip1.SetToolTip(materialButton2, "عرض معلومات حول التطبيق وحقوق النشر.");

            // تبويب Reports
            btnCheckDiskSpace.Text = "فحص مساحة القرص";
            btnBackupSysInfo.Text = "نسخ احتياطي لمعلومات النظام";
            btnShowSystemInfo.Text = "عرض معلومات النظام";
            BtnDiskSpaceReport.Text = "تقرير مساحة القرص";
            BtnMemoryUsageReport.Text = "تقرير استخدام الذاكرة";
            BtnGenerateSystemReport.Text = "إنشاء تقرير النظام";

            toolTip1.SetToolTip(btnCheckDiskSpace, "عرض مساحة التخزين المستخدمة والمتوفرة على الأقراص.");
            toolTip1.SetToolTip(btnBackupSysInfo, "إنشاء تقرير احتياطي لمعلومات النظام.");
            toolTip1.SetToolTip(btnShowSystemInfo, "عرض المعلومات الأساسية للنظام.");
            toolTip1.SetToolTip(BtnDiskSpaceReport, "عرض تقرير مفصل عن مساحة القرص.");
            toolTip1.SetToolTip(BtnMemoryUsageReport, "عرض تقرير عن استخدام الذاكرة.");
            toolTip1.SetToolTip(BtnGenerateSystemReport, "إنشاء تقرير شامل لمعلومات النظام.");

            // زر About في تبويب Reports (مثال: materialButton1 ضمن التبويب نفسه)
            // إن وُجد زر منفصل:
            // toolTip1.SetToolTip(materialButton1, "عرض معلومات حول التطبيق وحقوق النشر.");

            // تبويب Settings
            btnChangeLanguage.Text = "تغيير اللغة";
            BtnDarkMode.Text = "الوضع الداكن";
            btnAbout.Text = "حول التطبيق";

            toolTip1.SetToolTip(btnChangeLanguage, "تغيير لغة التطبيق بين الإنجليزية والعربية.");
            toolTip1.SetToolTip(BtnDarkMode, "تبديل الوضع بين الفاتح والداكن.");
            toolTip1.SetToolTip(btnAbout, "عرض معلومات حول التطبيق وحقوق النشر.");
        }


        private void SetEnglishLanguage()
        {
            // Tab Titles
            Tweak.Text = "Tweak";
            tabFrame.Text = "FPS Boost";
            Files.Text = "Files";
            Tools.Text = "Tools";
            Network.Text = "Network";
            Reports.Text = "Reports";
            Settings.Text = "Settings";

            // Tweak Tab
            btnOptimizeMemory.Text = "Optimize Memory";
            toolTip1.SetToolTip(btnOptimizeMemory, "Optimizes memory for better performance.");

            btnClearDNSCache.Text = "Clear DNS Cache";
            toolTip1.SetToolTip(btnClearDNSCache, "Clears DNS cache to improve connectivity.");

            btnOptimizeAll.Text = "Optimize All";
            toolTip1.SetToolTip(btnOptimizeAll, "Executes all optimization tasks at once.");

            // About button in Tweak tab (e.g. materialButton4)
            materialButton4.Text = "About";
            toolTip1.SetToolTip(materialButton4, "Displays information about the application.");

            
            // About button in FPS Boost tab (e.g. materialButton1)
            materialButton1.Text = "About";
            toolTip1.SetToolTip(materialButton1, "Displays information about the application.");

            // Files Tab
            btnCleanTemp.Text = "Clean Temporary Files";
            btnRunDiskCleanup.Text = "Run Disk Cleanup";
            btnCleanRecycleBin.Text = "Clean Recycle Bin";
            btnDefragDisk.Text = "Defragment Disk";

            toolTip1.SetToolTip(btnCleanTemp, "Cleans temporary files to free up space.");
            toolTip1.SetToolTip(btnRunDiskCleanup, "Runs the disk cleanup tool to remove unnecessary files.");
            toolTip1.SetToolTip(btnCleanRecycleBin, "Empties the Recycle Bin.");
            toolTip1.SetToolTip(btnDefragDisk, "Reorganizes data on the hard disk to improve read and write speeds.");

            // About button in Files tab (e.g. materialButton5)
            materialButton5.Text = "About";
            toolTip1.SetToolTip(materialButton5, "Displays information about the application.");

            // Tools Tab
            btnSetPowerPlan.Text = "Change Power Plan";
            btnDisableStartup.Text = "Disable Startup Programs";
            btnDisableMouseEnhance.Text = "Disable Mouse Enhance";
            btnUpdateSystem.Text = "Update System";
            BtnSystemBackup.Text = "System Backup";
            BtnDriverUpdate.Text = "Driver Update";

            toolTip1.SetToolTip(btnSetPowerPlan, "Change the system's power plan (e.g., High Performance, Balanced).");
            toolTip1.SetToolTip(btnDisableStartup, "Disable programs that automatically run at startup.");
            toolTip1.SetToolTip(btnDisableMouseEnhance, "Disable 'Enhance Pointer Precision' for better mouse accuracy.");
            toolTip1.SetToolTip(btnUpdateSystem, "Check for system updates and install them.");
            toolTip1.SetToolTip(BtnSystemBackup, "Create a system restore point or backup.");
            toolTip1.SetToolTip(BtnDriverUpdate, "Open Device Manager to update drivers.");

            // About button in Tools tab (e.g. materialButton3)
            materialButton3.Text = "About";
            toolTip1.SetToolTip(materialButton3, "Displays information about the application.");

            // Network Tab
            btnShowNetworkInfo.Text = "Show Network Info";
            btnResetNetwork.Text = "Reset Network";
            BtnCheckConnectionSpeed.Text = "Check Connection Speed";
            BtnDiagnoseConnection.Text = "Diagnose Connection";
            BtnViewActiveConnections.Text = "View Active Connections";
            BtnPingTest.Text = "Ping Test";

            toolTip1.SetToolTip(btnShowNetworkInfo, "Displays network information such as IP address and connection status.");
            toolTip1.SetToolTip(btnResetNetwork, "Resets network settings.");
            toolTip1.SetToolTip(BtnCheckConnectionSpeed, "Checks the internet connection speed.");
            toolTip1.SetToolTip(BtnDiagnoseConnection, "Runs the network troubleshooter.");
            toolTip1.SetToolTip(BtnViewActiveConnections, "Displays active network connections.");
            toolTip1.SetToolTip(BtnPingTest, "Performs a Ping test and displays the results.");

            // About button in Network tab (e.g. materialButton2)
            materialButton2.Text = "About";
            toolTip1.SetToolTip(materialButton2, "Displays information about the application.");

            // Reports Tab
            btnCheckDiskSpace.Text = "Check Disk Space";
            btnBackupSysInfo.Text = "Backup System Info";
            btnShowSystemInfo.Text = "Show System Info";
            BtnDiskSpaceReport.Text = "Disk Space Report";
            BtnMemoryUsageReport.Text = "Memory Usage Report";
            BtnGenerateSystemReport.Text = "Generate System Report";

            toolTip1.SetToolTip(btnCheckDiskSpace, "Displays used and available disk space.");
            toolTip1.SetToolTip(btnBackupSysInfo, "Creates a backup report of system info.");
            toolTip1.SetToolTip(btnShowSystemInfo, "Displays basic system information.");
            toolTip1.SetToolTip(BtnDiskSpaceReport, "Shows a detailed disk space report.");
            toolTip1.SetToolTip(BtnMemoryUsageReport, "Shows a memory usage report.");
            toolTip1.SetToolTip(BtnGenerateSystemReport, "Generates a comprehensive system report.");

            // About button in Reports tab (e.g. materialButton1 if present)
            // toolTip1.SetToolTip(materialButton1, "Displays information about the application.");

            // Settings Tab
            btnChangeLanguage.Text = "Change Language";
            BtnDarkMode.Text = "Dark Mode";
            btnAbout.Text = "About";

            toolTip1.SetToolTip(btnChangeLanguage, "Switch the application language between English and Arabic.");
            toolTip1.SetToolTip(BtnDarkMode, "Toggle between light and dark themes.");
            toolTip1.SetToolTip(btnAbout, "Displays information about the application.");
        }





        private void btnChangeLanguage_Click(object sender, EventArgs e)
        {
            if (currentLanguage == "English")
            {
                SetArabicLanguage();
                currentLanguage = "Arabic";
                MessageBox.Show("تم تغيير اللغة إلى العربية!", "تغيير اللغة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // تحديث لغة النافذة الإضافية
            }
            else
            {
                SetEnglishLanguage();
                currentLanguage = "English";
                MessageBox.Show("Language changed to English!", "Language Change", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // تحديث لغة النافذة الإضافية
            }
        }


        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }


        private void materialSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            MaterialSwitch sw = sender as MaterialSwitch;
            if (sw != null)
            {
                if (sw.Checked)
                {
                    // تفعيل الوضع الداكن
                    MaterialSkinManager.Instance.Theme = MaterialSkinManager.Themes.DARK;
                }
                else
                {
                    // تفعيل الوضع الفاتح
                    MaterialSkinManager.Instance.Theme = MaterialSkinManager.Themes.LIGHT;
                }
                MessageBox.Show("Dark Mode " + (sw.Checked ? "enabled" : "disabled"),
                                "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // عند فتح القائمة (إذا أردت تنفيذ شيء قبل العرض)
        private void ChangeThemeMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // مثال: يمكنك تمكين/تعطيل عناصر معينة قبل ظهور القائمة
        }

        // عند اختيار Dark Theme
        private void DarkTheme_Click(object sender, EventArgs e)
        {
            // استدعِ دالتك لتطبيق الثيم الداكن
            // SetDarkTheme();
            MessageBox.Show("Dark theme selected!");
        }

        // عند اختيار Light Theme
        private void LightTheme_Click(object sender, EventArgs e)
        {
            // استدعِ دالتك لتطبيق الثيم الفاتح
            // SetLightTheme();
            MessageBox.Show("Light theme selected!");
        }

        // عند تبديل مفتاح Dark Mode (BtnDarkMode)
        private void BtnDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (BtnDarkMode.Checked)
            {
                // تفعيل الوضع الداكن
                // SetDarkTheme();
                MessageBox.Show("Dark Mode enabled!");
            }
            else
            {
                // تفعيل الوضع الفاتح
                // SetLightTheme();
                MessageBox.Show("Dark Mode disabled!");
            }
        }
        // 2) زر النسخ الاحتياطي للنظام (System Backup)
        // - مثلاً: فتح واجهة "استعادة النظام" أو إنشاء نقطة استعادة (Restore Point)
        private void BtnSystemBackup_Click(object sender, EventArgs e)
        {
            try
            {
                // فتح واجهة خصائص النظام (التبويب الخاص بالحماية)
                // ملاحظة: قد يحتاج الأمر إلى صلاحيات إدارية
                Process.Start("SystemPropertiesProtection");
                // بديل: يمكنك استدعاء أوامر PowerShell لإنشاء نقطة استعادة:
                //   powershell.exe -Command "Checkpoint-Computer -Description 'Manual Restore Point' -RestorePointType 'MODIFY_SETTINGS'"
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء النسخ الاحتياطي للنظام: {ex.Message}",
                    "System Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3) زر تحديث التعريفات (Driver Update)
        // - مثلاً: فتح Device Manager ليتولى المستخدم تحديث التعريفات يدوياً
        private void BtnDriverUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("devmgmt.msc");
                MessageBox.Show("تم فتح إدارة الأجهزة. يمكنك تحديث التعريفات يدوياً.",
                    "Driver Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء فتح إدارة الأجهزة: {ex.Message}",
                    "Driver Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4) زر فحص سرعة الاتصال (Check Connection Speed)
        // - لا يوجد أمر مضمّن في الويندوز لفحص السرعة، يمكنك مثلاً فتح موقع Speedtest.net 
        //   أو استخدام أداة خارجية. هنا مثال لفتح صفحة الاختبار:
        private void BtnCheckConnectionSpeed_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("https://www.speedtest.net/");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذّر فتح موقع فحص السرعة: {ex.Message}",
                    "Connection Speed Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5) زر عرض الاتصالات النشطة (View Active Connections)
        private async void BtnViewActiveConnections_Click(object sender, EventArgs e)
        {
            try
            {
                // مثال: استخدام netstat لعرض الاتصالات
                string output = await GetCommandOutputAsync("netstat", "-an");
                // عرض النتائج في نافذة جديدة أو رسالة:
                MessageBox.Show(output, "Active Connections", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء جلب الاتصالات النشطة: {ex.Message}",
                    "View Connections Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 6) زر تشخيص الاتصال (Diagnose Connection)
        // - يمكن تشغيل أداة تشخيص الشبكة المضمنة في الويندوز (Network Adapter Troubleshooter)
        private void BtnDiagnoseConnection_Click(object sender, EventArgs e)
        {
            try
            {
                // يفتح مستكشف أخطاء الشبكة
                Process.Start("msdt.exe", "/id NetworkDiagnosticsNetworkAdapter");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تشغيل مستكشف الأخطاء: {ex.Message}",
                    "Diagnose Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 7) زر اختبار الاتصال (Ping Test)
        // - مثلاً: إجراء ping لـ 8.8.8.8 أو اسم نطاق (google.com)
        private async void BtnPingTest_Click(object sender, EventArgs e)
        {
            try
            {
                // إجراء ping من خلال cmd
                string output = await GetCommandOutputAsync("ping", "8.8.8.8");
                MessageBox.Show(output, "Ping Test Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء اختبار الاتصال: {ex.Message}",
                    "Ping Test Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 8) زر إنشاء تقرير النظام (Generate System Report)
        // - مثلاً: تشغيل msinfo32 مع إنشاء تقرير
        private void BtnGenerateSystemReport_Click(object sender, EventArgs e)
        {
            try
            {
                string reportPath = Path.Combine(Application.StartupPath, "SystemInfoReport.txt");
                Process.Start("msinfo32", $"/report \"{reportPath}\"");
                MessageBox.Show($"تم إنشاء تقرير النظام في:\n{reportPath}",
                    "System Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء إنشاء تقرير النظام: {ex.Message}",
                    "System Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 9) زر تقرير استخدام الذاكرة (Memory Usage Report)
        // - يمكن استخدام أوامر wmic أو PowerShell لجلب معلومات الذاكرة
        private async void BtnMemoryUsageReport_Click(object sender, EventArgs e)
        {
            try
            {
                // مثال بسيط باستخدام wmic لعرض الذاكرة الفارغة والإجمالية
                string output = await GetCommandOutputAsync("wmic", "OS get FreePhysicalMemory,TotalVisibleMemorySize /Value");
                MessageBox.Show(output, "Memory Usage Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء إنشاء تقرير الذاكرة: {ex.Message}",
                    "Memory Usage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

    }

}
