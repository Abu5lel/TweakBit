using System;
using System.Windows.Forms;
using MaterialSkin.Controls;
using System.Drawing;

namespace UltimatePCBooster
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// تنظيف الموارد
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnCheckDiskSpace = new MaterialSkin.Controls.MaterialButton();
            this.btnResetNetwork = new MaterialSkin.Controls.MaterialButton();
            this.btnShowNetworkInfo = new MaterialSkin.Controls.MaterialButton();
            this.btnUpdateSystem = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableMouseEnhance = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableStartup = new MaterialSkin.Controls.MaterialButton();
            this.btnSetPowerPlan = new MaterialSkin.Controls.MaterialButton();
            this.btnClearDNSCache = new MaterialSkin.Controls.MaterialButton();
            this.btnOptimizeAll = new MaterialSkin.Controls.MaterialButton();
            this.btnOptimizeMemory = new MaterialSkin.Controls.MaterialButton();
            this.btnBackupSysInfo = new MaterialSkin.Controls.MaterialButton();
            this.btnShowSystemInfo = new MaterialSkin.Controls.MaterialButton();
            this.btnCleanTemp = new MaterialSkin.Controls.MaterialButton();
            this.btnRunDiskCleanup = new MaterialSkin.Controls.MaterialButton();
            this.btnDefragDisk = new MaterialSkin.Controls.MaterialButton();
            this.btnCleanRecycleBin = new MaterialSkin.Controls.MaterialButton();
            this.Settings = new System.Windows.Forms.TabPage();
            this.btnAbout = new MaterialSkin.Controls.MaterialButton();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.BtnDarkMode = new MaterialSkin.Controls.MaterialSwitch();
            this.btnChangeLanguage = new MaterialSkin.Controls.MaterialButton();
            this.ChangeThemeMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.DarkTheme = new System.Windows.Forms.ToolStripMenuItem();
            this.LightTheme = new System.Windows.Forms.ToolStripMenuItem();
            this.Reports = new System.Windows.Forms.TabPage();
            this.BtnDiskSpaceReport = new MaterialSkin.Controls.MaterialButton();
            this.BtnMemoryUsageReport = new MaterialSkin.Controls.MaterialButton();
            this.BtnGenerateSystemReport = new MaterialSkin.Controls.MaterialButton();
            this.materialButton1 = new MaterialSkin.Controls.MaterialButton();
            this.Network = new System.Windows.Forms.TabPage();
            this.BtnPingTest = new MaterialSkin.Controls.MaterialButton();
            this.BtnDiagnoseConnection = new MaterialSkin.Controls.MaterialButton();
            this.BtnViewActiveConnections = new MaterialSkin.Controls.MaterialButton();
            this.BtnCheckConnectionSpeed = new MaterialSkin.Controls.MaterialButton();
            this.materialButton2 = new MaterialSkin.Controls.MaterialButton();
            this.Tools = new System.Windows.Forms.TabPage();
            this.BtnSystemBackup = new MaterialSkin.Controls.MaterialButton();
            this.BtnDriverUpdate = new MaterialSkin.Controls.MaterialButton();
            this.materialButton3 = new MaterialSkin.Controls.MaterialButton();
            this.Tweak = new System.Windows.Forms.TabPage();
            this.materialButton4 = new MaterialSkin.Controls.MaterialButton();
            this.materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            this.tabFrame = new System.Windows.Forms.TabPage();
            this.Files = new System.Windows.Forms.TabPage();
            this.materialButton5 = new MaterialSkin.Controls.MaterialButton();
            this.progressBarCleanTemp = new System.Windows.Forms.ProgressBar();
            this.Settings.SuspendLayout();
            this.materialCard1.SuspendLayout();
            this.ChangeThemeMenu.SuspendLayout();
            this.Reports.SuspendLayout();
            this.Network.SuspendLayout();
            this.Tools.SuspendLayout();
            this.Tweak.SuspendLayout();
            this.materialTabControl1.SuspendLayout();
            this.Files.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "programming.png");
            this.imageList1.Images.SetKeyName(1, "settings.png");
            this.imageList1.Images.SetKeyName(2, "customer-support.png");
            this.imageList1.Images.SetKeyName(3, "merkletreesdiagramchartflowchartprocess_95911 (1).png");
            this.imageList1.Images.SetKeyName(4, "report.png");
            this.imageList1.Images.SetKeyName(5, "fps.png");
            this.imageList1.Images.SetKeyName(6, "folder.png");
            // 
            // toolTip1
            // 
            this.toolTip1.Popup += new System.Windows.Forms.PopupEventHandler(this.toolTip1_Popup);
            // 
            // btnCheckDiskSpace
            // 
            this.btnCheckDiskSpace.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCheckDiskSpace.AutoSize = false;
            this.btnCheckDiskSpace.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCheckDiskSpace.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCheckDiskSpace.Depth = 0;
            this.btnCheckDiskSpace.HighEmphasis = true;
            this.btnCheckDiskSpace.Icon = null;
            this.btnCheckDiskSpace.Location = new System.Drawing.Point(265, 249);
            this.btnCheckDiskSpace.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCheckDiskSpace.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCheckDiskSpace.Name = "btnCheckDiskSpace";
            this.btnCheckDiskSpace.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCheckDiskSpace.Size = new System.Drawing.Size(344, 40);
            this.btnCheckDiskSpace.TabIndex = 7;
            this.btnCheckDiskSpace.Text = "CHECK DISK SPACE";
            this.toolTip1.SetToolTip(this.btnCheckDiskSpace, "Shows the used and available storage space on disks.\n");
            this.btnCheckDiskSpace.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCheckDiskSpace.UseAccentColor = false;
            this.btnCheckDiskSpace.UseVisualStyleBackColor = true;
            this.btnCheckDiskSpace.Click += new System.EventHandler(this.btnCheckDiskSpace_Click);
            // 
            // btnResetNetwork
            // 
            this.btnResetNetwork.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnResetNetwork.AutoSize = false;
            this.btnResetNetwork.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnResetNetwork.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnResetNetwork.Depth = 0;
            this.btnResetNetwork.HighEmphasis = true;
            this.btnResetNetwork.Icon = null;
            this.btnResetNetwork.Location = new System.Drawing.Point(485, 249);
            this.btnResetNetwork.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnResetNetwork.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnResetNetwork.Name = "btnResetNetwork";
            this.btnResetNetwork.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnResetNetwork.Size = new System.Drawing.Size(344, 40);
            this.btnResetNetwork.TabIndex = 16;
            this.btnResetNetwork.Text = "RESET NETWORK";
            this.toolTip1.SetToolTip(this.btnResetNetwork, "Resets network settings to default to fix connectivity issues.");
            this.btnResetNetwork.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnResetNetwork.UseAccentColor = false;
            this.btnResetNetwork.UseVisualStyleBackColor = true;
            this.btnResetNetwork.Click += new System.EventHandler(this.btnResetNetwork_Click);
            // 
            // btnShowNetworkInfo
            // 
            this.btnShowNetworkInfo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnShowNetworkInfo.AutoSize = false;
            this.btnShowNetworkInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnShowNetworkInfo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnShowNetworkInfo.Depth = 0;
            this.btnShowNetworkInfo.HighEmphasis = true;
            this.btnShowNetworkInfo.Icon = null;
            this.btnShowNetworkInfo.Location = new System.Drawing.Point(46, 249);
            this.btnShowNetworkInfo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnShowNetworkInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnShowNetworkInfo.Name = "btnShowNetworkInfo";
            this.btnShowNetworkInfo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnShowNetworkInfo.Size = new System.Drawing.Size(344, 40);
            this.btnShowNetworkInfo.TabIndex = 17;
            this.btnShowNetworkInfo.Text = "SHOW NETWORK INFO";
            this.toolTip1.SetToolTip(this.btnShowNetworkInfo, "Displays network information such as IP address, status, and connection speed.");
            this.btnShowNetworkInfo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnShowNetworkInfo.UseAccentColor = false;
            this.btnShowNetworkInfo.UseVisualStyleBackColor = true;
            this.btnShowNetworkInfo.Click += new System.EventHandler(this.btnShowSystemInfo_Click);
            // 
            // btnUpdateSystem
            // 
            this.btnUpdateSystem.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnUpdateSystem.AutoSize = false;
            this.btnUpdateSystem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpdateSystem.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUpdateSystem.Depth = 0;
            this.btnUpdateSystem.HighEmphasis = true;
            this.btnUpdateSystem.Icon = null;
            this.btnUpdateSystem.Location = new System.Drawing.Point(264, 353);
            this.btnUpdateSystem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUpdateSystem.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUpdateSystem.Name = "btnUpdateSystem";
            this.btnUpdateSystem.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUpdateSystem.Size = new System.Drawing.Size(344, 40);
            this.btnUpdateSystem.TabIndex = 20;
            this.btnUpdateSystem.Text = "UPDATE SYSTEM";
            this.toolTip1.SetToolTip(this.btnUpdateSystem, "Checks for system updates and installs them to enhance performance and security.");
            this.btnUpdateSystem.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUpdateSystem.UseAccentColor = false;
            this.btnUpdateSystem.UseVisualStyleBackColor = true;
            this.btnUpdateSystem.Click += new System.EventHandler(this.btnUpdateSystem_Click);
            // 
            // btnDisableMouseEnhance
            // 
            this.btnDisableMouseEnhance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDisableMouseEnhance.AutoSize = false;
            this.btnDisableMouseEnhance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDisableMouseEnhance.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDisableMouseEnhance.Depth = 0;
            this.btnDisableMouseEnhance.HighEmphasis = true;
            this.btnDisableMouseEnhance.Icon = null;
            this.btnDisableMouseEnhance.Location = new System.Drawing.Point(264, 225);
            this.btnDisableMouseEnhance.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDisableMouseEnhance.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDisableMouseEnhance.Name = "btnDisableMouseEnhance";
            this.btnDisableMouseEnhance.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDisableMouseEnhance.Size = new System.Drawing.Size(344, 40);
            this.btnDisableMouseEnhance.TabIndex = 22;
            this.btnDisableMouseEnhance.Text = "DISABLE MOUSE ENHANCE";
            this.toolTip1.SetToolTip(this.btnDisableMouseEnhance, "Disables the \"Enhance Pointer Precision\" feature for better accuracy.\n");
            this.btnDisableMouseEnhance.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDisableMouseEnhance.UseAccentColor = false;
            this.btnDisableMouseEnhance.UseVisualStyleBackColor = true;
            this.btnDisableMouseEnhance.Click += new System.EventHandler(this.btnDisableMouseEnhance_Click);
            // 
            // btnDisableStartup
            // 
            this.btnDisableStartup.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDisableStartup.AutoSize = false;
            this.btnDisableStartup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDisableStartup.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDisableStartup.Depth = 0;
            this.btnDisableStartup.HighEmphasis = true;
            this.btnDisableStartup.Icon = null;
            this.btnDisableStartup.Location = new System.Drawing.Point(264, 156);
            this.btnDisableStartup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDisableStartup.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDisableStartup.Name = "btnDisableStartup";
            this.btnDisableStartup.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDisableStartup.Size = new System.Drawing.Size(344, 40);
            this.btnDisableStartup.TabIndex = 18;
            this.btnDisableStartup.Text = "DISABLE STARTUP PROGRAMS";
            this.toolTip1.SetToolTip(this.btnDisableStartup, "Disables programs that automatically run at system startup, reducing boot time.");
            this.btnDisableStartup.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDisableStartup.UseAccentColor = false;
            this.btnDisableStartup.UseVisualStyleBackColor = true;
            this.btnDisableStartup.Click += new System.EventHandler(this.btnDisableStartup_Click);
            // 
            // btnSetPowerPlan
            // 
            this.btnSetPowerPlan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSetPowerPlan.AutoSize = false;
            this.btnSetPowerPlan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSetPowerPlan.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSetPowerPlan.Depth = 0;
            this.btnSetPowerPlan.HighEmphasis = true;
            this.btnSetPowerPlan.Icon = null;
            this.btnSetPowerPlan.Location = new System.Drawing.Point(264, 92);
            this.btnSetPowerPlan.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSetPowerPlan.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSetPowerPlan.Name = "btnSetPowerPlan";
            this.btnSetPowerPlan.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSetPowerPlan.Size = new System.Drawing.Size(344, 40);
            this.btnSetPowerPlan.TabIndex = 17;
            this.btnSetPowerPlan.Text = "CHANGE POWER PLAN";
            this.toolTip1.SetToolTip(this.btnSetPowerPlan, "Allows you to change the system\'s power plan settings (e.g., High Performance, Ba" +
        "lanced, or Power Saver");
            this.btnSetPowerPlan.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSetPowerPlan.UseAccentColor = false;
            this.btnSetPowerPlan.UseVisualStyleBackColor = true;
            this.btnSetPowerPlan.Click += new System.EventHandler(this.btnSetPowerPlan_Click);
            // 
            // btnClearDNSCache
            // 
            this.btnClearDNSCache.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClearDNSCache.AutoSize = false;
            this.btnClearDNSCache.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClearDNSCache.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnClearDNSCache.Depth = 0;
            this.btnClearDNSCache.HighEmphasis = true;
            this.btnClearDNSCache.Icon = null;
            this.btnClearDNSCache.Location = new System.Drawing.Point(268, 206);
            this.btnClearDNSCache.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClearDNSCache.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnClearDNSCache.Name = "btnClearDNSCache";
            this.btnClearDNSCache.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClearDNSCache.Size = new System.Drawing.Size(344, 40);
            this.btnClearDNSCache.TabIndex = 8;
            this.btnClearDNSCache.Text = "CLEAR DNS CACHE";
            this.toolTip1.SetToolTip(this.btnClearDNSCache, "Clears the DNS cache to resolve internet connectivity issues.\n");
            this.btnClearDNSCache.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClearDNSCache.UseAccentColor = false;
            this.btnClearDNSCache.UseVisualStyleBackColor = true;
            this.btnClearDNSCache.Click += new System.EventHandler(this.btnClearDNSCache_Click);
            // 
            // btnOptimizeAll
            // 
            this.btnOptimizeAll.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOptimizeAll.AutoSize = false;
            this.btnOptimizeAll.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOptimizeAll.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOptimizeAll.Depth = 0;
            this.btnOptimizeAll.HighEmphasis = true;
            this.btnOptimizeAll.Icon = null;
            this.btnOptimizeAll.Location = new System.Drawing.Point(268, 320);
            this.btnOptimizeAll.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnOptimizeAll.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOptimizeAll.Name = "btnOptimizeAll";
            this.btnOptimizeAll.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOptimizeAll.Size = new System.Drawing.Size(344, 40);
            this.btnOptimizeAll.TabIndex = 14;
            this.btnOptimizeAll.Text = "OPTIMIZE ALL";
            this.toolTip1.SetToolTip(this.btnOptimizeAll, "Executes all the system optimization tasks at once.");
            this.btnOptimizeAll.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOptimizeAll.UseAccentColor = false;
            this.btnOptimizeAll.UseVisualStyleBackColor = true;
            this.btnOptimizeAll.Click += new System.EventHandler(this.btnOptimizeAll_Click);
            // 
            // btnOptimizeMemory
            // 
            this.btnOptimizeMemory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOptimizeMemory.AutoSize = false;
            this.btnOptimizeMemory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOptimizeMemory.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOptimizeMemory.Depth = 0;
            this.btnOptimizeMemory.HighEmphasis = true;
            this.btnOptimizeMemory.Icon = null;
            this.btnOptimizeMemory.Location = new System.Drawing.Point(268, 100);
            this.btnOptimizeMemory.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnOptimizeMemory.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOptimizeMemory.Name = "btnOptimizeMemory";
            this.btnOptimizeMemory.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOptimizeMemory.Size = new System.Drawing.Size(344, 40);
            this.btnOptimizeMemory.TabIndex = 1;
            this.btnOptimizeMemory.Text = "OPTIMIZE MEMORY";
            this.toolTip1.SetToolTip(this.btnOptimizeMemory, "This option optimizes memory for better performance.");
            this.btnOptimizeMemory.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOptimizeMemory.UseAccentColor = false;
            this.btnOptimizeMemory.UseVisualStyleBackColor = true;
            this.btnOptimizeMemory.Click += new System.EventHandler(this.btnOptimizeMemory_Click);
            // 
            // btnBackupSysInfo
            // 
            this.btnBackupSysInfo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackupSysInfo.AutoSize = false;
            this.btnBackupSysInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBackupSysInfo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBackupSysInfo.Depth = 0;
            this.btnBackupSysInfo.HighEmphasis = true;
            this.btnBackupSysInfo.Icon = null;
            this.btnBackupSysInfo.Location = new System.Drawing.Point(49, 312);
            this.btnBackupSysInfo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnBackupSysInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBackupSysInfo.Name = "btnBackupSysInfo";
            this.btnBackupSysInfo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnBackupSysInfo.Size = new System.Drawing.Size(344, 40);
            this.btnBackupSysInfo.TabIndex = 14;
            this.btnBackupSysInfo.Text = "BACKUP SYSTEM INFO";
            this.toolTip1.SetToolTip(this.btnBackupSysInfo, "Creates a backup of system settings and essential information.");
            this.btnBackupSysInfo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBackupSysInfo.UseAccentColor = false;
            this.btnBackupSysInfo.UseVisualStyleBackColor = true;
            this.btnBackupSysInfo.Click += new System.EventHandler(this.btnBackupSysInfo_Click);
            // 
            // btnShowSystemInfo
            // 
            this.btnShowSystemInfo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnShowSystemInfo.AutoSize = false;
            this.btnShowSystemInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnShowSystemInfo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnShowSystemInfo.Depth = 0;
            this.btnShowSystemInfo.HighEmphasis = true;
            this.btnShowSystemInfo.Icon = null;
            this.btnShowSystemInfo.Location = new System.Drawing.Point(488, 312);
            this.btnShowSystemInfo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnShowSystemInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnShowSystemInfo.Name = "btnShowSystemInfo";
            this.btnShowSystemInfo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnShowSystemInfo.Size = new System.Drawing.Size(344, 40);
            this.btnShowSystemInfo.TabIndex = 13;
            this.btnShowSystemInfo.Text = "SHOW SYSTEM INFO";
            this.toolTip1.SetToolTip(this.btnShowSystemInfo, "Displays basic system information such as version, processor type, and memory.");
            this.btnShowSystemInfo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnShowSystemInfo.UseAccentColor = false;
            this.btnShowSystemInfo.UseVisualStyleBackColor = true;
            this.btnShowSystemInfo.Click += new System.EventHandler(this.btnShowSystemInfo_Click);
            // 
            // btnCleanTemp
            // 
            this.btnCleanTemp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCleanTemp.AutoSize = false;
            this.btnCleanTemp.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCleanTemp.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCleanTemp.Depth = 0;
            this.btnCleanTemp.HighEmphasis = true;
            this.btnCleanTemp.Icon = null;
            this.btnCleanTemp.Location = new System.Drawing.Point(70, 80);
            this.btnCleanTemp.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCleanTemp.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCleanTemp.Name = "btnCleanTemp";
            this.btnCleanTemp.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCleanTemp.Size = new System.Drawing.Size(344, 40);
            this.btnCleanTemp.TabIndex = 11;
            this.btnCleanTemp.Text = "CLEAN TEMPORARY FILES";
            this.toolTip1.SetToolTip(this.btnCleanTemp, "This option cleans temporary files to free up space.");
            this.btnCleanTemp.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCleanTemp.UseAccentColor = false;
            this.btnCleanTemp.UseVisualStyleBackColor = true;
            this.btnCleanTemp.Click += new System.EventHandler(this.btnCleanTemp_Click);
            // 
            // btnRunDiskCleanup
            // 
            this.btnRunDiskCleanup.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRunDiskCleanup.AutoSize = false;
            this.btnRunDiskCleanup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRunDiskCleanup.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRunDiskCleanup.Depth = 0;
            this.btnRunDiskCleanup.HighEmphasis = true;
            this.btnRunDiskCleanup.Icon = null;
            this.btnRunDiskCleanup.Location = new System.Drawing.Point(70, 195);
            this.btnRunDiskCleanup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRunDiskCleanup.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRunDiskCleanup.Name = "btnRunDiskCleanup";
            this.btnRunDiskCleanup.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRunDiskCleanup.Size = new System.Drawing.Size(344, 40);
            this.btnRunDiskCleanup.TabIndex = 12;
            this.btnRunDiskCleanup.Text = "RUN DISK CLEANUP";
            this.toolTip1.SetToolTip(this.btnRunDiskCleanup, "Runs the disk cleanup tool to remove unnecessary files.");
            this.btnRunDiskCleanup.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRunDiskCleanup.UseAccentColor = false;
            this.btnRunDiskCleanup.UseVisualStyleBackColor = true;
            this.btnRunDiskCleanup.Click += new System.EventHandler(this.btnRunDiskCleanup_Click);
            // 
            // btnDefragDisk
            // 
            this.btnDefragDisk.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDefragDisk.AutoSize = false;
            this.btnDefragDisk.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDefragDisk.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDefragDisk.Depth = 0;
            this.btnDefragDisk.HighEmphasis = true;
            this.btnDefragDisk.Icon = null;
            this.btnDefragDisk.Location = new System.Drawing.Point(444, 195);
            this.btnDefragDisk.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDefragDisk.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDefragDisk.Name = "btnDefragDisk";
            this.btnDefragDisk.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDefragDisk.Size = new System.Drawing.Size(344, 40);
            this.btnDefragDisk.TabIndex = 22;
            this.btnDefragDisk.Text = "DEFRAGMENT DISK";
            this.toolTip1.SetToolTip(this.btnDefragDisk, "Reorganizes data on the hard disk to improve read and write speeds.");
            this.btnDefragDisk.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDefragDisk.UseAccentColor = false;
            this.btnDefragDisk.UseVisualStyleBackColor = true;
            this.btnDefragDisk.Click += new System.EventHandler(this.btnDefragDisk_Click);
            // 
            // btnCleanRecycleBin
            // 
            this.btnCleanRecycleBin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCleanRecycleBin.AutoSize = false;
            this.btnCleanRecycleBin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCleanRecycleBin.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCleanRecycleBin.Depth = 0;
            this.btnCleanRecycleBin.HighEmphasis = true;
            this.btnCleanRecycleBin.Icon = null;
            this.btnCleanRecycleBin.Location = new System.Drawing.Point(444, 80);
            this.btnCleanRecycleBin.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCleanRecycleBin.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCleanRecycleBin.Name = "btnCleanRecycleBin";
            this.btnCleanRecycleBin.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCleanRecycleBin.Size = new System.Drawing.Size(344, 40);
            this.btnCleanRecycleBin.TabIndex = 23;
            this.btnCleanRecycleBin.Text = "CLEAN RECYCLE BIN";
            this.toolTip1.SetToolTip(this.btnCleanRecycleBin, "Empties the Recycle Bin to free up space.");
            this.btnCleanRecycleBin.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCleanRecycleBin.UseAccentColor = false;
            this.btnCleanRecycleBin.UseVisualStyleBackColor = true;
            this.btnCleanRecycleBin.Click += new System.EventHandler(this.btnCleanRecycleBin_Click);
            // 
            // Settings
            // 
            this.Settings.Controls.Add(this.btnAbout);
            this.Settings.Controls.Add(this.materialCard1);
            this.Settings.ImageKey = "settings.png";
            this.Settings.Location = new System.Drawing.Point(4, 39);
            this.Settings.Name = "Settings";
            this.Settings.Padding = new System.Windows.Forms.Padding(3);
            this.Settings.Size = new System.Drawing.Size(874, 539);
            this.Settings.TabIndex = 1;
            this.Settings.Text = "Settings";
            this.Settings.UseVisualStyleBackColor = true;
            this.Settings.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.AutoSize = false;
            this.btnAbout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAbout.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAbout.Depth = 0;
            this.btnAbout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAbout.HighEmphasis = true;
            this.btnAbout.Icon = null;
            this.btnAbout.Location = new System.Drawing.Point(3, 499);
            this.btnAbout.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAbout.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAbout.Size = new System.Drawing.Size(868, 37);
            this.btnAbout.TabIndex = 25;
            this.btnAbout.Text = "ABOUT";
            this.btnAbout.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAbout.UseAccentColor = false;
            this.btnAbout.UseVisualStyleBackColor = false;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.BtnDarkMode);
            this.materialCard1.Controls.Add(this.btnChangeLanguage);
            this.materialCard1.Depth = 0;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(17, 14);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(282, 226);
            this.materialCard1.TabIndex = 26;
            // 
            // BtnDarkMode
            // 
            this.BtnDarkMode.AutoSize = true;
            this.BtnDarkMode.Checked = true;
            this.BtnDarkMode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.BtnDarkMode.Depth = 0;
            this.BtnDarkMode.Location = new System.Drawing.Point(18, 73);
            this.BtnDarkMode.Margin = new System.Windows.Forms.Padding(0);
            this.BtnDarkMode.MouseLocation = new System.Drawing.Point(-1, -1);
            this.BtnDarkMode.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnDarkMode.Name = "BtnDarkMode";
            this.BtnDarkMode.Ripple = true;
            this.BtnDarkMode.Size = new System.Drawing.Size(135, 37);
            this.BtnDarkMode.TabIndex = 26;
            this.BtnDarkMode.Text = "Dark Mode";
            this.BtnDarkMode.UseVisualStyleBackColor = true;
            this.BtnDarkMode.CheckedChanged += new System.EventHandler(this.materialSwitch1_CheckedChanged);
            // 
            // btnChangeLanguage
            // 
            this.btnChangeLanguage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnChangeLanguage.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnChangeLanguage.Depth = 0;
            this.btnChangeLanguage.HighEmphasis = true;
            this.btnChangeLanguage.Icon = null;
            this.btnChangeLanguage.Location = new System.Drawing.Point(18, 20);
            this.btnChangeLanguage.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnChangeLanguage.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnChangeLanguage.Name = "btnChangeLanguage";
            this.btnChangeLanguage.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnChangeLanguage.Size = new System.Drawing.Size(160, 36);
            this.btnChangeLanguage.TabIndex = 23;
            this.btnChangeLanguage.Text = "Change Language";
            this.btnChangeLanguage.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnChangeLanguage.UseAccentColor = false;
            this.btnChangeLanguage.Click += new System.EventHandler(this.btnChangeLanguage_Click);
            // 
            // ChangeThemeMenu
            // 
            this.ChangeThemeMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DarkTheme,
            this.LightTheme});
            this.ChangeThemeMenu.Name = "ChangeThemeMenu";
            this.ChangeThemeMenu.Size = new System.Drawing.Size(142, 48);
            this.ChangeThemeMenu.Text = "ChangeThemeMenu";
            this.ChangeThemeMenu.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // DarkTheme
            // 
            this.DarkTheme.Name = "DarkTheme";
            this.DarkTheme.Size = new System.Drawing.Size(141, 22);
            this.DarkTheme.Text = "Dark Theme";
            // 
            // LightTheme
            // 
            this.LightTheme.Name = "LightTheme";
            this.LightTheme.Size = new System.Drawing.Size(141, 22);
            this.LightTheme.Text = "Light Theme";
            // 
            // Reports
            // 
            this.Reports.Controls.Add(this.BtnDiskSpaceReport);
            this.Reports.Controls.Add(this.BtnMemoryUsageReport);
            this.Reports.Controls.Add(this.BtnGenerateSystemReport);
            this.Reports.Controls.Add(this.materialButton1);
            this.Reports.Controls.Add(this.btnBackupSysInfo);
            this.Reports.Controls.Add(this.btnShowSystemInfo);
            this.Reports.Controls.Add(this.btnCheckDiskSpace);
            this.Reports.ImageKey = "report.png";
            this.Reports.Location = new System.Drawing.Point(4, 39);
            this.Reports.Name = "Reports";
            this.Reports.Padding = new System.Windows.Forms.Padding(3);
            this.Reports.Size = new System.Drawing.Size(874, 539);
            this.Reports.TabIndex = 4;
            this.Reports.Text = "Reports";
            this.Reports.UseVisualStyleBackColor = true;
            // 
            // BtnDiskSpaceReport
            // 
            this.BtnDiskSpaceReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnDiskSpaceReport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnDiskSpaceReport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnDiskSpaceReport.Depth = 0;
            this.BtnDiskSpaceReport.HighEmphasis = true;
            this.BtnDiskSpaceReport.Icon = null;
            this.BtnDiskSpaceReport.Location = new System.Drawing.Point(549, 201);
            this.BtnDiskSpaceReport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnDiskSpaceReport.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnDiskSpaceReport.Name = "BtnDiskSpaceReport";
            this.BtnDiskSpaceReport.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnDiskSpaceReport.Size = new System.Drawing.Size(162, 36);
            this.BtnDiskSpaceReport.TabIndex = 29;
            this.BtnDiskSpaceReport.Text = "Disk Space Report";
            this.BtnDiskSpaceReport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnDiskSpaceReport.UseAccentColor = false;
            this.BtnDiskSpaceReport.UseVisualStyleBackColor = true;
            // 
            // BtnMemoryUsageReport
            // 
            this.BtnMemoryUsageReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnMemoryUsageReport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnMemoryUsageReport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnMemoryUsageReport.Depth = 0;
            this.BtnMemoryUsageReport.HighEmphasis = true;
            this.BtnMemoryUsageReport.Icon = null;
            this.BtnMemoryUsageReport.Location = new System.Drawing.Point(348, 201);
            this.BtnMemoryUsageReport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnMemoryUsageReport.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnMemoryUsageReport.Name = "BtnMemoryUsageReport";
            this.BtnMemoryUsageReport.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnMemoryUsageReport.Size = new System.Drawing.Size(193, 36);
            this.BtnMemoryUsageReport.TabIndex = 28;
            this.BtnMemoryUsageReport.Text = "Memory Usage Report";
            this.BtnMemoryUsageReport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnMemoryUsageReport.UseAccentColor = false;
            this.BtnMemoryUsageReport.UseVisualStyleBackColor = true;
            this.BtnMemoryUsageReport.Click += new System.EventHandler(this.BtnMemoryUsageReport_Click);
            // 
            // BtnGenerateSystemReport
            // 
            this.BtnGenerateSystemReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnGenerateSystemReport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnGenerateSystemReport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnGenerateSystemReport.Depth = 0;
            this.BtnGenerateSystemReport.HighEmphasis = true;
            this.BtnGenerateSystemReport.Icon = null;
            this.BtnGenerateSystemReport.Location = new System.Drawing.Point(126, 201);
            this.BtnGenerateSystemReport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnGenerateSystemReport.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnGenerateSystemReport.Name = "BtnGenerateSystemReport";
            this.BtnGenerateSystemReport.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnGenerateSystemReport.Size = new System.Drawing.Size(214, 36);
            this.BtnGenerateSystemReport.TabIndex = 27;
            this.BtnGenerateSystemReport.Text = "Generate System Report";
            this.BtnGenerateSystemReport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnGenerateSystemReport.UseAccentColor = false;
            this.BtnGenerateSystemReport.UseVisualStyleBackColor = true;
            this.BtnGenerateSystemReport.Click += new System.EventHandler(this.BtnGenerateSystemReport_Click);
            // 
            // materialButton1
            // 
            this.materialButton1.AutoSize = false;
            this.materialButton1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton1.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton1.Depth = 0;
            this.materialButton1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.materialButton1.HighEmphasis = true;
            this.materialButton1.Icon = null;
            this.materialButton1.Location = new System.Drawing.Point(3, 499);
            this.materialButton1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton1.Name = "materialButton1";
            this.materialButton1.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton1.Size = new System.Drawing.Size(868, 37);
            this.materialButton1.TabIndex = 26;
            this.materialButton1.Text = "ABOUT";
            this.materialButton1.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton1.UseAccentColor = false;
            this.materialButton1.UseVisualStyleBackColor = false;
            // 
            // Network
            // 
            this.Network.Controls.Add(this.BtnPingTest);
            this.Network.Controls.Add(this.BtnDiagnoseConnection);
            this.Network.Controls.Add(this.BtnViewActiveConnections);
            this.Network.Controls.Add(this.BtnCheckConnectionSpeed);
            this.Network.Controls.Add(this.materialButton2);
            this.Network.Controls.Add(this.btnShowNetworkInfo);
            this.Network.Controls.Add(this.btnResetNetwork);
            this.Network.ImageKey = "merkletreesdiagramchartflowchartprocess_95911 (1).png";
            this.Network.Location = new System.Drawing.Point(4, 39);
            this.Network.Name = "Network";
            this.Network.Padding = new System.Windows.Forms.Padding(3);
            this.Network.Size = new System.Drawing.Size(874, 539);
            this.Network.TabIndex = 3;
            this.Network.Text = "Network";
            this.Network.UseVisualStyleBackColor = true;
            // 
            // BtnPingTest
            // 
            this.BtnPingTest.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnPingTest.AutoSize = false;
            this.BtnPingTest.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnPingTest.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnPingTest.Depth = 0;
            this.BtnPingTest.HighEmphasis = true;
            this.BtnPingTest.Icon = null;
            this.BtnPingTest.Location = new System.Drawing.Point(46, 201);
            this.BtnPingTest.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnPingTest.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnPingTest.Name = "BtnPingTest";
            this.BtnPingTest.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnPingTest.Size = new System.Drawing.Size(344, 36);
            this.BtnPingTest.TabIndex = 30;
            this.BtnPingTest.Text = "Ping Test";
            this.BtnPingTest.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnPingTest.UseAccentColor = false;
            this.BtnPingTest.UseVisualStyleBackColor = true;
            this.BtnPingTest.Click += new System.EventHandler(this.BtnPingTest_Click);
            // 
            // BtnDiagnoseConnection
            // 
            this.BtnDiagnoseConnection.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnDiagnoseConnection.AutoSize = false;
            this.BtnDiagnoseConnection.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnDiagnoseConnection.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnDiagnoseConnection.Depth = 0;
            this.BtnDiagnoseConnection.HighEmphasis = true;
            this.BtnDiagnoseConnection.Icon = null;
            this.BtnDiagnoseConnection.Location = new System.Drawing.Point(485, 153);
            this.BtnDiagnoseConnection.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnDiagnoseConnection.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnDiagnoseConnection.Name = "BtnDiagnoseConnection";
            this.BtnDiagnoseConnection.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnDiagnoseConnection.Size = new System.Drawing.Size(344, 36);
            this.BtnDiagnoseConnection.TabIndex = 29;
            this.BtnDiagnoseConnection.Text = "Diagnose Connection";
            this.BtnDiagnoseConnection.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnDiagnoseConnection.UseAccentColor = false;
            this.BtnDiagnoseConnection.UseVisualStyleBackColor = true;
            this.BtnDiagnoseConnection.Click += new System.EventHandler(this.BtnDiagnoseConnection_Click);
            // 
            // BtnViewActiveConnections
            // 
            this.BtnViewActiveConnections.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnViewActiveConnections.AutoSize = false;
            this.BtnViewActiveConnections.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnViewActiveConnections.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnViewActiveConnections.Depth = 0;
            this.BtnViewActiveConnections.HighEmphasis = true;
            this.BtnViewActiveConnections.Icon = null;
            this.BtnViewActiveConnections.Location = new System.Drawing.Point(485, 201);
            this.BtnViewActiveConnections.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnViewActiveConnections.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnViewActiveConnections.Name = "BtnViewActiveConnections";
            this.BtnViewActiveConnections.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnViewActiveConnections.Size = new System.Drawing.Size(344, 36);
            this.BtnViewActiveConnections.TabIndex = 28;
            this.BtnViewActiveConnections.Text = "View Active Connections";
            this.BtnViewActiveConnections.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnViewActiveConnections.UseAccentColor = false;
            this.BtnViewActiveConnections.UseVisualStyleBackColor = true;
            this.BtnViewActiveConnections.Click += new System.EventHandler(this.BtnViewActiveConnections_Click);
            // 
            // BtnCheckConnectionSpeed
            // 
            this.BtnCheckConnectionSpeed.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnCheckConnectionSpeed.AutoSize = false;
            this.BtnCheckConnectionSpeed.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnCheckConnectionSpeed.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnCheckConnectionSpeed.Depth = 0;
            this.BtnCheckConnectionSpeed.HighEmphasis = true;
            this.BtnCheckConnectionSpeed.Icon = null;
            this.BtnCheckConnectionSpeed.Location = new System.Drawing.Point(46, 153);
            this.BtnCheckConnectionSpeed.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnCheckConnectionSpeed.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnCheckConnectionSpeed.Name = "BtnCheckConnectionSpeed";
            this.BtnCheckConnectionSpeed.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnCheckConnectionSpeed.Size = new System.Drawing.Size(344, 36);
            this.BtnCheckConnectionSpeed.TabIndex = 27;
            this.BtnCheckConnectionSpeed.Text = "Check Connection Speed";
            this.BtnCheckConnectionSpeed.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnCheckConnectionSpeed.UseAccentColor = false;
            this.BtnCheckConnectionSpeed.UseVisualStyleBackColor = true;
            this.BtnCheckConnectionSpeed.Click += new System.EventHandler(this.BtnCheckConnectionSpeed_Click);
            // 
            // materialButton2
            // 
            this.materialButton2.AutoSize = false;
            this.materialButton2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton2.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton2.Depth = 0;
            this.materialButton2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.materialButton2.HighEmphasis = true;
            this.materialButton2.Icon = null;
            this.materialButton2.Location = new System.Drawing.Point(3, 499);
            this.materialButton2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton2.Name = "materialButton2";
            this.materialButton2.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton2.Size = new System.Drawing.Size(868, 37);
            this.materialButton2.TabIndex = 26;
            this.materialButton2.Text = "ABOUT";
            this.materialButton2.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton2.UseAccentColor = false;
            this.materialButton2.UseVisualStyleBackColor = false;
            this.materialButton2.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // Tools
            // 
            this.Tools.AutoScroll = true;
            this.Tools.Controls.Add(this.BtnSystemBackup);
            this.Tools.Controls.Add(this.BtnDriverUpdate);
            this.Tools.Controls.Add(this.materialButton3);
            this.Tools.Controls.Add(this.btnSetPowerPlan);
            this.Tools.Controls.Add(this.btnDisableStartup);
            this.Tools.Controls.Add(this.btnDisableMouseEnhance);
            this.Tools.Controls.Add(this.btnUpdateSystem);
            this.Tools.ImageKey = "customer-support.png";
            this.Tools.Location = new System.Drawing.Point(4, 39);
            this.Tools.Name = "Tools";
            this.Tools.Padding = new System.Windows.Forms.Padding(3);
            this.Tools.Size = new System.Drawing.Size(874, 539);
            this.Tools.TabIndex = 2;
            this.Tools.Text = "Tools";
            this.Tools.UseVisualStyleBackColor = true;
            this.Tools.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // BtnSystemBackup
            // 
            this.BtnSystemBackup.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnSystemBackup.AutoSize = false;
            this.BtnSystemBackup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnSystemBackup.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnSystemBackup.Depth = 0;
            this.BtnSystemBackup.HighEmphasis = true;
            this.BtnSystemBackup.Icon = null;
            this.BtnSystemBackup.Location = new System.Drawing.Point(433, 294);
            this.BtnSystemBackup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnSystemBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnSystemBackup.Name = "BtnSystemBackup";
            this.BtnSystemBackup.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnSystemBackup.Size = new System.Drawing.Size(175, 36);
            this.BtnSystemBackup.TabIndex = 27;
            this.BtnSystemBackup.Text = "System Backup";
            this.BtnSystemBackup.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnSystemBackup.UseAccentColor = false;
            this.BtnSystemBackup.UseVisualStyleBackColor = true;
            this.BtnSystemBackup.Click += new System.EventHandler(this.BtnSystemBackup_Click);
            // 
            // BtnDriverUpdate
            // 
            this.BtnDriverUpdate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnDriverUpdate.AutoSize = false;
            this.BtnDriverUpdate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnDriverUpdate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.BtnDriverUpdate.Depth = 0;
            this.BtnDriverUpdate.HighEmphasis = true;
            this.BtnDriverUpdate.Icon = null;
            this.BtnDriverUpdate.Location = new System.Drawing.Point(264, 294);
            this.BtnDriverUpdate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BtnDriverUpdate.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnDriverUpdate.Name = "BtnDriverUpdate";
            this.BtnDriverUpdate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.BtnDriverUpdate.Size = new System.Drawing.Size(161, 36);
            this.BtnDriverUpdate.TabIndex = 28;
            this.BtnDriverUpdate.Text = "Driver Update";
            this.BtnDriverUpdate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.BtnDriverUpdate.UseAccentColor = false;
            this.BtnDriverUpdate.UseVisualStyleBackColor = true;
            this.BtnDriverUpdate.Click += new System.EventHandler(this.BtnDriverUpdate_Click);
            // 
            // materialButton3
            // 
            this.materialButton3.AutoSize = false;
            this.materialButton3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton3.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton3.Depth = 0;
            this.materialButton3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.materialButton3.HighEmphasis = true;
            this.materialButton3.Icon = null;
            this.materialButton3.Location = new System.Drawing.Point(3, 499);
            this.materialButton3.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton3.Name = "materialButton3";
            this.materialButton3.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton3.Size = new System.Drawing.Size(868, 37);
            this.materialButton3.TabIndex = 26;
            this.materialButton3.Text = "ABOUT";
            this.materialButton3.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton3.UseAccentColor = false;
            this.materialButton3.UseVisualStyleBackColor = false;
            this.materialButton3.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // Tweak
            // 
            this.Tweak.Controls.Add(this.materialButton4);
            this.Tweak.Controls.Add(this.btnOptimizeMemory);
            this.Tweak.Controls.Add(this.btnOptimizeAll);
            this.Tweak.Controls.Add(this.btnClearDNSCache);
            this.Tweak.ImageKey = "programming.png";
            this.Tweak.Location = new System.Drawing.Point(4, 39);
            this.Tweak.Name = "Tweak";
            this.Tweak.Padding = new System.Windows.Forms.Padding(3);
            this.Tweak.Size = new System.Drawing.Size(874, 539);
            this.Tweak.TabIndex = 0;
            this.Tweak.Text = "Tweak";
            this.Tweak.UseVisualStyleBackColor = true;
            this.Tweak.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // materialButton4
            // 
            this.materialButton4.AutoSize = false;
            this.materialButton4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton4.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton4.Depth = 0;
            this.materialButton4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.materialButton4.HighEmphasis = true;
            this.materialButton4.Icon = null;
            this.materialButton4.Location = new System.Drawing.Point(3, 499);
            this.materialButton4.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton4.Name = "materialButton4";
            this.materialButton4.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton4.Size = new System.Drawing.Size(868, 37);
            this.materialButton4.TabIndex = 26;
            this.materialButton4.Text = "ABOUT";
            this.materialButton4.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton4.UseAccentColor = false;
            this.materialButton4.UseVisualStyleBackColor = false;
            this.materialButton4.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.Tweak);
            this.materialTabControl1.Controls.Add(this.tabFrame);
            this.materialTabControl1.Controls.Add(this.Files);
            this.materialTabControl1.Controls.Add(this.Tools);
            this.materialTabControl1.Controls.Add(this.Network);
            this.materialTabControl1.Controls.Add(this.Reports);
            this.materialTabControl1.Controls.Add(this.Settings);
            this.materialTabControl1.Depth = 0;
            this.materialTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabControl1.ImageList = this.imageList1;
            this.materialTabControl1.Location = new System.Drawing.Point(3, 64);
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Multiline = true;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            this.materialTabControl1.Size = new System.Drawing.Size(882, 582);
            this.materialTabControl1.TabIndex = 21;
            this.materialTabControl1.SelectedIndexChanged += new System.EventHandler(this.materialTabControl1_SelectedIndexChanged);
            // 
            // tabFrame
            // 
            this.tabFrame.ImageKey = "fps.png";
            this.tabFrame.Location = new System.Drawing.Point(4, 39);
            this.tabFrame.Name = "tabFrame";
            this.tabFrame.Padding = new System.Windows.Forms.Padding(3);
            this.tabFrame.Size = new System.Drawing.Size(874, 539);
            this.tabFrame.TabIndex = 5;
            this.tabFrame.Text = "FPS Boost";
            this.tabFrame.UseVisualStyleBackColor = true;
            // 
            // Files
            // 
            this.Files.Controls.Add(this.materialButton5);
            this.Files.Controls.Add(this.progressBarCleanTemp);
            this.Files.Controls.Add(this.btnCleanRecycleBin);
            this.Files.Controls.Add(this.btnDefragDisk);
            this.Files.Controls.Add(this.btnCleanTemp);
            this.Files.Controls.Add(this.btnRunDiskCleanup);
            this.Files.ImageKey = "folder.png";
            this.Files.Location = new System.Drawing.Point(4, 39);
            this.Files.Name = "Files";
            this.Files.Padding = new System.Windows.Forms.Padding(3);
            this.Files.Size = new System.Drawing.Size(874, 539);
            this.Files.TabIndex = 6;
            this.Files.Text = "Files";
            this.Files.UseVisualStyleBackColor = true;
            // 
            // materialButton5
            // 
            this.materialButton5.AutoSize = false;
            this.materialButton5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton5.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton5.Depth = 0;
            this.materialButton5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.materialButton5.HighEmphasis = true;
            this.materialButton5.Icon = null;
            this.materialButton5.Location = new System.Drawing.Point(3, 474);
            this.materialButton5.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton5.Name = "materialButton5";
            this.materialButton5.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton5.Size = new System.Drawing.Size(868, 37);
            this.materialButton5.TabIndex = 27;
            this.materialButton5.Text = "ABOUT";
            this.materialButton5.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton5.UseAccentColor = false;
            this.materialButton5.UseVisualStyleBackColor = false;
            this.materialButton5.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // progressBarCleanTemp
            // 
            this.progressBarCleanTemp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBarCleanTemp.Location = new System.Drawing.Point(3, 511);
            this.progressBarCleanTemp.Name = "progressBarCleanTemp";
            this.progressBarCleanTemp.Size = new System.Drawing.Size(868, 25);
            this.progressBarCleanTemp.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(888, 649);
            this.Controls.Add(this.materialTabControl1);
            this.DrawerTabControl = this.materialTabControl1;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1162, 815);
            this.MinimumSize = new System.Drawing.Size(888, 649);
            this.Name = "Form1";
            this.Text = "TweakBit PC Booster";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Settings.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            this.materialCard1.PerformLayout();
            this.ChangeThemeMenu.ResumeLayout(false);
            this.Reports.ResumeLayout(false);
            this.Reports.PerformLayout();
            this.Network.ResumeLayout(false);
            this.Tools.ResumeLayout(false);
            this.Tweak.ResumeLayout(false);
            this.materialTabControl1.ResumeLayout(false);
            this.Files.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private ImageList imageList1;
        private ToolTip toolTip1;
        private TabPage Settings;
        private MaterialButton btnAbout;
        private MaterialCard materialCard1;
        private MaterialButton btnChangeLanguage;
        private TabPage Reports;
        private MaterialButton materialButton1;
        private MaterialButton btnBackupSysInfo;
        private MaterialButton btnShowSystemInfo;
        private MaterialButton btnCheckDiskSpace;
        private TabPage Network;
        private MaterialButton materialButton2;
        private MaterialButton btnShowNetworkInfo;
        private MaterialButton btnResetNetwork;
        private TabPage Tools;
        private MaterialButton materialButton3;
        private MaterialButton btnSetPowerPlan;
        private MaterialButton btnDisableStartup;
        private MaterialButton btnDisableMouseEnhance;
        private MaterialButton btnUpdateSystem;
        private TabPage Tweak;
        private MaterialButton materialButton4;
        private MaterialButton btnOptimizeMemory;
        private MaterialButton btnOptimizeAll;
        private MaterialButton btnClearDNSCache;
        private MaterialTabControl materialTabControl1;
        private MaterialSwitch BtnDarkMode;
        private MaterialButton BtnDiskSpaceReport;
        private MaterialButton BtnMemoryUsageReport;
        private MaterialButton BtnGenerateSystemReport;
        private MaterialButton BtnViewActiveConnections;
        private MaterialButton BtnDiagnoseConnection;
        private MaterialButton BtnPingTest;
        private MaterialButton BtnSystemBackup;
        private MaterialButton BtnDriverUpdate;
        private ContextMenuStrip ChangeThemeMenu;
        private ToolStripMenuItem DarkTheme;
        private ToolStripMenuItem LightTheme;
        private MaterialButton BtnCheckConnectionSpeed;
        // تعريف عناصر تبويب "FPS Boost"
        private System.Windows.Forms.TabPage tabFrame;
        private TabPage Files;
        private MaterialButton btnCleanRecycleBin;
        private MaterialButton btnDefragDisk;
        private MaterialButton btnCleanTemp;
        private MaterialButton btnRunDiskCleanup;
        private MaterialButton materialButton5;
        private ProgressBar progressBarCleanTemp;
    }
}