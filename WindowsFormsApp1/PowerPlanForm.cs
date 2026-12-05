using System;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace UltimatePCBooster
{
    public partial class PowerPlanForm : MaterialForm
    {
        // الخاصية التي تحمل نتيجة الاختيار
        public string SelectedPlan { get; private set; }

        public PowerPlanForm()
        {
            InitializeComponent();

            // إعداد مدير MaterialSkin للنموذج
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

        private void btnHighPerformance_Click(object sender, EventArgs e)
        {
            SelectedPlan = "High";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBalanced_Click(object sender, EventArgs e)
        {
            SelectedPlan = "Balanced";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
