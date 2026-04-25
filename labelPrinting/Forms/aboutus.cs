using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace labelPrinting.Forms
{
    public partial class aboutus : Form
    {
        public aboutus()
        {
            InitializeComponent();
            BuildContent();
        }

        private void BuildContent()
        {
            this.Text = "About Design Label";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var title = new Label
            {
                Text = "Design Label",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var desc = new Label
            {
                Text = "Aplikasi untuk mendesain label, barcode/2D barcode, data source, dan template cetak.",
                AutoSize = false,
                Width = 360,
                Height = 60,
                Location = new Point(20, 60)
            };

            var versionLabel = new Label
            {
                Text = "Version: " + GetPublishedVersion(),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Location = new Point(20, 130)
            };

            var copyright = new Label
            {
                Text = "© " + DateTime.Now.Year + " - Label Printing Team",
                AutoSize = true,
                Location = new Point(20, 165)
            };

            var btnClose = new Button
            {
                Text = "Close",
                Width = 90,
                Height = 30,
                Location = new Point(290, 200),
                DialogResult = DialogResult.OK
            };

            this.Controls.Clear();
            this.Controls.Add(title);
            this.Controls.Add(desc);
            this.Controls.Add(versionLabel);
            this.Controls.Add(copyright);
            this.Controls.Add(btnClose);

            this.AcceptButton = btnClose;
        }

        private string GetPublishedVersion()
        {
            try
            {
                if (ApplicationDeployment.IsNetworkDeployed)
                {
                    return ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
                }
            }
            catch
            {
                // ignore and fallback
            }

            // Fallback kalau bukan ClickOnce publish
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }
    }
}
