using labelPrinting.Extensions;
using labelPrinting.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace labelPrinting.Forms
{
    public partial class NewLabels : Form
    {

        public LabelSettings Settings { get; private set; } = new LabelSettings();
        public NewLabels()
        {
            InitializeComponent();
            //InitializeComponents();
            //cbUnit.DataSource = Enum.GetValues(typeof(Extensions.RulerUnit));

            //LoadDefaults();

            //previewLabel.Paint += PreviewPanel_Paint;
            //RefreshPreview();
            cbUnit.DataSource = Enum.GetValues(typeof(RulerUnit));

            NUDWidth.ValueChanged += (s, e) => RefreshPreview();
            NUDHeight.ValueChanged += (s, e) => RefreshPreview();
            NUDLeft.ValueChanged += (s, e) => RefreshPreview();
            NUDRight.ValueChanged += (s, e) => RefreshPreview();
            NUDTOP.ValueChanged += (s, e) => RefreshPreview();
            NUDBottom.ValueChanged += (s, e) => RefreshPreview();
            cbUnit.SelectedIndexChanged += (s, e) => RefreshPreview();

            previewLabel.Paint += PreviewPanel_Paint;
            previewLabel.BackColor = Color.White;
            previewLabel.BorderStyle = BorderStyle.FixedSingle;
            btnOk.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
            LoadDefaults();
            RefreshPreview();
            btnOk.Click += btnOk_Click;
            btnCancel.Click += btnCancel_Click; 
            btnDefault.Click += btnDefault_Click;
        }
        private void LoadDefaults()
        {
            var defaults = LabelSettings.Default;
            NUDWidth.Value = defaults.Width;
            NUDHeight.Value = defaults.Height;
            NUDLeft.Value = defaults.MarginLeft;
            NUDRight.Value = defaults.MarginRight;
            NUDTOP.Value = defaults.MarginTop;
            NUDBottom.Value = defaults.MarginBottom;
            cbUnit.SelectedItem = defaults.Unit;
            RefreshPreview();
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            
            Settings = new LabelSettings
            {
                Width = NUDWidth.Value,
                Height = NUDHeight.Value,
                MarginLeft = NUDLeft.Value,
                MarginRight = NUDRight.Value,
                MarginTop = NUDTOP.Value,
                MarginBottom = NUDBottom.Value,
                Unit = (RulerUnit)(cbUnit.SelectedItem ?? RulerUnit.Millimeters)
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void InitializeComponents()
        {
            this.Text = "New Label Setup";
            this.Size = new Size(400, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int yPos = 20;
            int labelX = 20;
            int controlX = 150;
            int controlWidth = 200;

            // ---- Unit selector ----
            AddLabel("Unit:", labelX, yPos);
            cbUnit = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbUnit.DataSource = Enum.GetValues(typeof(RulerUnit));
            cbUnit.SelectedIndexChanged += cbUnit_SelectedIndexChanged;
            this.Controls.Add(cbUnit);
            yPos += 35;

            // ---- Dimensions group ----
            var dimensionsGroup = new GroupBox
            {
                Text = "Label Dimensions",
                Location = new Point(labelX, yPos),
                Size = new Size(340, 100)
            };
            int groupY = 25;

            AddLabel("Width:", 10, groupY, dimensionsGroup);
            NUDWidth = CreateNumericUpDown(130, groupY - 3, dimensionsGroup);
            groupY += 35;

            AddLabel("Height:", 10, groupY, dimensionsGroup);
            NUDHeight = CreateNumericUpDown(130, groupY - 3, dimensionsGroup);

            this.Controls.Add(dimensionsGroup);
            yPos += 115;

            // ---- Margins group ----
            var marginsGroup = new GroupBox
            {
                Text = "Margins",
                Location = new Point(labelX, yPos),
                Size = new Size(340, 170)
            };
            groupY = 25;

            AddLabel("Top:", 10, groupY, marginsGroup);
            NUDTOP = CreateNumericUpDown(130, groupY - 3, marginsGroup);
            groupY += 35;

            AddLabel("Bottom:", 10, groupY, marginsGroup);
            NUDBottom = CreateNumericUpDown(130, groupY - 3, marginsGroup);
            groupY += 35;

            AddLabel("Left:", 10, groupY, marginsGroup);
            NUDLeft = CreateNumericUpDown(130, groupY - 3, marginsGroup);
            groupY += 35;

            AddLabel("Right:", 10, groupY, marginsGroup);
            NUDRight = CreateNumericUpDown(130, groupY - 3, marginsGroup);

            this.Controls.Add(marginsGroup);
            yPos += 185;

            // ---- Buttons ----
            btnDefault = new Button
            {
                Text = "Default",
                Location = new Point(20, yPos),
                Size = new Size(80, 30)
            };
            btnDefault.Click += btnDefault_Click;

            btnOk = new Button
            {
                Text = "OK",
                Location = new Point(190, yPos),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnOk.Click += btnOk_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(280, yPos),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(btnDefault);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;

            // ---- Preview ----
            NUDWidth.ValueChanged += (s, e) => RefreshPreview();
            NUDHeight.ValueChanged += (s, e) => RefreshPreview();
            NUDLeft.ValueChanged += (s, e) => RefreshPreview();
            NUDRight.ValueChanged += (s, e) => RefreshPreview();
            NUDTOP.ValueChanged += (s, e) => RefreshPreview();
            NUDBottom.ValueChanged += (s, e) => RefreshPreview();
            cbUnit.SelectedIndexChanged += (s, e) => RefreshPreview();
        }

        private LabelSettings BuildPreviewSettings()
        {
            return new LabelSettings
            {
                Width = NUDWidth.Value,
                Height = NUDHeight.Value,
                MarginLeft = NUDLeft.Value,
                MarginRight = NUDRight.Value,
                MarginTop = NUDTOP.Value,
                MarginBottom = NUDBottom.Value,
                Unit = (RulerUnit)(cbUnit.SelectedItem ?? RulerUnit.Millimeters)
            };
        }

        // Controls with preview
        private void RefreshPreview()
        {
            if (previewLabel == null || lblPreviewInfo == null) return;

            var s = BuildPreviewSettings();
            lblPreviewInfo.Text = string.Format(
                "Size: {0:0.##} x {1:0.##} {2}  ({3} x {4} px)",
                s.Width, s.Height, s.Unit, s.GetWidthInPixels(), s.GetHeightInPixels());

            previewLabel.Invalidate();
        }

        private decimal ConvertToMm(decimal value, RulerUnit unit)
        {
            switch (unit)
            {
                case RulerUnit.Millimeters: return value;
                case RulerUnit.Centimeters: return value * 10m;
                case RulerUnit.Inches: return value * 25.4m;
                case RulerUnit.Pixels: return value * 25.4m / 96m; // 96 DPI
                default: return value;
            }
        }

        //private void PreviewPanel_Paint(object sender, PaintEventArgs e)
        //{
        //    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        //    e.Graphics.Clear(Color.White);

        //    var unit = (RulerUnit)(cbUnit.SelectedItem ?? RulerUnit.Millimeters);

        //    decimal wMm = ConvertToMm(NUDWidth.Value, unit);
        //    decimal hMm = ConvertToMm(NUDHeight.Value, unit);
        //    decimal lMm = ConvertToMm(NUDLeft.Value, unit);
        //    decimal rMm = ConvertToMm(NUDRight.Value, unit);
        //    decimal tMm = ConvertToMm(NUDTOP.Value, unit);
        //    decimal bMm = ConvertToMm(NUDBottom.Value, unit);

        //    float pad = 8f;
        //    float areaW = previewLabel.ClientSize.Width - (pad * 2);
        //    float areaH = previewLabel.ClientSize.Height - (pad * 2);

        //    if (wMm <= 0 || hMm <= 0) return;

        //    float scale = Math.Min(areaW / (float)wMm, areaH / (float)hMm);

        //    float rectW = (float)wMm * scale;
        //    float rectH = (float)hMm * scale;
        //    float x = (previewLabel.ClientSize.Width - rectW) / 2f;
        //    float y = (previewLabel.ClientSize.Height - rectH) / 2f;

        //    var labelRect = new RectangleF(x, y, rectW, rectH);

        //    using (var fill = new SolidBrush(Color.FromArgb(245, 245, 245)))
        //    using (var border = new Pen(Color.Black, 1))
        //    using (var marginPen = new Pen(Color.DodgerBlue, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
        //    {
        //        e.Graphics.FillRectangle(fill, labelRect);
        //        e.Graphics.DrawRectangle(border, labelRect.X, labelRect.Y, labelRect.Width, labelRect.Height);

        //        float ml = (float)lMm * scale;
        //        float mr = (float)rMm * scale;
        //        float mt = (float)tMm * scale;
        //        float mb = (float)bMm * scale;

        //        var inner = RectangleF.FromLTRB(
        //            labelRect.Left + ml,
        //            labelRect.Top + mt,
        //            labelRect.Right - mr,
        //            labelRect.Bottom - mb);

        //        if (inner.Width > 1 && inner.Height > 1)
        //            e.Graphics.DrawRectangle(marginPen, inner.X, inner.Y, inner.Width, inner.Height);
        //    }
        //}
        // Controls
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            LoadDefaults();
        }

        #region EVENT
        private NumericUpDown CreateNumericUpDown(int x, int y, Control parent = null)
        {
            var nud = new NumericUpDown
            {
                Location = new Point(x, y),
                Width = 190,
                Minimum = 0,
                Maximum = 1000,
                DecimalPlaces = 1,
                Increment = 1
            };
            (parent ?? this).Controls.Add(nud);
            return nud;
        }
        private void AddLabel(string text, int x, int y, Control parent = null)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            (parent ?? this).Controls.Add(label);
        }

        #endregion EVENT

        private void cbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        #region tickness 
        private decimal GetPreviewMajorStep(RulerUnit unit)
        {
            switch (unit)
            {
                case RulerUnit.Millimeters: return 10m; // 10 mm
                case RulerUnit.Centimeters: return 1m;  // 1 cm
                case RulerUnit.Inches: return 0.5m; // 1/2 inch
                case RulerUnit.Pixels: return 50m; // 50 px
                default: return 10m;
            }
        }
        private void PreviewPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.Clear(Color.White);

            var unit = (RulerUnit)(cbUnit.SelectedItem ?? RulerUnit.Millimeters);

            decimal wMm = ConvertToMm(NUDWidth.Value, unit);
            decimal hMm = ConvertToMm(NUDHeight.Value, unit);
            decimal lMm = ConvertToMm(NUDLeft.Value, unit);
            decimal rMm = ConvertToMm(NUDRight.Value, unit);
            decimal tMm = ConvertToMm(NUDTOP.Value, unit);
            decimal bMm = ConvertToMm(NUDBottom.Value, unit);

            // NEW: ruler thickness area
            const float rulerThickness = 18f;
            float pad = 8f;

            float areaW = previewLabel.ClientSize.Width - (pad * 2) - rulerThickness;
            float areaH = previewLabel.ClientSize.Height - (pad * 2) - rulerThickness;

            if (wMm <= 0 || hMm <= 0 || areaW <= 0 || areaH <= 0) return;

            float scale = Math.Min(areaW / (float)wMm, areaH / (float)hMm);

            float rectW = (float)wMm * scale;
            float rectH = (float)hMm * scale;
            float x = pad + rulerThickness + (areaW - rectW) / 2f;
            float y = pad + rulerThickness + (areaH - rectH) / 2f;

            var labelRect = new RectangleF(x, y, rectW, rectH);

            using (var fill = new SolidBrush(Color.FromArgb(245, 245, 245)))
            using (var border = new Pen(Color.Black, 1))
            using (var marginPen = new Pen(Color.DodgerBlue, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            using (var rulerBg = new SolidBrush(Color.FromArgb(238, 238, 238)))
            using (var tickPen = new Pen(Color.Black, 1))
            using (var tickFont = new Font("Segoe UI", 6f))
            {
                // Draw ruler bands (top + left)
                e.Graphics.FillRectangle(rulerBg, labelRect.Left, labelRect.Top - rulerThickness, labelRect.Width, rulerThickness);
                e.Graphics.FillRectangle(rulerBg, labelRect.Left - rulerThickness, labelRect.Top, rulerThickness, labelRect.Height);

                // Draw label body
                e.Graphics.FillRectangle(fill, labelRect);
                e.Graphics.DrawRectangle(border, labelRect.X, labelRect.Y, labelRect.Width, labelRect.Height);

                // Draw margins
                float ml = (float)lMm * scale;
                float mr = (float)rMm * scale;
                float mt = (float)tMm * scale;
                float mb = (float)bMm * scale;

                var inner = RectangleF.FromLTRB(
                    labelRect.Left + ml,
                    labelRect.Top + mt,
                    labelRect.Right - mr,
                    labelRect.Bottom - mb);

                if (inner.Width > 1 && inner.Height > 1)
                    e.Graphics.DrawRectangle(marginPen, inner.X, inner.Y, inner.Width, inner.Height);

                // Draw ticks
                decimal majorStep = GetPreviewMajorStep(unit);
                float stepPx = (float)ConvertToMm(majorStep, unit) * scale;

                if (stepPx > 6f)
                {
                    // horizontal ruler ticks
                    int idx = 0;
                    for (float px = labelRect.Left; px <= labelRect.Right + 0.1f; px += stepPx, idx++)
                    {
                        e.Graphics.DrawLine(tickPen, px, labelRect.Top - 5f, px, labelRect.Top - 1f);
                        e.Graphics.DrawString((idx * majorStep).ToString("0.#"), tickFont, Brushes.Black, px + 1f, labelRect.Top - rulerThickness + 2f);
                    }

                    // vertical ruler ticks
                    idx = 0;
                    for (float py = labelRect.Top; py <= labelRect.Bottom + 0.1f; py += stepPx, idx++)
                    {
                        e.Graphics.DrawLine(tickPen, labelRect.Left - 5f, py, labelRect.Left - 1f, py);
                        e.Graphics.DrawString((idx * majorStep).ToString("0.#"), tickFont, Brushes.Black, labelRect.Left - rulerThickness + 1f, py + 1f);
                    }
                }
            }
        }
        #endregion tickness
    }
}
