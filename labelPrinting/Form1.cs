//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Printing;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Serialization;

//namespace labelPrinting
//{
//    public partial class Form1 : Form
//    {
//        private Panel designCanvas;
//        private Panel toolbox;
//        private Panel properties;
//        private StatusStrip statusStrip;
//        private MenuStrip menuStrip;

//        private List<LabelElement> elements = new List<LabelElement>();
//        private LabelElement selectedElement = null;
//        private Point dragStartPoint;
//        private bool isDragging = false;
//        private bool isResizing = false;
//        private ResizeHandle activeHandle = ResizeHandle.None;

//        // Label settings
//        private int labelWidth = 400;  // in pixels (100mm = ~400px at 96 DPI)
//        private int labelHeight = 300; // in pixels (75mm = ~300px at 96 DPI)
//        private string printerName = "";


//        public Form1()
//        {
//            InitializeComponent();
//            InitializeCustomComponents();
//            LoadPrinters();
//        }

//        //private void InitializeComponent()
//        //{
//        //    this.Text = "Label Designer - Open Source Alternative";
//        //    this.Size = new Size(1200, 800);
//        //    this.StartPosition = FormStartPosition.CenterScreen;
//        //}

//        private void InitializeCustomComponents()
//        {
//            // Menu Strip
//            menuStrip = new MenuStrip();

//            var fileMenu = new ToolStripMenuItem("File");
//            fileMenu.DropDownItems.Add("New", null, (s, e) => NewLabel());
//            fileMenu.DropDownItems.Add("Open", null, (s, e) => OpenLabel());
//            fileMenu.DropDownItems.Add("Save", null, (s, e) => SaveLabel());
//            fileMenu.DropDownItems.Add("Save As", null, (s, e) => SaveLabelAs());
//            fileMenu.DropDownItems.Add(new ToolStripSeparator());
//            fileMenu.DropDownItems.Add("Export ZPL", null, (s, e) => ExportToZPL());
//            fileMenu.DropDownItems.Add(new ToolStripSeparator());
//            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Close());
//            menuStrip.Items.Add(fileMenu);

//            var printMenu = new ToolStripMenuItem("Print");
//            printMenu.DropDownItems.Add("Print Preview", null, (s, e) => ShowPrintPreview());
//            printMenu.DropDownItems.Add("Print", null, (s, e) => PrintLabel());
//            printMenu.DropDownItems.Add(new ToolStripSeparator());
//            printMenu.DropDownItems.Add("Printer Settings", null, (s, e) => ShowPrinterSettings());
//            menuStrip.Items.Add(printMenu);

//            var viewMenu = new ToolStripMenuItem("View");
//            viewMenu.DropDownItems.Add("Zoom In", null, (s, e) => ZoomIn());
//            viewMenu.DropDownItems.Add("Zoom Out", null, (s, e) => ZoomOut());
//            viewMenu.DropDownItems.Add("Zoom 100%", null, (s, e) => ZoomReset());
//            menuStrip.Items.Add(viewMenu);

//            this.Controls.Add(menuStrip);

//            // Toolbox Panel (Left)
//            toolbox = new Panel
//            {
//                Dock = DockStyle.Left,
//                Width = 200,
//                BackColor = Color.FromArgb(240, 240, 240),
//                Padding = new Padding(5)
//            };

//            var toolboxLabel = new Label
//            {
//                Text = "Toolbox",
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Dock = DockStyle.Top,
//                Height = 30,
//                TextAlign = ContentAlignment.MiddleLeft
//            };
//            toolbox.Controls.Add(toolboxLabel);

//            int yPos = 35;
//            AddToolButton("Text", "Add Text Field", yPos, () => AddTextElement());
//            yPos += 45;
//            AddToolButton("Barcode", "Add Barcode", yPos, () => AddBarcodeElement());
//            yPos += 45;
//            AddToolButton("Image", "Add Image", yPos, () => AddImageElement());
//            yPos += 45;
//            AddToolButton("Line", "Add Line", yPos, () => AddLineElement());
//            yPos += 45;
//            AddToolButton("Rectangle", "Add Rectangle", yPos, () => AddRectangleElement());
//            yPos += 45;
//            AddToolButton("Circle", "Add Circle", yPos, () => AddCircleElement());

//            this.Controls.Add(toolbox);

//            // Properties Panel (Right)
//            properties = new Panel
//            {
//                Dock = DockStyle.Right,
//                Width = 250,
//                BackColor = Color.FromArgb(240, 240, 240),
//                Padding = new Padding(5),
//                AutoScroll = true
//            };

//            var propLabel = new Label
//            {
//                Text = "Properties",
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Dock = DockStyle.Top,
//                Height = 30,
//                TextAlign = ContentAlignment.MiddleLeft
//            };
//            properties.Controls.Add(propLabel);

//            this.Controls.Add(properties);

//            // Design Canvas (Center)
//            var canvasContainer = new Panel
//            {
//                Dock = DockStyle.Fill,
//                BackColor = Color.Gray,
//                AutoScroll = true,
//                Padding = new Padding(20)
//            };

//            designCanvas = new Panel
//            {
//                Size = new Size(labelWidth, labelHeight),
//                BackColor = Color.White,
//                BorderStyle = BorderStyle.FixedSingle,
//                Location = new Point(20, 20)
//            };

//            designCanvas.Paint += DesignCanvas_Paint;
//            designCanvas.MouseDown += DesignCanvas_MouseDown;
//            designCanvas.MouseMove += DesignCanvas_MouseMove;
//            designCanvas.MouseUp += DesignCanvas_MouseUp;

//            canvasContainer.Controls.Add(designCanvas);
//            this.Controls.Add(canvasContainer);

//            // Status Strip
//            statusStrip = new StatusStrip();
//            var statusLabel = new ToolStripStatusLabel("Ready");
//            statusStrip.Items.Add(statusLabel);
//            this.Controls.Add(statusStrip);
//        }

//        private void AddToolButton(string text, string tooltip, int yPos, Action onClick)
//        {
//            var btn = new Button
//            {
//                Text = text,
//                Size = new Size(180, 35),
//                Location = new Point(10, yPos),
//                FlatStyle = FlatStyle.Flat,
//                BackColor = Color.White,
//                Cursor = Cursors.Hand
//            };
//            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
//            btn.Click += (s, e) => onClick();

//            var tt = new ToolTip();
//            tt.SetToolTip(btn, tooltip);

//            toolbox.Controls.Add(btn);
//        }

//        #region Add Elements

//        private void AddTextElement()
//        {
//            var element = new TextElement
//            {
//                X = 50,
//                Y = 50,
//                Width = 150,
//                Height = 30,
//                Text = "Sample Text",
//                FontName = "Arial",
//                FontSize = 12,
//                FontBold = false,
//                FontItalic = false
//            };
//            elements.Add(element);
//            SelectElement(element);
//            designCanvas.Invalidate();
//        }

//        private void AddBarcodeElement()
//        {
//            var element = new BarcodeElement
//            {
//                X = 50,
//                Y = 100,
//                Width = 200,
//                Height = 80,
//                Data = "123456789012",
//                BarcodeType = "CODE128"
//            };
//            elements.Add(element);
//            SelectElement(element);
//            designCanvas.Invalidate();
//        }

//        private void AddImageElement()
//        {
//            var ofd = new OpenFileDialog
//            {
//                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
//                Title = "Select Image"
//            };

//            if (ofd.ShowDialog() == DialogResult.OK)
//            {
//                var element = new ImageElement
//                {
//                    X = 50,
//                    Y = 150,
//                    Width = 100,
//                    Height = 100,
//                    ImagePath = ofd.FileName,
//                    Image = Image.FromFile(ofd.FileName)
//                };
//                elements.Add(element);
//                SelectElement(element);
//                designCanvas.Invalidate();
//            }
//        }

//        private void AddLineElement()
//        {
//            var element = new LineElement
//            {
//                X = 50,
//                Y = 200,
//                Width = 200,
//                Height = 0,
//                LineWidth = 2
//            };
//            elements.Add(element);
//            SelectElement(element);
//            designCanvas.Invalidate();
//        }

//        private void AddRectangleElement()
//        {
//            var element = new RectangleElement
//            {
//                X = 50,
//                Y = 220,
//                Width = 150,
//                Height = 100,
//                LineWidth = 2,
//                IsFilled = false
//            };
//            elements.Add(element);
//            SelectElement(element);
//            designCanvas.Invalidate();
//        }

//        private void AddCircleElement()
//        {
//            var element = new CircleElement
//            {
//                X = 250,
//                Y = 220,
//                Width = 100,
//                Height = 100,
//                LineWidth = 2,
//                IsFilled = false
//            };
//            elements.Add(element);
//            SelectElement(element);
//            designCanvas.Invalidate();
//        }

//        #endregion

//        #region Canvas Events

//        private void DesignCanvas_Paint(object sender, PaintEventArgs e)
//        {
//            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
//            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

//            // Draw all elements
//            foreach (var element in elements)
//            {
//                element.Draw(e.Graphics);
//            }

//            // Draw selection handles
//            if (selectedElement != null)
//            {
//                DrawSelectionHandles(e.Graphics, selectedElement);
//            }
//        }

//        private void DrawSelectionHandles(Graphics g, LabelElement element)
//        {
//            var rect = new Rectangle(element.X, element.Y, element.Width, element.Height);

//            // Draw selection border
//            using (var pen = new Pen(Color.Blue, 1) { DashStyle = DashStyle.Dash })
//            {
//                g.DrawRectangle(pen, rect);
//            }

//            // Draw resize handles
//            int handleSize = 6;
//            var handles = GetResizeHandles(rect, handleSize);

//            using (var brush = new SolidBrush(Color.White))
//            using (var pen = new Pen(Color.Blue, 1))
//            {
//                foreach (var handle in handles.Values)
//                {
//                    g.FillRectangle(brush, handle);
//                    g.DrawRectangle(pen, handle);
//                }
//            }
//        }

//        private Dictionary<ResizeHandle, Rectangle> GetResizeHandles(Rectangle rect, int size)
//        {
//            var handles = new Dictionary<ResizeHandle, Rectangle>();
//            int half = size / 2;

//            handles[ResizeHandle.TopLeft] = new Rectangle(rect.Left - half, rect.Top - half, size, size);
//            handles[ResizeHandle.TopCenter] = new Rectangle(rect.Left + rect.Width / 2 - half, rect.Top - half, size, size);
//            handles[ResizeHandle.TopRight] = new Rectangle(rect.Right - half, rect.Top - half, size, size);
//            handles[ResizeHandle.MiddleLeft] = new Rectangle(rect.Left - half, rect.Top + rect.Height / 2 - half, size, size);
//            handles[ResizeHandle.MiddleRight] = new Rectangle(rect.Right - half, rect.Top + rect.Height / 2 - half, size, size);
//            handles[ResizeHandle.BottomLeft] = new Rectangle(rect.Left - half, rect.Bottom - half, size, size);
//            handles[ResizeHandle.BottomCenter] = new Rectangle(rect.Left + rect.Width / 2 - half, rect.Bottom - half, size, size);
//            handles[ResizeHandle.BottomRight] = new Rectangle(rect.Right - half, rect.Bottom - half, size, size);

//            return handles;
//        }

//        private void DesignCanvas_MouseDown(object sender, MouseEventArgs e)
//        {
//            if (e.Button != MouseButtons.Left) return;

//            // Check if clicking on resize handle
//            if (selectedElement != null)
//            {
//                var rect = new Rectangle(selectedElement.X, selectedElement.Y, selectedElement.Width, selectedElement.Height);
//                var handles = GetResizeHandles(rect, 6);

//                foreach (var kvp in handles)
//                {
//                    if (kvp.Value.Contains(e.Location))
//                    {
//                        isResizing = true;
//                        activeHandle = kvp.Key;
//                        dragStartPoint = e.Location;
//                        return;
//                    }
//                }
//            }

//            // Check if clicking on an element
//            for (int i = elements.Count - 1; i >= 0; i--)
//            {
//                if (elements[i].HitTest(e.Location))
//                {
//                    SelectElement(elements[i]);
//                    isDragging = true;
//                    dragStartPoint = e.Location;
//                    return;
//                }
//            }

//            // Clicked on empty space
//            SelectElement(null);
//        }

//        private void DesignCanvas_MouseMove(object sender, MouseEventArgs e)
//        {
//            if (isDragging && selectedElement != null)
//            {
//                int dx = e.X - dragStartPoint.X;
//                int dy = e.Y - dragStartPoint.Y;

//                selectedElement.X += dx;
//                selectedElement.Y += dy;

//                dragStartPoint = e.Location;
//                designCanvas.Invalidate();
//            }
//            else if (isResizing && selectedElement != null)
//            {
//                int dx = e.X - dragStartPoint.X;
//                int dy = e.Y - dragStartPoint.Y;

//                ResizeElement(selectedElement, activeHandle, dx, dy);

//                dragStartPoint = e.Location;
//                designCanvas.Invalidate();
//            }
//            else if (selectedElement != null)
//            {
//                // Update cursor based on handle
//                var rect = new Rectangle(selectedElement.X, selectedElement.Y, selectedElement.Width, selectedElement.Height);
//                var handles = GetResizeHandles(rect, 6);

//                Cursor cursor = Cursors.Default;
//                foreach (var kvp in handles)
//                {
//                    if (kvp.Value.Contains(e.Location))
//                    {
//                        cursor = GetCursorForHandle(kvp.Key);
//                        break;
//                    }
//                }

//                if (rect.Contains(e.Location) && cursor == Cursors.Default)
//                {
//                    cursor = Cursors.SizeAll;
//                }

//                designCanvas.Cursor = cursor;
//            }
//        }

//        private void DesignCanvas_MouseUp(object sender, MouseEventArgs e)
//        {
//            isDragging = false;
//            isResizing = false;
//            activeHandle = ResizeHandle.None;
//        }

//        private void ResizeElement(LabelElement element, ResizeHandle handle, int dx, int dy)
//        {
//            switch (handle)
//            {
//                case ResizeHandle.TopLeft:
//                    element.X += dx;
//                    element.Y += dy;
//                    element.Width -= dx;
//                    element.Height -= dy;
//                    break;
//                case ResizeHandle.TopCenter:
//                    element.Y += dy;
//                    element.Height -= dy;
//                    break;
//                case ResizeHandle.TopRight:
//                    element.Y += dy;
//                    element.Width += dx;
//                    element.Height -= dy;
//                    break;
//                case ResizeHandle.MiddleLeft:
//                    element.X += dx;
//                    element.Width -= dx;
//                    break;
//                case ResizeHandle.MiddleRight:
//                    element.Width += dx;
//                    break;
//                case ResizeHandle.BottomLeft:
//                    element.X += dx;
//                    element.Width -= dx;
//                    element.Height += dy;
//                    break;
//                case ResizeHandle.BottomCenter:
//                    element.Height += dy;
//                    break;
//                case ResizeHandle.BottomRight:
//                    element.Width += dx;
//                    element.Height += dy;
//                    break;
//            }

//            // Ensure minimum size
//            if (element.Width < 10) element.Width = 10;
//            if (element.Height < 10) element.Height = 10;
//        }

//        private Cursor GetCursorForHandle(ResizeHandle handle)
//        {
//            switch (handle)
//            {
//                case ResizeHandle.TopLeft:
//                case ResizeHandle.BottomRight:
//                    return Cursors.SizeNWSE;
//                case ResizeHandle.TopRight:
//                case ResizeHandle.BottomLeft:
//                    return Cursors.SizeNESW;
//                case ResizeHandle.TopCenter:
//                case ResizeHandle.BottomCenter:
//                    return Cursors.SizeNS;
//                case ResizeHandle.MiddleLeft:
//                case ResizeHandle.MiddleRight:
//                    return Cursors.SizeWE;
//                default:
//                    return Cursors.Default;
//            }
//        }

//        #endregion

//        #region Selection and Properties

//        private void SelectElement(LabelElement element)
//        {
//            selectedElement = element;
//            UpdatePropertiesPanel();
//            designCanvas.Invalidate();
//        }

//        private void UpdatePropertiesPanel()
//        {
//            properties.Controls.Clear();

//            var propLabel = new Label
//            {
//                Text = "Properties",
//                Font = new Font("Segoe UI", 10, FontStyle.Bold),
//                Dock = DockStyle.Top,
//                Height = 30,
//                TextAlign = ContentAlignment.MiddleLeft
//            };
//            properties.Controls.Add(propLabel);

//            if (selectedElement == null)
//            {
//                var noSelection = new Label
//                {
//                    Text = "No element selected",
//                    Location = new Point(10, 40),
//                    AutoSize = true,
//                    ForeColor = Color.Gray
//                };
//                properties.Controls.Add(noSelection);
//                return;
//            }

//            int yPos = 40;

//            // Common properties
//            AddPropertyLabel("Position & Size", ref yPos);
//            AddPropertyTextBox("X:", selectedElement.X.ToString(), ref yPos, val => {
//                if (int.TryParse(val, out int x)) { selectedElement.X = x; designCanvas.Invalidate(); }
//            });
//            AddPropertyTextBox("Y:", selectedElement.Y.ToString(), ref yPos, val => {
//                if (int.TryParse(val, out int y)) { selectedElement.Y = y; designCanvas.Invalidate(); }
//            });
//            AddPropertyTextBox("Width:", selectedElement.Width.ToString(), ref yPos, val => {
//                if (int.TryParse(val, out int w) && w > 0) { selectedElement.Width = w; designCanvas.Invalidate(); }
//            });
//            AddPropertyTextBox("Height:", selectedElement.Height.ToString(), ref yPos, val => {
//                if (int.TryParse(val, out int h) && h > 0) { selectedElement.Height = h; designCanvas.Invalidate(); }
//            });

//            // Element-specific properties
//            if (selectedElement is TextElement textEl)
//            {
//                AddPropertyLabel("Text Properties", ref yPos);
//                AddPropertyTextBox("Text:", textEl.Text, ref yPos, val => {
//                    textEl.Text = val;
//                    designCanvas.Invalidate();
//                });
//                AddPropertyTextBox("Font Size:", textEl.FontSize.ToString(), ref yPos, val => {
//                    if (float.TryParse(val, out float size) && size > 0)
//                    {
//                        textEl.FontSize = size;
//                        designCanvas.Invalidate();
//                    }
//                });
//                AddPropertyCheckBox("Bold", textEl.FontBold, ref yPos, val => {
//                    textEl.FontBold = val;
//                    designCanvas.Invalidate();
//                });
//                AddPropertyCheckBox("Italic", textEl.FontItalic, ref yPos, val => {
//                    textEl.FontItalic = val;
//                    designCanvas.Invalidate();
//                });
//            }
//            else if (selectedElement is BarcodeElement bcEl)
//            {
//                AddPropertyLabel("Barcode Properties", ref yPos);
//                AddPropertyTextBox("Data:", bcEl.Data, ref yPos, val => {
//                    bcEl.Data = val;
//                    designCanvas.Invalidate();
//                });
//                AddPropertyComboBox("Type:", new[] { "CODE128", "CODE39", "EAN13", "QR" }, bcEl.BarcodeType, ref yPos, val => {
//                    bcEl.BarcodeType = val;
//                    designCanvas.Invalidate();
//                });
//            }

//            // Delete button
//            yPos += 20;
//            var deleteBtn = new Button
//            {
//                Text = "Delete Element",
//                Location = new Point(10, yPos),
//                Width = 220,
//                BackColor = Color.IndianRed,
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat
//            };
//            deleteBtn.Click += (s, e) => {
//                elements.Remove(selectedElement);
//                SelectElement(null);
//                designCanvas.Invalidate();
//            };
//            properties.Controls.Add(deleteBtn);
//        }

//        private void AddPropertyLabel(string text, ref int yPos)
//        {
//            var lbl = new Label
//            {
//                Text = text,
//                Location = new Point(10, yPos),
//                Width = 220,
//                Font = new Font("Segoe UI", 9, FontStyle.Bold)
//            };
//            properties.Controls.Add(lbl);
//            yPos += 25;
//        }

//        private void AddPropertyTextBox(string label, string value, ref int yPos, Action<string> onChange)
//        {
//            var lbl = new Label
//            {
//                Text = label,
//                Location = new Point(10, yPos),
//                Width = 80
//            };
//            properties.Controls.Add(lbl);

//            var txt = new TextBox
//            {
//                Text = value,
//                Location = new Point(95, yPos - 2),
//                Width = 140
//            };
//            txt.TextChanged += (s, e) => onChange(txt.Text);
//            properties.Controls.Add(txt);

//            yPos += 30;
//        }

//        private void AddPropertyCheckBox(string label, bool value, ref int yPos, Action<bool> onChange)
//        {
//            var chk = new CheckBox
//            {
//                Text = label,
//                Checked = value,
//                Location = new Point(10, yPos),
//                Width = 220
//            };
//            chk.CheckedChanged += (s, e) => onChange(chk.Checked);
//            properties.Controls.Add(chk);

//            yPos += 25;
//        }

//        private void AddPropertyComboBox(string label, string[] items, string value, ref int yPos, Action<string> onChange)
//        {
//            var lbl = new Label
//            {
//                Text = label,
//                Location = new Point(10, yPos),
//                Width = 80
//            };
//            properties.Controls.Add(lbl);

//            var cmb = new ComboBox
//            {
//                DropDownStyle = ComboBoxStyle.DropDownList,
//                Location = new Point(95, yPos - 2),
//                Width = 140
//            };
//            cmb.Items.AddRange(items);
//            cmb.SelectedItem = value;
//            cmb.SelectedIndexChanged += (s, e) => onChange(cmb.SelectedItem?.ToString());
//            properties.Controls.Add(cmb);

//            yPos += 30;
//        }

//        #endregion

//        #region File Operations

//        private string currentFileName = "";

//        private void NewLabel()
//        {
//            if (MessageBox.Show("Create new label? Unsaved changes will be lost.", "New Label",
//                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
//            {
//                elements.Clear();
//                selectedElement = null;
//                currentFileName = "";
//                designCanvas.Invalidate();
//                UpdatePropertiesPanel();
//            }
//        }

//        private void OpenLabel()
//        {
//            var ofd = new OpenFileDialog
//            {
//                Filter = "Label Files (*.lbl)|*.lbl|All Files (*.*)|*.*",
//                Title = "Open Label"
//            };

//            if (ofd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    var serializer = new XmlSerializer(typeof(List<LabelElement>),
//                        new Type[] { typeof(TextElement), typeof(BarcodeElement),
//                                   typeof(ImageElement), typeof(LineElement),
//                                   typeof(RectangleElement), typeof(CircleElement) });

//                    using (var stream = File.OpenRead(ofd.FileName))
//                    {
//                        elements = (List<LabelElement>)serializer.Deserialize(stream);
//                    }

//                    // Reload images
//                    foreach (var el in elements.OfType<ImageElement>())
//                    {
//                        if (!string.IsNullOrEmpty(el.ImagePath) && File.Exists(el.ImagePath))
//                        {
//                            el.Image = Image.FromFile(el.ImagePath);
//                        }
//                    }

//                    currentFileName = ofd.FileName;
//                    selectedElement = null;
//                    designCanvas.Invalidate();
//                    UpdatePropertiesPanel();

//                    MessageBox.Show("Label loaded successfully!", "Success",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error loading label: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void SaveLabel()
//        {
//            if (string.IsNullOrEmpty(currentFileName))
//            {
//                SaveLabelAs();
//            }
//            else
//            {
//                SaveLabelToFile(currentFileName);
//            }
//        }

//        private void SaveLabelAs()
//        {
//            var sfd = new SaveFileDialog
//            {
//                Filter = "Label Files (*.lbl)|*.lbl|All Files (*.*)|*.*",
//                Title = "Save Label",
//                DefaultExt = "lbl"
//            };

//            if (sfd.ShowDialog() == DialogResult.OK)
//            {
//                currentFileName = sfd.FileName;
//                SaveLabelToFile(currentFileName);
//            }
//        }

//        private void SaveLabelToFile(string fileName)
//        {
//            try
//            {
//                var serializer = new XmlSerializer(typeof(List<LabelElement>),
//                    new Type[] { typeof(TextElement), typeof(BarcodeElement),
//                               typeof(ImageElement), typeof(LineElement),
//                               typeof(RectangleElement), typeof(CircleElement) });

//                using (var stream = File.Create(fileName))
//                {
//                    serializer.Serialize(stream, elements);
//                }

//                MessageBox.Show("Label saved successfully!", "Success",
//                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error saving label: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        #endregion

//        #region ZPL Export

//        private void ExportToZPL()
//        {
//            var sfd = new SaveFileDialog
//            {
//                Filter = "ZPL Files (*.zpl)|*.zpl|Text Files (*.txt)|*.txt",
//                Title = "Export to ZPL",
//                DefaultExt = "zpl"
//            };

//            if (sfd.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    string zpl = GenerateZPL();
//                    File.WriteAllText(sfd.FileName, zpl);

//                    MessageBox.Show("ZPL exported successfully!", "Success",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error exporting ZPL: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private string GenerateZPL()
//        {
//            var zpl = new System.Text.StringBuilder();

//            // ZPL Header
//            zpl.AppendLine("^XA"); // Start format

//            // Convert pixels to dots (203 DPI standard)
//            double dpiRatio = 203.0 / 96.0; // Convert from screen DPI to printer DPI

//            foreach (var element in elements)
//            {
//                int x = (int)(element.X * dpiRatio);
//                int y = (int)(element.Y * dpiRatio);
//                int w = (int)(element.Width * dpiRatio);
//                int h = (int)(element.Height * dpiRatio);

//                if (element is TextElement textEl)
//                {
//                    zpl.AppendLine($"^FO{x},{y}"); // Field Origin

//                    // Font selection (A-Z, 0=scalable)
//                    int fontSize = (int)(textEl.FontSize * dpiRatio);
//                    zpl.AppendLine($"^A0N,{fontSize},{fontSize}"); // Font
//                    zpl.AppendLine($"^FD{textEl.Text}^FS"); // Field Data
//                }
//                else if (element is BarcodeElement bcEl)
//                {
//                    zpl.AppendLine($"^FO{x},{y}");

//                    switch (bcEl.BarcodeType)
//                    {
//                        case "CODE128":
//                            zpl.AppendLine($"^BCN,{h},N,N,N"); // Code 128
//                            break;
//                        case "CODE39":
//                            zpl.AppendLine($"^B3N,N,{h},N,N"); // Code 39
//                            break;
//                        case "EAN13":
//                            zpl.AppendLine($"^BEN,{h},N,N"); // EAN-13
//                            break;
//                        case "QR":
//                            zpl.AppendLine($"^BQN,2,4"); // QR Code
//                            break;
//                    }

//                    zpl.AppendLine($"^FD{bcEl.Data}^FS");
//                }
//                else if (element is LineElement)
//                {
//                    zpl.AppendLine($"^FO{x},{y}");
//                    zpl.AppendLine($"^GB{w},{h},2^FS"); // Graphic Box
//                }
//                else if (element is RectangleElement rectEl)
//                {
//                    zpl.AppendLine($"^FO{x},{y}");
//                    int thickness = rectEl.IsFilled ? h : 2;
//                    zpl.AppendLine($"^GB{w},{h},{thickness}^FS");
//                }
//                else if (element is CircleElement)
//                {
//                    zpl.AppendLine($"^FO{x},{y}");
//                    zpl.AppendLine($"^GC{w},2^FS"); // Graphic Circle
//                }
//            }

//            zpl.AppendLine("^XZ"); // End format

//            return zpl.ToString();
//        }

//        #endregion

//        #region Printing

//        private void LoadPrinters()
//        {
//            // Load available printers
//            foreach (string printer in PrinterSettings.InstalledPrinters)
//            {
//                if (string.IsNullOrEmpty(printerName))
//                {
//                    printerName = printer;
//                }
//            }
//        }

//        private void ShowPrinterSettings()
//        {
//            var form = new Form
//            {
//                Text = "Printer Settings",
//                Size = new Size(400, 300),
//                StartPosition = FormStartPosition.CenterParent,
//                FormBorderStyle = FormBorderStyle.FixedDialog,
//                MaximizeBox = false,
//                MinimizeBox = false
//            };

//            var lblPrinter = new Label
//            {
//                Text = "Select Printer:",
//                Location = new Point(20, 20),
//                AutoSize = true
//            };
//            form.Controls.Add(lblPrinter);

//            var cmbPrinter = new ComboBox
//            {
//                DropDownStyle = ComboBoxStyle.DropDownList,
//                Location = new Point(20, 45),
//                Width = 340
//            };

//            foreach (string printer in PrinterSettings.InstalledPrinters)
//            {
//                cmbPrinter.Items.Add(printer);
//            }
//            cmbPrinter.SelectedItem = printerName;
//            form.Controls.Add(cmbPrinter);

//            var lblWidth = new Label
//            {
//                Text = "Label Width (mm):",
//                Location = new Point(20, 90),
//                AutoSize = true
//            };
//            form.Controls.Add(lblWidth);

//            var txtWidth = new TextBox
//            {
//                Text = ((int)(labelWidth / 96.0 * 25.4)).ToString(),
//                Location = new Point(150, 87),
//                Width = 100
//            };
//            form.Controls.Add(txtWidth);

//            var lblHeight = new Label
//            {
//                Text = "Label Height (mm):",
//                Location = new Point(20, 125),
//                AutoSize = true
//            };
//            form.Controls.Add(lblHeight);

//            var txtHeight = new TextBox
//            {
//                Text = ((int)(labelHeight / 96.0 * 25.4)).ToString(),
//                Location = new Point(150, 122),
//                Width = 100
//            };
//            form.Controls.Add(txtHeight);

//            var btnOK = new Button
//            {
//                Text = "OK",
//                DialogResult = DialogResult.OK,
//                Location = new Point(190, 210),
//                Width = 80
//            };
//            form.Controls.Add(btnOK);

//            var btnCancel = new Button
//            {
//                Text = "Cancel",
//                DialogResult = DialogResult.Cancel,
//                Location = new Point(280, 210),
//                Width = 80
//            };
//            form.Controls.Add(btnCancel);

//            form.AcceptButton = btnOK;
//            form.CancelButton = btnCancel;

//            if (form.ShowDialog() == DialogResult.OK)
//            {
//                printerName = cmbPrinter.SelectedItem?.ToString();

//                if (int.TryParse(txtWidth.Text, out int w))
//                {
//                    labelWidth = (int)(w * 96.0 / 25.4);
//                }

//                if (int.TryParse(txtHeight.Text, out int h))
//                {
//                    labelHeight = (int)(h * 96.0 / 25.4);
//                }

//                designCanvas.Size = new Size(labelWidth, labelHeight);
//            }
//        }

//        private void ShowPrintPreview()
//        {
//            var ppd = new PrintPreviewDialog
//            {
//                Document = CreatePrintDocument(),
//                Width = 800,
//                Height = 600
//            };
//            ppd.ShowDialog();
//        }

//        private void PrintLabel()
//        {
//            var pd = CreatePrintDocument();

//            var dlg = new PrintDialog
//            {
//                Document = pd
//            };

//            if (dlg.ShowDialog() == DialogResult.OK)
//            {
//                try
//                {
//                    pd.Print();
//                    MessageBox.Show("Label printed successfully!", "Success",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show($"Error printing: {ex.Message}", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private PrintDocument CreatePrintDocument()
//        {
//            var pd = new PrintDocument();

//            if (!string.IsNullOrEmpty(printerName))
//            {
//                pd.PrinterSettings.PrinterName = printerName;
//            }

//            pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

//            // Set paper size to label size
//            var paperSize = new PaperSize("Label", labelWidth, labelHeight);
//            pd.DefaultPageSettings.PaperSize = paperSize;

//            pd.PrintPage += (sender, e) =>
//            {
//                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
//                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

//                foreach (var element in elements)
//                {
//                    element.Draw(e.Graphics);
//                }
//            };

//            return pd;
//        }

//        #endregion

//        #region Zoom

//        private float zoomLevel = 1.0f;

//        private void ZoomIn()
//        {
//            zoomLevel = Math.Min(zoomLevel + 0.1f, 3.0f);
//            ApplyZoom();
//        }

//        private void ZoomOut()
//        {
//            zoomLevel = Math.Max(zoomLevel - 0.1f, 0.3f);
//            ApplyZoom();
//        }

//        private void ZoomReset()
//        {
//            zoomLevel = 1.0f;
//            ApplyZoom();
//        }

//        private void ApplyZoom()
//        {
//            designCanvas.Size = new Size(
//                (int)(labelWidth * zoomLevel),
//                (int)(labelHeight * zoomLevel)
//            );
//            designCanvas.Invalidate();
//        }

//        #endregion
//    }
//}
//    #region Label Element Classes

//    public enum ResizeHandle
//    {
//        None,
//        TopLeft,
//        TopCenter,
//        TopRight,
//        MiddleLeft,
//        MiddleRight,
//        BottomLeft,
//        BottomCenter,
//        BottomRight
//    }

//    [Serializable]
//    [XmlInclude(typeof(TextElement))]
//    [XmlInclude(typeof(BarcodeElement))]
//    [XmlInclude(typeof(ImageElement))]
//    [XmlInclude(typeof(LineElement))]
//    [XmlInclude(typeof(RectangleElement))]
//    [XmlInclude(typeof(CircleElement))]
//    public abstract class LabelElement
//    {
//        public int X { get; set; }
//        public int Y { get; set; }
//        public int Width { get; set; }
//        public int Height { get; set; }

//        public abstract void Draw(Graphics g);

//        public virtual bool HitTest(Point point)
//        {
//            return new Rectangle(X, Y, Width, Height).Contains(point);
//        }
//    }

//    [Serializable]
//    public class TextElement : LabelElement
//    {
//        public string Text { get; set; } = "Text";
//        public string FontName { get; set; } = "Arial";
//        public float FontSize { get; set; } = 12;
//        public bool FontBold { get; set; }
//        public bool FontItalic { get; set; }

//        public override void Draw(Graphics g)
//        {
//            var style = FontStyle.Regular;
//            if (FontBold) style |= FontStyle.Bold;
//            if (FontItalic) style |= FontStyle.Italic;

//            using (var font = new Font(FontName, FontSize, style))
//            using (var brush = new SolidBrush(Color.Black))
//            {
//                var rect = new RectangleF(X, Y, Width, Height);
//                g.DrawString(Text, font, brush, rect);
//            }
//        }
//    }

//    [Serializable]
//    public class BarcodeElement : LabelElement
//    {
//        public string Data { get; set; } = "123456789";
//        public string BarcodeType { get; set; } = "CODE128";

//        public override void Draw(Graphics g)
//        {
//            // Simple barcode visualization
//            using (var brush = new SolidBrush(Color.Black))
//            using (var font = new Font("Arial", 8))
//            {
//                var rect = new Rectangle(X, Y, Width, Height - 20);

//                // Draw barcode bars (simplified)
//                int barWidth = Width / Data.Length;
//                for (int i = 0; i < Data.Length; i++)
//                {
//                    if (i % 2 == 0)
//                    {
//                        g.FillRectangle(brush, X + i * barWidth, Y, barWidth, Height - 20);
//                    }
//                }

//                // Draw data text
//                var textRect = new RectangleF(X, Y + Height - 18, Width, 18);
//                var sf = new StringFormat { Alignment = StringAlignment.Center };
//                g.DrawString(Data, font, brush, textRect, sf);

//                // Draw type label
//                using (var grayBrush = new SolidBrush(Color.Gray))
//                {
//                    var typeRect = new RectangleF(X, Y, Width, 12);
//                    g.DrawString(BarcodeType, new Font("Arial", 7), grayBrush, typeRect, sf);
//                }
//            }
//        }
//    }

//    [Serializable]
//    public class ImageElement : LabelElement
//    {
//        public string ImagePath { get; set; }

//        [XmlIgnore]
//        public Image Image { get; set; }

//        public override void Draw(Graphics g)
//        {
//            if (Image != null)
//            {
//                g.DrawImage(Image, new Rectangle(X, Y, Width, Height));
//            }
//            else
//            {
//                using (var brush = new SolidBrush(Color.LightGray))
//                using (var pen = new Pen(Color.Gray, 1) { DashStyle = DashStyle.Dash })
//                {
//                    g.FillRectangle(brush, X, Y, Width, Height);
//                    g.DrawRectangle(pen, X, Y, Width, Height);

//                    using (var font = new Font("Arial", 10))
//                    {
//                        var sf = new StringFormat
//                        {
//                            Alignment = StringAlignment.Center,
//                            LineAlignment = StringAlignment.Center
//                        };
//                        g.DrawString("Image", font, Brushes.DarkGray,
//                            new RectangleF(X, Y, Width, Height), sf);
//                    }
//                }
//            }
//        }
//    }

//    [Serializable]
//    public class LineElement : LabelElement
//    {
//        public int LineWidth { get; set; } = 2;

//        public override void Draw(Graphics g)
//        {
//            using (var pen = new Pen(Color.Black, LineWidth))
//            {
//                g.DrawLine(pen, X, Y, X + Width, Y + Height);
//            }
//        }
//    }

//    [Serializable]
//    public class RectangleElement : LabelElement
//    {
//        public int LineWidth { get; set; } = 2;
//        public bool IsFilled { get; set; }

//        public override void Draw(Graphics g)
//        {
//            if (IsFilled)
//            {
//                using (var brush = new SolidBrush(Color.Black))
//                {
//                    g.FillRectangle(brush, X, Y, Width, Height);
//                }
//            }
//            else
//            {
//                using (var pen = new Pen(Color.Black, LineWidth))
//                {
//                    g.DrawRectangle(pen, X, Y, Width, Height);
//                }
//            }
//        }
//    }

//    [Serializable]
//    public class CircleElement : LabelElement
//    {
//        public int LineWidth { get; set; } = 2;
//        public bool IsFilled { get; set; }

//        public override void Draw(Graphics g)
//        {
//            if (IsFilled)
//            {
//                using (var brush = new SolidBrush(Color.Black))
//                {
//                    g.FillEllipse(brush, X, Y, Width, Height);
//                }
//            }
//            else
//            {
//                using (var pen = new Pen(Color.Black, LineWidth))
//                {
//                    g.DrawEllipse(pen, X, Y, Width, Height);
//                }
//            }
//        }
//    }
//#endregion