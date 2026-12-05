using System.Windows.Forms;
using MaterialSkin.Controls;

namespace UltimatePCBooster
{
    public partial class NetworkInfoForm : MaterialSkin.Controls.MaterialForm
    {
        private TextBox txtOutput;

        public NetworkInfoForm(string info)
        {
            this.Text = "Network Info";
            this.Width = 700;
            this.Height = 500;

            txtOutput = new TextBox();
            txtOutput.Multiline = true;
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.ReadOnly = true;
            txtOutput.Text = info;

            this.Controls.Add(txtOutput);
        }
    }
}
