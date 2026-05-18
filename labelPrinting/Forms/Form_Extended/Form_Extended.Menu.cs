using labelPrinting.Extensions;
using labelPrinting.Forms;
using labelPrinting.Model;
using System;
using System.Windows.Forms;

namespace labelPrinting
{
    /// <summary>
    /// Mengelola binding event untuk MenuStrip dan ToolStrip.
    /// Tidak ada logic bisnis di sini — hanya mapping ke method yang ada.
    /// </summary>
    public partial class Form_Extended
    {
        private void InitializeCustomComponents()
        {
            // Properties Panel (kanan)
            properties = new System.Windows.Forms.Panel
            {
                Dock = DockStyle.Right,
                Width = 250,
                BackColor = System.Drawing.Color.FromArgb(240, 240, 240),
                Padding = new Padding(5),
                AutoScroll = true
            };

            var propLabel = new System.Windows.Forms.Label
            {
                Text = "Properties",
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
            properties.Controls.Add(propLabel);
            this.Controls.Add(properties);

            // Status strip
            statusStrip = new StatusStrip();
            statusStrip.Items.Add(new ToolStripStatusLabel("Ready"));
            this.Controls.Add(statusStrip);

            // Template library
            templateLibrary = new TemplateLibrary();

            // Keyboard shortcuts
            this.KeyPreview = true;
            this.KeyDown += Form_KeyDown;
        }

        // ── Keyboard shortcuts ────────────────────────────────────────────────
        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z) { Undo(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.Y) { Redo(); e.Handled = true; }
            else if (e.KeyCode == Keys.Delete && selectedElement != null)
            {
                DeleteSelectedElement();
                e.Handled = true;
            }
        }

        // ── MenuStrip events ──────────────────────────────────────────────────
        private void MenuStripitemLoad()
        {
            // File
            newToolStripMenuItem.Click += (s, e) => NewLabel();
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;

            openToolStripMenuItem.Click += (s, e) => OpenLabel();
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;

            saveToolStripMenuItem.Click += (s, e) => SaveLabel();
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;

            saveAsToolStripMenuItem.Click += (s, e) => SaveLabelAs();

            saveAsTemplateToolStripMenuItem.Click += (s, e) => SaveAsTemplate();
            loadTemplateToolStripMenuItem.Click += (s, e) => LoadTemplate();

            exitToolStripMenuItem.Click += (s, e) => Close();
            exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;

            // Edit
            copyToolStripMenuItem.Click += (s, e) => CopySelectedElement();
            copyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;

            pasteToolStripMenuItem.Click += (s, e) => PasteElement();
            pasteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;

            cutToolStripMenuItem.Click += (s, e) => CutSelectedElement();
            cutToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;

            undoToolStripMenuItem.Click += (s, e) => Undo();
            undoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;

            redoToolStripMenuItem.Click += (s, e) => Redo();
            redoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Y;

            // Print
            printViewToolStripMenuItem.Click += (s, e) => ShowPrintPreview();
            printViewToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F2;

            printToolStripMenuItem.Click += (s, e) => PrintLabel();
            printToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;

            printerSettingsToolStripMenuItem.Click += (s, e) => ShowPrinterSettings();
            printerSettingsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;

            // View / Zoom
            zoomInToolStripMenuItem.Click += (s, e) => ZoomIn();
            zoomInToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Add;

            zoomOutToolStripMenuItem.Click += (s, e) => ZoomOut();
            zoomOutToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Subtract;

            zoom100ToolStripMenuItem.Click += (s, e) => ZoomReset();
            zoom100ToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D0;

            // WAJIB: bind Group / UnGroup
            groupToolStripMenuItem.Click += (s, e) => GroupSelectedElements();
            groupToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.G;

            unGroupToolStripMenuItem.Click += (s, e) => UngroupSelectedElements();
            unGroupToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.G;


            /// about us 
            tsAbout.Click += (s, e) =>
            {
              
                using (var f = new aboutus())
                {
                    f.ShowDialog(this);
                }
            };

            // Canvas + ruler setup
            SetupCanvasWithRulers();
            InitializeCanvasContextMenu();
            AddRulerMenuItems();
            AddRulerToolbarItems();
        }

        // ── ToolStrip (toolbar) events ────────────────────────────────────────
        private void MenuToolStripItem()
        {
            // File
            tsbNew.Click += (s, e) => NewLabel(); tsbNew.ToolTipText = "New Label (Ctrl+N)";
            tsbOpen.Click += (s, e) => OpenLabel(); tsbOpen.ToolTipText = "Open Label (Ctrl+O)";
            tsbSave.Click += (s, e) => SaveLabel(); tsbSave.ToolTipText = "Save Label (Ctrl+S)";
            tsbSaveas.Click += (s, e) => SaveLabelAs(); tsbSaveas.ToolTipText = "Save Label As";
            tsbPrint.Click += (s, e) => PrintLabel(); tsbPrint.ToolTipText = "Print Label (Ctrl+Shift+P)";

            // Edit
            tsbCopy.Click += (s, e) => CopySelectedElement(); tsbCopy.ToolTipText = "Copy (Ctrl+C)";
            tsbPaste.Click += (s, e) => PasteElement(); tsbPaste.ToolTipText = "Paste (Ctrl+V)";
            tsbCut.Click += (s, e) => CutSelectedElement(); tsbCut.ToolTipText = "Cut (Ctrl+X)";
            tsbUndo.Click += (s, e) => Undo(); tsbUndo.ToolTipText = "Undo (Ctrl+Z)";
            tsbRedo.Click += (s, e) => Redo(); tsbRedo.ToolTipText = "Redo (Ctrl+Y)";

            // Add elements
            tsbText.Click += (s, e) => AddTextElement(); tsbText.ToolTipText = "Add Text";
            tsbQR.Click += (s, e) => AddQRCodeElement(); tsbQR.ToolTipText = "Add QR Code";
            tsb2DBarcode.Click += (s, e) => AddBarcodeElement(); tsb2DBarcode.ToolTipText = "Add 2D Barcode";
            tsbImage.Click += (s, e) => AddImageElement(); tsbImage.ToolTipText = "Add Image";
            tsbLinearBarcode.Click += (s, e) => AddBarcodeElement(); tsbLinearBarcode.ToolTipText = "Add Barcode";
            tsbRFID.Click += (s, e) => AddDatabaseFieldElement(); tsbRFID.ToolTipText = "Add Database Field";

            // Shapes
            tsbLine.Click += (s, e) => AddLineElement(); tsbLine.ToolTipText = "Add Line";
            tsbRectangle.Click += (s, e) => AddRectangleElement(); tsbRectangle.ToolTipText = "Add Rectangle";
            tsbCircle.Click += (s, e) => AddCircleElement(); tsbCircle.ToolTipText = "Add Circle";
            tsbRoundedRectangle.Click += (s, e) => AddRoundedRectangleElement(); tsbRoundedRectangle.ToolTipText = "Add Rounded Rectangle";

            // group and ungroup
            tsbGroup.Click += (s, e) => GroupSelectedElements(); tsbGroup.ToolTipText = "Group (Ctrl+G)";
            tsbUngroup.Click += (s, e) => UngroupSelectedElements(); tsbUngroup.ToolTipText = "Ungroup (Ctrl+Shift+G)";

        }

        // ── Font import ───────────────────────────────────────────────────────
        public void btnImportFont_Click(object sender, EventArgs e)
        {
            try
            {
                var ofd = new OpenFileDialog { Filter = "Font Files (*.ttf)|*.ttf" };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var fontFamily = FontImportHelper.LoadFontFromFile(ofd.FileName);
                    tscbImportFont.Items.Add(fontFamily.Name);
                    MessageBox.Show($"Font '{fontFamily.Name}' berhasil di-import");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error importing font: {ex.Message}");
            }
        }

        private void LoadAllFonts()
        {
            tscbImportFont.Items.Clear();
            var installed = new System.Drawing.Text.InstalledFontCollection();
            foreach (var font in installed.Families)
                tscbImportFont.Items.Add(font.Name);

            foreach (var font in FontImportHelper.GetImportedFonts())
                if (!tscbImportFont.Items.Contains(font.Name))
                    tscbImportFont.Items.Add(font.Name);
        }

        private void InitializeCanvasContextMenu()
        {
                if (contextMenuStrip1 == null)
                    contextMenuStrip1 = new ContextMenuStrip();

                contextMenuStrip1.Items.Clear();

                contextMenuStrip1.Items.Add("Cut", null, (s, e) => CutSelectedElement());
                contextMenuStrip1.Items.Add("Copy", null, (s, e) => CopySelectedElement());
                contextMenuStrip1.Items.Add("Paste", null, (s, e) => PasteElement());
                contextMenuStrip1.Items.Add("Delete", null, (s, e) => DeleteCurrentSelection());
                contextMenuStrip1.Items.Add("Bring to Front", null, (s, e) => BringSelectionToFront());
                contextMenuStrip1.Items.Add("Send to Back", null, (s, e) => SendSelectionToBack());
                contextMenuStrip1.Items.Add(new ToolStripSeparator());
                contextMenuStrip1.Items.Add("Group", null, (s, e) => GroupSelectedElements());
                contextMenuStrip1.Items.Add("Ungroup", null, (s, e) => UngroupSelectedElements());
                contextMenuStrip1.Items.Add(new ToolStripSeparator());

                var arrangeMenu = new ToolStripMenuItem("Arrange");
                arrangeMenu.DropDownItems.Add("Undo", null, (s, e) => Undo());
                arrangeMenu.DropDownItems.Add("Redo", null, (s, e) => Redo());
                arrangeMenu.DropDownItems.Add(new ToolStripSeparator());
                arrangeMenu.DropDownItems.Add(new ToolStripSeparator());
                arrangeMenu.DropDownItems.Add("Rotate...", null, (s, e) => ShowRotateDialog());

                contextMenuStrip1.Items.Add(arrangeMenu);

                if (designCanvas != null)
                    designCanvas.ContextMenuStrip = contextMenuStrip1;
        }
    }
}
