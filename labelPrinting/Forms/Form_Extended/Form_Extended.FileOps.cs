using labelPrinting.Extensions;
using labelPrinting.Forms;
using labelPrinting.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace labelPrinting
{
    /// <summary>
    /// Bertanggung jawab atas:
    /// - New / Open / Save / Save As label
    /// - Save as Template / Load Template
    /// </summary>
    public partial class Form_Extended
    {
        // Tipe-tipe yang dikenali serializer XML
        private static readonly Type[] XmlKnownTypes =
        {
            typeof(TextElement), typeof(BarcodeElement), typeof(ImageElement),
            typeof(LineElement), typeof(RectangleElement), typeof(CircleElement),
            typeof(DatabaseFieldElement), typeof(AdvancedBarcodeElement)
        };

        private void NewLabel()
        {
            if (MessageBox.Show("Create new label? Unsaved changes will be lost.",
                    "New Label", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var dlg = new NewLabels())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                currentLabelSettings = dlg.Settings;
                const double extraScale = 1.10;
                labelWidth = currentLabelSettings.GetWidthInPixels();
                labelHeight = currentLabelSettings.GetHeightInPixels();
                //labelWidth = (int)Math.Round(currentLabelSettings.GetWidthInPixels() * extraScale);
                //labelHeight = (int)Math.Round(currentLabelSettings.GetHeightInPixels() * extraScale);

                elements.Clear();
                formDataSources.Clear(); // reset datasource untuk dokumen baru
                formDataSourceIds.Clear();
                nextDataSourceId = 1;

                selectedElement = null;
                currentFileName = "";
                commandManager.Clear();

                zoomLevel = 1.0f;
                if (rulerSettings != null) rulerSettings.ZoomFactor = zoomLevel;

                designCanvas.Size = new Size(labelWidth, labelHeight);

                CenterCanvasInScrollPanel();
                RefreshCustomScrollbars();
                ApplyViewportScroll();

                ApplyDataSourcesToElements();
                horizontalRuler?.Invalidate();
                verticalRuler?.Invalidate();
                designCanvas.Invalidate();
                UpdatePropertiesPanel();

                if (rulerUnitComboBox != null)
                {
                    switch (currentLabelSettings.Unit)
                    {
                        case RulerUnit.Millimeters: rulerUnitComboBox.SelectedIndex = 0; break;
                        case RulerUnit.Centimeters: rulerUnitComboBox.SelectedIndex = 1; break;
                        case RulerUnit.Inches: rulerUnitComboBox.SelectedIndex = 2; break;
                        case RulerUnit.Pixels: rulerUnitComboBox.SelectedIndex = 3; break;
                    }
                }

                SetStatus($"New label: {currentLabelSettings.GetSizeLabel()}");
            }
        }
        //private void CenterCanvasInScrollPanel()
        //{
        //    if (scrollPanel == null || designCanvas == null) return;

        //    // Pakai padding fix saja biar kertas ada di pojok kiri atas (mirip Word/Corel)
        //    // atau biarkan di tengah tapi dengan batas maksimal.
        //    // Di sini kita ubah jadi padding tetap yang lebih kecil, misalnya 20 pixel.
        //    int cx = 20;
        //    int cy = 20;

        //    // Kalau tetap mau ke tengah tapi dibatasi maskimal offset 50 px:
        //    // int cx = Math.Min(50, Math.Max(20, (scrollPanel.ClientSize.Width - labelWidth) / 2));
        //    // int cy = Math.Min(50, Math.Max(20, (scrollPanel.ClientSize.Height - labelHeight) / 2));

        //    canvasBaseLocation = new Point(cx, cy);

        //    // Kunci utamanya di sini!
        //    // Offset mengartikan seberapa jauh jarak dari pojok ruler ke margin "0" kertas putih.
        //    if (horizontalRuler != null) horizontalRuler.CanvasOffset = cx;
        //    if (verticalRuler != null) verticalRuler.CanvasOffset = cy;

        //    RefreshCustomScrollbars();

        //    if (hScrollBarCanvas != null) hScrollBarCanvas.Value = 0;
        //    if (vScrollBarCanvas != null) vScrollBarCanvas.Value = 0;

        //    ApplyViewportScroll();
        //}
        private void CenterCanvasInScrollPanel()
        {
            if (scrollPanel == null || designCanvas == null) return;

            const int minPadding = 20;

            // Pastikan tidak negatif supaya bisa di-scroll ketika viewport lebih kecil
            int cx = Math.Max(minPadding, (scrollPanel.ClientSize.Width - designCanvas.Width) / 2);
            int cy = Math.Max(minPadding, (scrollPanel.ClientSize.Height - designCanvas.Height) / 2);

            canvasBaseLocation = new Point(cx, cy);

            if (horizontalRuler != null) horizontalRuler.CanvasOffset = cx;
            if (verticalRuler != null) verticalRuler.CanvasOffset = cy;

            RefreshCustomScrollbars();

            if (hScrollBarCanvas != null) hScrollBarCanvas.Value = 0;
            if (vScrollBarCanvas != null) vScrollBarCanvas.Value = 0;

            ApplyViewportScroll();
        }
        //private void CenterCanvasInScrollPanel()
        //{
        //    if (scrollPanel == null || designCanvas == null) return;

        //    const int padding = 40;
            
        //    // Titik x, y warna putih dari canvas abu-abu.
        //    int cx = Math.Max(padding, (scrollPanel.ClientSize.Width - labelWidth) / 2);
        //    int cy = Math.Max(padding, (scrollPanel.ClientSize.Height - labelHeight) / 2);

        //    canvasBaseLocation = new Point(cx, cy);

        //    // Kunci utamanya di sini!
        //    // Offset mengartikan seberapa jauh jarak dari pojok ruler ke margin "0" kertas putih.
        //    if (horizontalRuler != null) horizontalRuler.CanvasOffset = cx;
        //    if (verticalRuler != null) verticalRuler.CanvasOffset = cy;

        //    RefreshCustomScrollbars();

        //    if (hScrollBarCanvas != null) hScrollBarCanvas.Value = 0;
        //    if (vScrollBarCanvas != null) vScrollBarCanvas.Value = 0;

        //    ApplyViewportScroll();
        //    //UpdateRulerOrigin();
        //}
        // ── Open ──────────────────────────────────────────────────────────────
        private void OpenLabel()
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Label Files (*.lbl)|*.lbl|All Files (*.*)|*.*",
                Title = "Open Label"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var stream = File.OpenRead(ofd.FileName))
                {
                    // 1) coba format baru (LabelDocument)
                    try
                    {
                        var docSerializer = new XmlSerializer(typeof(LabelDocument), XmlKnownTypes);
                        var doc = (LabelDocument)docSerializer.Deserialize(stream);

                        elements = doc?.Elements ?? new List<LabelElement>();

                        formDataSources.Clear();
                        formDataSourceIds.Clear();
                        nextDataSourceId = 1;

                        if (doc?.DataSources != null)
                        {
                            foreach (var ds in doc.DataSources)
                            {
                                if (string.IsNullOrWhiteSpace(ds.Name)) continue;

                                formDataSources[ds.Name] = ds.Value ?? "";

                                int id = ds.FieldId > 0 ? ds.FieldId : nextDataSourceId++;
                                formDataSourceIds[ds.Name] = id;

                                if (id >= nextDataSourceId) nextDataSourceId = id + 1;
                            }
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // 2) fallback format lama (List<LabelElement>)
                        stream.Position = 0;
                        var oldSerializer = new XmlSerializer(typeof(List<LabelElement>), XmlKnownTypes);
                        elements = (List<LabelElement>)oldSerializer.Deserialize(stream);
                        formDataSources.Clear();
                    }
                }

                foreach (var el in elements.OfType<ImageElement>())
                    if (!string.IsNullOrEmpty(el.ImagePath) && File.Exists(el.ImagePath))
                        el.Image = Image.FromFile(el.ImagePath);

                ApplyDataSourcesToElements();

                currentFileName = ofd.FileName;
                selectedElement = null;
                commandManager.Clear();
                designCanvas.Invalidate();
                UpdatePropertiesPanel();

                MessageBox.Show("Label loaded successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading label: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Save ──────────────────────────────────────────────────────────────
        private void SaveLabel()
        {
            if (string.IsNullOrEmpty(currentFileName)) SaveLabelAs();
            else SaveLabelToFile(currentFileName);
        }

        private void SaveLabelAs()
        {
            var sfd = new SaveFileDialog
            {
                Filter     = "Label Files (*.lbl)|*.lbl|All Files (*.*)|*.*",
                Title      = "Save Label",
                DefaultExt = "lbl"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;
            currentFileName = sfd.FileName;
            SaveLabelToFile(currentFileName);
        }

        private void SaveLabelToFile(string fileName)
        {
            try
            {
                var doc = new LabelDocument
                {
                    Elements = elements ?? new List<LabelElement>(),
                    DataSources = formDataSources
                                .Select(kv =>
                                {
                                    int id;
                                    if (!formDataSourceIds.TryGetValue(kv.Key, out id)) id = 0;
                                    return new FormDataSourceEntry
                                    {
                                        FieldId = id,
                                        Name = kv.Key,
                                        Value = kv.Value
                                    };
                                })
                                .OrderBy(x => x.FieldId)
                                .ToList()
                                            };

                var serializer = new XmlSerializer(typeof(LabelDocument), XmlKnownTypes);
                using (var stream = File.Create(fileName))
                    serializer.Serialize(stream, doc);

                MessageBox.Show("Label saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving label: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Save as Template ──────────────────────────────────────────────────
        private void SaveAsTemplate()
        {
            using (var form = BuildSaveTemplateDialog(out var txtName, out var txtDesc, out var cmbCategory))
            {
                if (form.ShowDialog() != DialogResult.OK) return;

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a template name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                templateLibrary.SaveTemplate(new LabelTemplate
                {
                    Name        = txtName.Text,
                    Description = txtDesc.Text,
                    Category    = cmbCategory.SelectedItem?.ToString(),
                    Width       = labelWidth,
                    Height      = labelHeight,
                    Elements    = new List<LabelElement>(elements)
                });

                MessageBox.Show("Template saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private Form BuildSaveTemplateDialog(out TextBox txtName, out TextBox txtDesc, out ComboBox cmbCategory)
        {
            var form = new Form
            {
                Text = "Save as Template", Size = new Size(400, 280),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false
            };

            form.Controls.Add(new Label { Text = "Template Name:", Location = new Point(20, 20), AutoSize = true });
            txtName = new TextBox { Location = new Point(20, 45), Width = 340 };
            form.Controls.Add(txtName);

            form.Controls.Add(new Label { Text = "Description:", Location = new Point(20, 80), AutoSize = true });
            txtDesc = new TextBox { Location = new Point(20, 105), Width = 340, Height = 60, Multiline = true };
            form.Controls.Add(txtDesc);

            form.Controls.Add(new Label { Text = "Category:", Location = new Point(20, 175), AutoSize = true });
            cmbCategory = new ComboBox { Location = new Point(100, 172), Width = 260 };
            cmbCategory.Items.AddRange(new[] { "Shipping", "Retail", "Events", "Custom" });
            cmbCategory.SelectedIndex = 0;
            form.Controls.Add(cmbCategory);

            var btnOK     = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new Point(200, 220), Width = 80 };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel,  Location = new Point(290, 220), Width = 80 };
            form.Controls.Add(btnOK);
            form.Controls.Add(btnCancel);
            form.AcceptButton = btnOK;
            form.CancelButton = btnCancel;

            return form;
        }

        // ── Load Template ─────────────────────────────────────────────────────
        private void LoadTemplate()
        {
            var form     = new Form { Text = "Load Template", Size = new Size(620, 520), StartPosition = FormStartPosition.CenterParent };
            var listView = BuildTemplateListView();

            var cmbCategory = new ComboBox
            {
                Location = new Point(100, 17), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.Add("All");
            templateLibrary.GetCategories()?.ForEach(c => cmbCategory.Items.Add(c));
            cmbCategory.SelectedIndex = 0;

            void Reload()
            {
                listView.Items.Clear();
                var cat       = cmbCategory.SelectedItem?.ToString();
                var templates = cat == "All" ? templateLibrary.GetTemplates() : templateLibrary.GetTemplates(cat);
                if (templates == null) return;
                foreach (var t in templates)
                {
                    var item = new ListViewItem(t.Name);
                    item.SubItems.Add(t.Category);
                    item.SubItems.Add(t.Description);
                    item.Tag = t;
                    listView.Items.Add(item);
                }
            }

            cmbCategory.SelectedIndexChanged += (s, e) => Reload();
            Reload();

            var btnLoad = new Button { Text = "Load",   Location = new Point(290, 440), Width = 80 };
            var btnDel  = new Button { Text = "Delete", Location = new Point(380, 440), Width = 80, BackColor = Color.IndianRed, ForeColor = Color.White };
            var btnCancel = new Button { Text = "Cancel", Location = new Point(470, 440), Width = 80 };

            btnLoad.Click += (s, e) =>
            {
                if (listView.SelectedItems.Count == 0) { MessageBox.Show("Please select a template.", "No Selection"); return; }
                var t = listView.SelectedItems[0].Tag as LabelTemplate;
                if (t == null) return;
                elements.Clear(); elements.AddRange(t.Elements);
                labelWidth = t.Width; labelHeight = t.Height;
                designCanvas.Size = new Size(labelWidth, labelHeight);
                commandManager.Clear(); selectedElement = null;
                designCanvas.Invalidate(); UpdatePropertiesPanel();
                form.Close();
                MessageBox.Show("Template loaded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnDel.Click += (s, e) =>
            {
                if (listView.SelectedItems.Count == 0) return;
                var t = listView.SelectedItems[0].Tag as LabelTemplate;
                if (t == null) return;
                if (MessageBox.Show($"Delete template '{t.Name}'?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                templateLibrary.DeleteTemplate(t.Name);
                Reload();
            };

            btnCancel.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[]
            {
                new Label { Text = "Category:", Location = new Point(20, 20), AutoSize = true },
                cmbCategory, listView, btnLoad, btnDel, btnCancel
            });

            form.ShowDialog();
        }

        private ListView BuildTemplateListView()
        {
            var lv = new ListView
            {
                Location      = new Point(20, 50),
                Size          = new Size(560, 370),
                View          = System.Windows.Forms.View.Details,
                FullRowSelect = true,
                MultiSelect   = false,
                GridLines     = true
            };
            lv.Columns.Add("Name",        200);
            lv.Columns.Add("Category",    100);
            lv.Columns.Add("Description", 240);
            return lv;
        }
    }
}
