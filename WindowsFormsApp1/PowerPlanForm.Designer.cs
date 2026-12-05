namespace UltimatePCBooster
{
    partial class PowerPlanForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private MaterialSkin.Controls.MaterialButton btnHighPerformance;
        private MaterialSkin.Controls.MaterialButton btnBalanced;

        /// <summary>
        /// Clean up any resources being used.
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
            this.btnHighPerformance = new MaterialSkin.Controls.MaterialButton();
            this.btnBalanced = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // btnHighPerformance
            // 
            this.btnHighPerformance.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHighPerformance.AutoSize = false;
            this.btnHighPerformance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnHighPerformance.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnHighPerformance.Depth = 0;
            this.btnHighPerformance.HighEmphasis = true;
            this.btnHighPerformance.Icon = null;
            this.btnHighPerformance.Location = new System.Drawing.Point(30, 80);
            this.btnHighPerformance.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnHighPerformance.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnHighPerformance.Name = "btnHighPerformance";
            this.btnHighPerformance.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnHighPerformance.Size = new System.Drawing.Size(200, 36);
            this.btnHighPerformance.TabIndex = 0;
            this.btnHighPerformance.Text = "High Performance";
            this.btnHighPerformance.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnHighPerformance.UseAccentColor = false;
            this.btnHighPerformance.UseVisualStyleBackColor = true;
            this.btnHighPerformance.Click += new System.EventHandler(this.btnHighPerformance_Click);
            // 
            // btnBalanced
            // 
            this.btnBalanced.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBalanced.AutoSize = false;
            this.btnBalanced.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBalanced.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBalanced.Depth = 0;
            this.btnBalanced.HighEmphasis = true;
            this.btnBalanced.Icon = null;
            this.btnBalanced.Location = new System.Drawing.Point(30, 130);
            this.btnBalanced.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnBalanced.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBalanced.Name = "btnBalanced";
            this.btnBalanced.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnBalanced.Size = new System.Drawing.Size(200, 36);
            this.btnBalanced.TabIndex = 1;
            this.btnBalanced.Text = "Balanced";
            this.btnBalanced.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBalanced.UseAccentColor = false;
            this.btnBalanced.UseVisualStyleBackColor = true;
            this.btnBalanced.Click += new System.EventHandler(this.btnBalanced_Click);
            // 
            // PowerPlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(261, 209);
            this.Controls.Add(this.btnBalanced);
            this.Controls.Add(this.btnHighPerformance);
            this.MaximumSize = new System.Drawing.Size(261, 209);
            this.MinimumSize = new System.Drawing.Size(261, 209);
            this.Name = "PowerPlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Power Plan";
            this.ResumeLayout(false);

        }

        #endregion
    }
}
