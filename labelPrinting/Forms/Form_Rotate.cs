using System;
using System.Globalization;
using System.Windows.Forms;

namespace labelPrinting.Forms
{
    public partial class Form_Rotate : UserControl
    {
        public event Action<float> RotateSaved;

        public Form_Rotate()
        {
            InitializeComponent();
            InitializeRotateOptions();
        }

        private void InitializeRotateOptions()
        {
            cbDegree.Items.Clear();
            cbDegree.Items.AddRange(new object[] { "30", "60", "90", "180", "270", "360" });
            cbDegree.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDegree.SelectedIndex = 2; // default 90
        }

        private void btnSaveRotate_Click(object sender, EventArgs e)
        {
            if (cbDegree.SelectedItem == null)
            {
                MessageBox.Show("Pilih degree terlebih dahulu.", "Rotate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            float degree;
            if (!float.TryParse(cbDegree.SelectedItem.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out degree))
            {
                MessageBox.Show("Nilai degree tidak valid.", "Rotate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RotateSaved?.Invoke(degree);
            CloseHost(DialogResult.OK);
        }

        private void btnCancelRotate_Click(object sender, EventArgs e)
        {
            CloseHost(DialogResult.Cancel);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            CloseHost(DialogResult.Cancel);
        }

        private void CloseHost(DialogResult result)
        {
            var host = this.FindForm();
            if (host != null)
            {
                host.DialogResult = result;
                host.Close();
            }
            else
            {
                this.Dispose();
            }
        }
    }
}
