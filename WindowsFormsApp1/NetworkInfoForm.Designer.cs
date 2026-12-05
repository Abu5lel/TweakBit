using MaterialSkin.Controls;

namespace UltimatePCBooster
{
    public partial class NetworkInfoForm : MaterialSkin.Controls.MaterialForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNetworkInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtNetworkInfo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtNetworkInfo
            // 
            this.txtNetworkInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNetworkInfo.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtNetworkInfo.Location = new System.Drawing.Point(3, 64);
            this.txtNetworkInfo.Multiline = true;
            this.txtNetworkInfo.Name = "txtNetworkInfo";
            this.txtNetworkInfo.ReadOnly = true;
            this.txtNetworkInfo.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtNetworkInfo.Size = new System.Drawing.Size(593, 522);
            this.txtNetworkInfo.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(599, 589);
            this.Controls.Add(this.txtNetworkInfo);
            this.Name = "Form1";
            this.Text = "Network Information";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
