using labelPrinting.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace labelPrinting
{
    /// <summary>
    /// Bertanggung jawab atas panel Properties di kanan:
    /// - SelectElement → UpdatePropertiesPanel
    /// - Helper: AddPropertyLabel / TextBox / CheckBox / ComboBox
    /// </summary>
    public partial class Form_Extended
    {
        private const int LVM_SCROLL = 0x1014;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        // ── Selection ─────────────────────────────────────────────────────────
        private void SelectElement(LabelElement element)
        {
            //selectedElement = element;
            //selectedElements.Clear();
            //if (element != null) selectedElements.Add(element);

            //UpdatePropertiesPanel();
            //designCanvas.Invalidate();
            bool sameSingle =
         selectedElement == element &&
         ((element == null && selectedElements.Count == 0) ||
          (element != null && selectedElements.Count == 1 && selectedElements[0] == element));

            if (sameSingle) return;

            selectedElement = element;
            selectedElements.Clear();
            if (element != null) selectedElements.Add(element);

            // Hindari rebuild panel saat drag/marquee aktif
            if (!isDragging && !isResizing && !isMarqueeSelecting)
                UpdatePropertiesPanel();

            designCanvas.Invalidate();
        }

        private void SetSelection(List<LabelElement> selection)
        {
            //selectedElements = selection ?? new List<LabelElement>();
            //selectedElement = selectedElements.Count == 1 ? selectedElements[0] : null;

            ////UpdatePropertiesPanel();
            //designCanvas.Invalidate();

            var incoming = selection ?? new List<LabelElement>();

            bool changed = selectedElements.Count != incoming.Count;
            if (!changed)
            {
                for (int i = 0; i < incoming.Count; i++)
                {
                    if (!ReferenceEquals(selectedElements[i], incoming[i]))
                    {
                        changed = true;
                        break;
                    }
                }
            }

            if (!changed) return;

            selectedElements = new List<LabelElement>(incoming);
            selectedElement = selectedElements.Count == 1 ? selectedElements[0] : null;

            // Hindari rebuild panel saat drag/marquee aktif
            if (!isDragging && !isResizing && !isMarqueeSelecting)
                UpdatePropertiesPanel();

            designCanvas.Invalidate();
        }

        // ── Panel rebuild ─────────────────────────────────────────────────────
        private void UpdatePropertiesPanel()
        {
            properties.SuspendLayout();
            try
            {
                properties.Controls.Clear();

                properties.Controls.Add(new Label
                {
                    Text = "Properties",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Dock = DockStyle.Top,
                    Height = 30,
                    TextAlign = ContentAlignment.MiddleLeft
                });

                int y = 40;
                BuildDataSourceSection(ref y);

                if (selectedElement == null)
                {
                    properties.Controls.Add(new Label
                    {
                        Text = "No element selected",
                        Location = new Point(10, y + 5),
                        AutoSize = true,
                        ForeColor = Color.Gray
                    });
                    return;
                }

                y += 20;
                BuildPositionSizeSection(ref y);
                BuildElementSpecificSection(ref y);
                BuildDeleteButton(ref y);
            }
            finally
            {
                properties.ResumeLayout(true);
            }
        }

        // ── Sections ──────────────────────────────────────────────────────────
        private void BuildPositionSizeSection(ref int y)
        {
            AddPropertyLabel("Position & Size", ref y);

            AddPropertyTextBox("X:",      selectedElement.X.ToString(),      ref y, v => { if (int.TryParse(v, out int n)) { selectedElement.X = n; designCanvas.Invalidate(); } });
            AddPropertyTextBox("Y:",      selectedElement.Y.ToString(),      ref y, v => { if (int.TryParse(v, out int n)) { selectedElement.Y = n; designCanvas.Invalidate(); } });
            AddPropertyTextBox("Width:",  selectedElement.Width.ToString(),  ref y, v => { if (int.TryParse(v, out int n) && n > 0) { selectedElement.Width = n; designCanvas.Invalidate(); } });
            AddPropertyTextBox("Height:", selectedElement.Height.ToString(), ref y, v => { if (int.TryParse(v, out int n) && n > 0) { selectedElement.Height = n; designCanvas.Invalidate(); } });
        }
        private void AddPropertyColorPicker(string label, Color value, ref int y, Action<Color> onChange)
        {
            properties.Controls.Add(new Label { Text = label, Location = new Point(10, y), Width = 80 });

            

            var preview = new Panel
            {
                Location = new Point(95, y - 2),
                Size = new Size(20, 20),
                BackColor = value,
                BorderStyle = BorderStyle.FixedSingle
            };
            var btn = new Button
            {
                Location = new  Point(130, y - 1),
                Width = 60,
                Height = 23,
                FlatStyle = FlatStyle.Flat,
                Text = "Select"
            };
            //var rgbLabel = new Label
            //{
            //    Location = new Point(95, y + 22),
            //    Width = 140,
            //    Font = new Font("Segoe UI", 7f),
            //    Text = $"RGB: {value.R},{value.G},{value.B}"
            //};

            void UpdatePreview(Color color)
            {
                preview.BackColor = color;
                //rgbLabel.Text = $"RGB: {color.R},{color.G},{color.B}";
            }

            btn.Click += (s, e) =>
            {
                using (var dialog = new ColorDialog { Color = preview.BackColor, FullOpen = true })
                {
                    if (dialog.ShowDialog() != DialogResult.OK) return;
                    UpdatePreview(dialog.Color);
                    onChange(dialog.Color);
                }
            };

            properties.Controls.Add(btn);
            properties.Controls.Add(preview);
            //properties.Controls.Add(rgbLabel);
            y += 50;
        }
        private void BuildElementSpecificSection(ref int y)
        {
            switch (selectedElement)
            {
                case TextElement te:
                    AddPropertyLabel("Text Properties", ref y);
                    AddPropertyTextBox("Text:", te.Text, ref y, v => { te.Text = v; designCanvas.Invalidate(); });
                    AddPropertyTextBox("Font Size:", te.FontSize.ToString(), ref y, v =>
                    {
                        if (float.TryParse(v, out float f) && f > 0) { te.FontSize = f; designCanvas.Invalidate(); }
                    });
                    AddPropertyCheckBox("Bold", te.FontBold, ref y, v => { te.FontBold = v; designCanvas.Invalidate(); });
                    AddPropertyCheckBox("Italic", te.FontItalic, ref y, v => { te.FontItalic = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Color:", te.TextColor, ref y, v => { te.TextColor = v; designCanvas.Invalidate(); });

                    AddDataSourceBindingCombo("Data Field:", te.BoundFieldName, ref y, field =>
                    {
                        te.BoundFieldName = field;
                        ApplyDataSourcesToElements();
                        designCanvas.Invalidate();
                    });
                    break;

                case LineElement le:
                    AddPropertyLabel("Line Properties", ref y);
                    AddPropertyColorPicker("Line Color:", le.LineColor, ref y, v => { le.LineColor = v; designCanvas.Invalidate(); });
                    break;

                case RectangleElement re:
                    AddPropertyLabel("Rectangle Properties", ref y);
                    AddPropertyCheckBox("Fill", re.IsFilled, ref y, v => { re.IsFilled = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Line Color:", re.LineColor, ref y, v => { re.LineColor = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Fill Color:", re.FillColor, ref y, v => { re.FillColor = v; designCanvas.Invalidate(); });
                    break;

                case RoundedRectangleElement rre:
                    AddPropertyLabel("Rounded Rectangle Properties", ref y);
                    AddPropertyCheckBox("Fill", rre.IsFilled, ref y, v => { rre.IsFilled = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Line Color:", rre.LineColor, ref y, v => { rre.LineColor = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Fill Color:", rre.FillColor, ref y, v => { rre.FillColor = v; designCanvas.Invalidate(); });
                    break;

                case CircleElement ce:
                    AddPropertyLabel("Circle Properties", ref y);
                    AddPropertyCheckBox("Fill", ce.IsFilled, ref y, v => { ce.IsFilled = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Line Color:", ce.LineColor, ref y, v => { ce.LineColor = v; designCanvas.Invalidate(); });
                    AddPropertyColorPicker("Fill Color:", ce.FillColor, ref y, v => { ce.FillColor = v; designCanvas.Invalidate(); });
                    break;

                case BarcodeElement be:
                    AddPropertyLabel("Barcode Properties", ref y);
                    AddPropertyTextBox("Data:", be.Data, ref y, v => { be.Data = v; designCanvas.Invalidate(); });
                    AddPropertyComboBox("Type:", new[] { "CODE128", "CODE39", "EAN13", "QR" }, be.BarcodeType, ref y,
                        v => { be.BarcodeType = v; designCanvas.Invalidate(); });

                    AddDataSourceBindingCombo("Data Field:", be.BoundFieldName, ref y, field =>
                    {
                        be.BoundFieldName = field;
                        ApplyDataSourcesToElements();
                        designCanvas.Invalidate();
                    });
                    break;

                case AdvancedBarcodeElement ae:
                    AddPropertyLabel("2D/Advanced Barcode", ref y);
                    AddPropertyTextBox("Data:", ae.Data, ref y, v =>
                    {
                        ae.Data = v;
                        ae.RefreshBarcode();
                        designCanvas.Invalidate();
                    });
                    AddPropertyCheckBox("Show Text", ae.ShowText, ref y, v =>
                    {
                        ae.ShowText = v;
                        ae.RefreshBarcode();
                        designCanvas.Invalidate();
                    });

                    AddDataSourceBindingCombo("Data Field:", ae.BoundFieldName, ref y, field =>
                    {
                        ae.BoundFieldName = field;
                        ApplyDataSourcesToElements();
                        ae.RefreshBarcode();
                        designCanvas.Invalidate();
                    });
                    break;

                case DatabaseFieldElement de:
                    AddPropertyLabel("Database Field Properties", ref y);
                    AddPropertyTextBox("Field Name:", de.FieldName, ref y, v => { de.FieldName = v; designCanvas.Invalidate(); });
                    AddPropertyTextBox("Font Size:", de.FontSize.ToString(), ref y, v =>
                    {
                        if (float.TryParse(v, out float f) && f > 0) { de.FontSize = f; designCanvas.Invalidate(); }
                    });
                    AddPropertyCheckBox("Bold", de.FontBold, ref y, v => { de.FontBold = v; designCanvas.Invalidate(); });
                    AddPropertyCheckBox("Italic", de.FontItalic, ref y, v => { de.FontItalic = v; designCanvas.Invalidate(); });
                    break;
            }
        }

        private void BuildDataSourceSection(ref int y)
        {
            AddPropertyLabel("Form Data Sources", ref y);

            var btnManage = new Button
            {
                Text = "Manage Fields...",
                Location = new Point(10, y),
                Width = 220,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                Height = 28
            };
            btnManage.Click += (s, e) =>
            {
                ShowDataSourceManagerDialog();
                ApplyDataSourcesToElements();
                UpdatePropertiesPanel();
                designCanvas.Invalidate();
            };
            properties.Controls.Add(btnManage);
            y += 35;

            var lvDs = new ListView
            {
                Location = new Point(10, y),
                Size = new Size(220, 180),
                View = System.Windows.Forms.View.Details,
                FullRowSelect = true,
                GridLines = true,
                Scrollable = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable
            };
            lvDs.Columns.Add("ID", 36);
            lvDs.Columns.Add("Field", 84);
            lvDs.Columns.Add("Value", 96);

            foreach (var kv in formDataSources
                .OrderBy(k =>
                {
                    int id;
                    return formDataSourceIds.TryGetValue(k.Key, out id) ? id : int.MaxValue;
                }))
            {
                int id;
                if (!formDataSourceIds.TryGetValue(kv.Key, out id)) id = 0;

                var item = new ListViewItem(id.ToString());
                item.SubItems.Add(kv.Key);
                item.SubItems.Add(kv.Value ?? "");
                lvDs.Items.Add(item);
            }

            properties.Controls.Add(lvDs);
            y += lvDs.Height + 10;
        }

        private void BuildDeleteButton(ref int y)
        {
            y += 10;
            var btn = new Button
            {
                Text      = "Delete Element",
                Location  = new Point(10, y),
                Width     = 220,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.Click += (s, e) => DeleteSelectedElement();
            properties.Controls.Add(btn);
        }

        // ── Property control helpers ──────────────────────────────────────────
        private void AddPropertyLabel(string text, ref int y)
        {
            properties.Controls.Add(new Label
            {
                Text     = text,
                Location = new Point(10, y),
                Width    = 220,
                Font     = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            y += 25;
        }

        private void AddPropertyTextBox(string label, string value, ref int y, Action<string> onChange)
        {
            properties.Controls.Add(new Label { Text = label, Location = new Point(10, y), Width = 80 });

            var txt = new TextBox { Text = value, Location = new Point(95, y - 2), Width = 140 };
            txt.TextChanged += (s, e) => onChange(txt.Text);
            properties.Controls.Add(txt);
            y += 30;
        }

        private void AddPropertyCheckBox(string label, bool value, ref int y, Action<bool> onChange)
        {
            var chk = new CheckBox { Text = label, Checked = value, Location = new Point(10, y), Width = 220 };
            chk.CheckedChanged += (s, e) => onChange(chk.Checked);
            properties.Controls.Add(chk);
            y += 25;
        }

        private void AddPropertyComboBox(string label, string[] items, string value, ref int y, Action<string> onChange)
        {
            properties.Controls.Add(new Label { Text = label, Location = new Point(10, y), Width = 80 });

            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location      = new Point(95, y - 2),
                Width         = 140
            };
            cmb.Items.AddRange(items);
            cmb.SelectedItem = value;
            cmb.SelectedIndexChanged += (s, e) => onChange(cmb.SelectedItem?.ToString());
            properties.Controls.Add(cmb);
            y += 30;
        }

        private void AddDataSourceBindingCombo(string label, string selectedField, ref int y, Action<string> onChange)
        {
            properties.Controls.Add(new Label { Text = label, Location = new Point(10, y), Width = 80 });

            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(95, y - 2),
                Width = 140
            };

            cmb.Items.Add("(None)");
            foreach (var key in formDataSources.Keys.OrderBy(k => k))
                cmb.Items.Add(key);

            cmb.SelectedItem = string.IsNullOrWhiteSpace(selectedField) ? "(None)" : selectedField;
            if (cmb.SelectedIndex < 0) cmb.SelectedIndex = 0;

            cmb.SelectedIndexChanged += (s, e) =>
            {
                var v = cmb.SelectedItem != null ? cmb.SelectedItem.ToString() : "(None)";
                onChange(v == "(None)" ? "" : v);
            };

            properties.Controls.Add(cmb);
            y += 30;
        }

        private void ShowDataSourceManagerDialog()
        {
            using (var f = new Form())
            {
                f.Text = "Form Data Sources";
                f.Size = new Size(420, 420);
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;

                var lv = new ListView
                {
                    View = System.Windows.Forms.View.Details,
                    FullRowSelect = true,
                    GridLines = true,
                    Scrollable = true,
                    HideSelection = false,
                    Location = new Point(10, 10),
                    Size = new Size(385, 230)
                };

                lv.Columns.Add("ID", 50);
                lv.Columns.Add("Field", 120);
                lv.Columns.Add("Value", 190);

                Action reload = () =>
                {
                    lv.Items.Clear();
                    foreach (var kv in formDataSources.OrderBy(k =>
                    {
                        int id;
                        return formDataSourceIds.TryGetValue(k.Key, out id) ? id : int.MaxValue;
                    }))
                    {
                        int id;
                        if (!formDataSourceIds.TryGetValue(kv.Key, out id)) id = 0;

                        var item = new ListViewItem(id.ToString());
                        item.SubItems.Add(kv.Key);
                        item.SubItems.Add(kv.Value);
                        lv.Items.Add(item);
                    }
                };
                reload();

                var txtField = new TextBox { Location = new Point(10, 255), Width = 180 };
                var txtValue = new TextBox { Location = new Point(205, 255), Width = 190 };

                var btnAdd = new Button { Text = "Add/Update", Location = new Point(10, 290), Width = 120 };
                var btnDel = new Button { Text = "Delete", Location = new Point(140, 290), Width = 90 };
                var btnClose = new Button { Text = "Close", Location = new Point(305, 330), Width = 90 };

                // SAFE: jangan akses SelectedItems[0] sebelum ada item terpilih
                if (lv.Items.Count > 0)
                {
                    lv.Items[0].Selected = true;
                    txtField.Text = lv.Items[0].SubItems[1].Text; // Field
                    txtValue.Text = lv.Items[0].SubItems[2].Text; // Value
                }

                lv.SelectedIndexChanged += (s, e) =>
                {
                    if (lv.SelectedItems.Count == 0) return;
                    txtField.Text = lv.SelectedItems[0].SubItems[1].Text; // Field
                    txtValue.Text = lv.SelectedItems[0].SubItems[2].Text; // Value
                };

                // ... keep existing mouse wheel and button logic ...
                // (your Add/Delete logic is already good)

                f.Controls.Add(new Label { Text = "Field Name", Location = new Point(10, 240), AutoSize = true });
                f.Controls.Add(new Label { Text = "Value", Location = new Point(205, 240), AutoSize = true });
                f.Controls.Add(lv);
                f.Controls.Add(txtField);
                f.Controls.Add(txtValue);
                f.Controls.Add(btnAdd);
                f.Controls.Add(btnDel);
                f.Controls.Add(btnClose);

                f.ShowDialog(this);
            }
        }

        private void ApplyDataSourcesToElements()
        {
            foreach (var el in elements)
            {
                var t = el as TextElement;
                if (t != null)
                {
                    string newVal = string.IsNullOrWhiteSpace(t.BoundFieldName) || !formDataSources.ContainsKey(t.BoundFieldName)
                        ? ""
                        : formDataSources[t.BoundFieldName];

                    if (t.BoundValue != newVal)
                        t.BoundValue = newVal;

                    continue;
                }

                var b = el as BarcodeElement;
                if (b != null)
                {
                    string newVal = string.IsNullOrWhiteSpace(b.BoundFieldName) || !formDataSources.ContainsKey(b.BoundFieldName)
                        ? ""
                        : formDataSources[b.BoundFieldName];

                    if (b.BoundValue != newVal)
                        b.BoundValue = newVal;

                    continue;
                }

                var a = el as AdvancedBarcodeElement;
                if (a != null)
                {
                    string newVal = string.IsNullOrWhiteSpace(a.BoundFieldName) || !formDataSources.ContainsKey(a.BoundFieldName)
                        ? ""
                        : formDataSources[a.BoundFieldName];

                    if (a.BoundValue != newVal)
                    {
                        a.BoundValue = newVal;
                        a.Data = string.IsNullOrEmpty(newVal) ? a.Data : newVal;
                        a.RefreshBarcode(); // hanya saat berubah
                    }
                }
            }
        }
    }
}

