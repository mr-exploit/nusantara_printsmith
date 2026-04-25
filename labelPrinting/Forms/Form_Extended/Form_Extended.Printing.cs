using labelPrinting.Model;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace labelPrinting
{
    /// <summary>
    /// Bertanggung jawab atas:
    /// - Load printers
    /// - Printer settings dialog
    /// - Print preview / Print
    /// - ZPL export
    /// - Network printer (SendToNetworkPrinter)
    /// </summary>
    public partial class Form_Extended
    {
        // ── Load printers ─────────────────────────────────────────────────────
        private void LoadPrinters()
        {
            try
            {
                var doc = new PrintDocument();
                printerName = doc.PrinterSettings.PrinterName;
                if (!string.IsNullOrEmpty(printerName)) return;

                foreach (string p in PrinterSettings.InstalledPrinters)
                { printerName = p; break; }
            }
            catch { printerName = ""; }
        }

        // ── Printer settings ──────────────────────────────────────────────────
        private void ShowPrinterSettings()
        {
            using (var form = new Form
            {
                Text = "Printer Settings", Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false
            })
            {
                // --- Printer list ---
                form.Controls.Add(new Label { Text = "Select Printer:", Location = new Point(20, 20), AutoSize = true });
                var cmbPrinter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(20, 45), Width = 340 };

                string defaultPrinter = "";
                try { defaultPrinter = new PrintDocument().PrinterSettings.PrinterName; } catch { }

                int selectedIndex = -1, idx = 0;
                foreach (string p in PrinterSettings.InstalledPrinters)
                {
                    string display = p == defaultPrinter ? p + " (Default)" : p;
                    cmbPrinter.Items.Add(display);
                    if (p == printerName || (string.IsNullOrEmpty(printerName) && p == defaultPrinter))
                        selectedIndex = idx;
                    idx++;
                }
                cmbPrinter.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (cmbPrinter.Items.Count > 0 ? 0 : -1);
                form.Controls.Add(cmbPrinter);

                // --- Width / Height ---
                form.Controls.Add(new Label { Text = "Label Width (mm):",  Location = new Point(20, 90),  AutoSize = true });
                var txtWidth  = new TextBox { Text = ((int)(labelWidth  / 96.0 * 25.4)).ToString(), Location = new Point(160, 87),  Width = 100 };
                form.Controls.Add(txtWidth);

                form.Controls.Add(new Label { Text = "Label Height (mm):", Location = new Point(20, 125), AutoSize = true });
                var txtHeight = new TextBox { Text = ((int)(labelHeight / 96.0 * 25.4)).ToString(), Location = new Point(160, 122), Width = 100 };
                form.Controls.Add(txtHeight);

                // --- DPI ---
                form.Controls.Add(new Label { Text = "Printer DPI:", Location = new Point(20, 160), AutoSize = true });
                var cmbDPI = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(160, 157), Width = 100 };
                cmbDPI.Items.AddRange(new object[] { "203", "300", "600" });
                cmbDPI.SelectedIndex = 0;
                form.Controls.Add(cmbDPI);

                // --- Buttons ---
                var btnOK     = new Button { Text = "OK",     DialogResult = DialogResult.OK,     Location = new Point(190, 210), Width = 80 };
                var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel,  Location = new Point(280, 210), Width = 80 };
                form.Controls.Add(btnOK); form.Controls.Add(btnCancel);
                form.AcceptButton = btnOK; form.CancelButton = btnCancel;

                if (form.ShowDialog() != DialogResult.OK) return;

                printerName = cmbPrinter.SelectedItem?.ToString()?.Replace(" (Default)", "").Trim() ?? "";
                if (int.TryParse(txtWidth.Text,  out int w) && w > 0) labelWidth  = (int)(w * 96.0 / 25.4);
                if (int.TryParse(txtHeight.Text, out int h) && h > 0) labelHeight = (int)(h * 96.0 / 25.4);
                designCanvas.Size = new Size(labelWidth, labelHeight);
                designCanvas.Invalidate();
            }
        }

        // ── Print preview ─────────────────────────────────────────────────────
        private void ShowPrintPreview()
        {
            try
            {
                new PrintPreviewDialog
                {
                    Document = CreatePrintDocument(),
                    Width = 800, Height = 600,
                    StartPosition = FormStartPosition.CenterParent
                }.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing print preview:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Print ─────────────────────────────────────────────────────────────
        private void PrintLabel()
        {
            var pd  = CreatePrintDocument();
            var dlg = new PrintDialog { Document = pd };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                pd.Print();
                MessageBox.Show("Label printed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PrintDocument CreatePrintDocument()
        {
            var pd = new PrintDocument();

            if (!string.IsNullOrEmpty(printerName))
                pd.PrinterSettings.PrinterName = printerName;

            pd.DefaultPageSettings.Margins  = new Margins(0, 0, 0, 0);
            pd.DefaultPageSettings.PaperSize = new PaperSize("Label",
                (int)(labelWidth  * 100.0 / 96.0),
                (int)(labelHeight * 100.0 / 96.0));

            pd.PrintPage += (sender, e) =>
            {
                if (e.Graphics == null) return;
                e.Graphics.SmoothingMode     = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                foreach (var el in elements) el.Draw(e.Graphics);
            };

            return pd;
        }

        // ── ZPL export ────────────────────────────────────────────────────────
        private void ExportToZPL()
        {
            var sfd = new SaveFileDialog
            {
                Filter = "ZPL Files (*.zpl)|*.zpl|Text Files (*.txt)|*.txt",
                Title  = "Export to ZPL", DefaultExt = "zpl"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(sfd.FileName, GenerateZPL());
                MessageBox.Show("ZPL exported successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting ZPL: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateZPL()
        {
            const double DpiRatio = 203.0 / 96.0;
            var sb = new StringBuilder();
            sb.AppendLine("^XA");

            foreach (var el in elements)
            {
                int x = (int)(el.X * DpiRatio);
                int y = (int)(el.Y * DpiRatio);
                int w = (int)(el.Width  * DpiRatio);
                int h = (int)(el.Height * DpiRatio);

                switch (el)
                {
                    case TextElement te:
                        int fs = (int)(te.FontSize * DpiRatio);
                        sb.AppendLine($"^FO{x},{y}^A0N,{fs},{fs}^FD{te.Text}^FS");
                        break;

                    case AdvancedBarcodeElement ae:
                        sb.AppendLine($"^FO{x},{y}");
                        if (ae.BarcodeFormat == ZXing.BarcodeFormat.QR_CODE)
                            sb.AppendLine($"^BQN,2,4^FDQA,{ae.Data}^FS");
                        else
                            sb.AppendLine($"^BCN,{h},N,N,N^FD{ae.Data}^FS");
                        break;

                    case BarcodeElement be:
                        sb.AppendLine($"^FO{x},{y}");
                        switch (be.BarcodeType)
                        {
                            case "CODE128": sb.AppendLine($"^BCN,{h},N,N,N"); break;
                            case "CODE39":  sb.AppendLine($"^B3N,N,{h},N,N"); break;
                            case "EAN13":   sb.AppendLine($"^BEN,{h},N,N");   break;
                            case "QR":      sb.AppendLine("^BQN,2,4");        break;
                        }
                        sb.AppendLine($"^FD{be.Data}^FS");
                        break;

                    case DatabaseFieldElement de:
                        int dfs = (int)(de.FontSize * DpiRatio);
                        string val = string.IsNullOrEmpty(de.DisplayValue) ? de.PlaceholderText : de.DisplayValue;
                        sb.AppendLine($"^FO{x},{y}^A0N,{dfs},{dfs}^FD{val}^FS");
                        break;

                    case LineElement le:
                        sb.AppendLine($"^FO{x},{y}^GB{w},{h},{le.LineWidth}^FS");
                        break;

                    case RectangleElement re:
                        int thick = re.IsFilled ? h : re.LineWidth;
                        sb.AppendLine($"^FO{x},{y}^GB{w},{h},{thick}^FS");
                        break;

                    case CircleElement ce:
                        sb.AppendLine($"^FO{x},{y}^GC{w},{ce.LineWidth}^FS");
                        break;
                }
            }

            sb.AppendLine("^XZ");
            return sb.ToString();
        }

        // ── Network printing ──────────────────────────────────────────────────
        private void SendToNetworkPrinter()
        {
            using (var form = new Form
            {
                Text = "Network Printer Settings", Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false
            })
            {
                form.Controls.Add(new Label { Text = "Printer IP Address:", Location = new Point(20, 20), AutoSize = true });
                var txtIP = new TextBox { Location = new Point(160, 17), Width = 200, Text = "192.168.1.100" };
                form.Controls.Add(txtIP);

                form.Controls.Add(new Label { Text = "Port:", Location = new Point(20, 55), AutoSize = true });
                var txtPort = new NumericUpDown { Location = new Point(160, 52), Width = 100, Minimum = 1, Maximum = 65535, Value = 9100 };
                form.Controls.Add(txtPort);

                var btnTest = new Button { Text = "Test Connection", Location = new Point(160, 90), Width = 130 };
                btnTest.Click += async (s, e) =>
                {
                    btnTest.Enabled = false; btnTest.Text = "Testing...";
                    try
                    {
                        var printer = new NetworkPrinter(txtIP.Text, (int)txtPort.Value);
                        var status  = await printer.GetPrinterStatusAsync();
                        MessageBox.Show($"Connection successful!\n\nStatus: {status}", "Test Result");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Connection failed!\n\nError: {ex.Message}", "Test Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally { btnTest.Enabled = true; btnTest.Text = "Test Connection"; }
                };
                form.Controls.Add(btnTest);

                var btnPrint  = new Button { Text = "Print",  DialogResult = DialogResult.OK,     Location = new Point(200, 175), Width = 80 };
                var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel,  Location = new Point(290, 175), Width = 80 };
                form.Controls.Add(btnPrint); form.Controls.Add(btnCancel);
                form.AcceptButton = btnPrint; form.CancelButton = btnCancel;

                if (form.ShowDialog() != DialogResult.OK) return;

                if (string.IsNullOrWhiteSpace(txtIP.Text))
                {
                    MessageBox.Show("Please enter a valid IP address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    var printer = new NetworkPrinter(txtIP.Text, (int)txtPort.Value);
                    if (printer.SendZPL(GenerateZPL()))
                        MessageBox.Show("Label sent to printer successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Failed to send label to printer.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending to printer:\n\n{ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
