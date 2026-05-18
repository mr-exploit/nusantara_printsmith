using labelPrinting.Extensions;
using labelPrinting.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace labelPrinting
{
    /// <summary>
    /// Bertanggung jawab atas:
    /// - Setup canvas + ruler layout
    /// - Paint event canvas
    /// - Mouse interaction canvas (drag / resize)
    /// - Zoom
    /// - Ruler unit / visibility
    /// </summary>
    public partial class Form_Extended
    {
        // Tambahkan field di class Form_Extended (Canvas partial)
        private const int WorkspacePadding = 50;
        // ── Ruler settings ────────────────────────────────────────────────────
        private void InitializeRulerSettings()
        {
            rulerSettings = new RulerSettings
            {
                Unit      = RulerUnit.Millimeters,
                ShowRuler = true,
                DPI       = 96f
            };
        }

        private void InitializeRulers()
        {
            using (var g = this.CreateGraphics())
                rulerSettings.DPI = 96f;

            horizontalRuler = new RulerControl(RulerControl.RulerOrientation.Horizontal)
            {
                Settings = rulerSettings,
                CanvasOffset = designCanvas.Location.X
            };

            verticalRuler = new RulerControl(RulerControl.RulerOrientation.Vertical)
            {
                Settings = rulerSettings,
                CanvasOffset = designCanvas.Location.Y
            };
        }

        // ── Canvas + ruler layout ─────────────────────────────────────────────
        private void SetupCanvasWithRulers()
        {
            if (rulerSettings == null) InitializeRulerSettings();

            const int topGap = 50;
            int offset = rulerSettings.RulerThickness + 10;

            canvasContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray
            };

            var rulerCanvasPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                Padding = new Padding(0, topGap, 0, 0)
            };

            scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true, // pakai custom H/V scrollbar
                BackColor = Color.Gray,
                Padding = new Padding(rulerSettings.RulerThickness)
            };

            designCanvas.Size = new Size(labelWidth, labelHeight);
            designCanvas.BackColor = Color.White;
            designCanvas.BorderStyle = BorderStyle.FixedSingle;
            designCanvas.Location = new Point(offset + WorkspacePadding / 2, offset + WorkspacePadding / 2);
            designCanvas.Visible = true;

            canvasBaseLocation = designCanvas.Location;

            designCanvas.Paint -= DesignCanvas_Paint;
            designCanvas.MouseDown -= DesignCanvas_MouseDown;
            designCanvas.MouseMove -= DesignCanvas_MouseMove;
            designCanvas.MouseUp -= DesignCanvas_MouseUp;

            designCanvas.Paint += DesignCanvas_Paint;
            designCanvas.MouseDown += DesignCanvas_MouseDown;
            designCanvas.MouseMove += DesignCanvas_MouseMove;
            designCanvas.MouseUp += DesignCanvas_MouseUp;

            InitializeRulers();
            //horizontalRuler.CanvasOffset = canvasBaseLocation.X;
            //verticalRuler.CanvasOffset = canvasBaseLocation.Y;
            UpdateRulerOrigin();
            // custom scrollbar
            hScrollBarCanvas = new HScrollBar
            {
                Dock = DockStyle.Bottom,
                SmallChange = 20
            };
            vScrollBarCanvas = new VScrollBar
            {
                Dock = DockStyle.Right,
                SmallChange = 20
            };

            hScrollBarCanvas.ValueChanged += (s, e) => ApplyViewportScroll();
            vScrollBarCanvas.ValueChanged += (s, e) => ApplyViewportScroll();

            // mouse wheel support
            scrollPanel.MouseWheel += CanvasMouseWheel;
            designCanvas.MouseWheel += CanvasMouseWheel;
            scrollPanel.MouseEnter += (s, e) => scrollPanel.Focus();
            designCanvas.MouseEnter += (s, e) => scrollPanel.Focus();

            scrollPanel.Resize += (s, e) => RefreshCustomScrollbars();

            scrollPanel.Controls.Add(designCanvas);
            rulerCanvasPanel.Controls.Add(scrollPanel);
            rulerCanvasPanel.Controls.Add(vScrollBarCanvas);
            rulerCanvasPanel.Controls.Add(hScrollBarCanvas);
            rulerCanvasPanel.Controls.Add(verticalRuler);
            rulerCanvasPanel.Controls.Add(horizontalRuler);

            canvasContainer.Controls.Add(rulerCanvasPanel);
            this.Controls.Add(canvasContainer);

            RefreshCustomScrollbars();
            ApplyViewportScroll();
        }

        private void RefreshCustomScrollbars()
        {
            if (scrollPanel == null || designCanvas == null) return;

            int contentWidth = canvasBaseLocation.X + designCanvas.Width + WorkspacePadding;
            int contentHeight = canvasBaseLocation.Y + designCanvas.Height + WorkspacePadding;

            int maxX = Math.Max(0, contentWidth - scrollPanel.ClientSize.Width);
            int maxY = Math.Max(0, contentHeight - scrollPanel.ClientSize.Height);

            hScrollBarCanvas.LargeChange = Math.Max(1, scrollPanel.ClientSize.Width);
            vScrollBarCanvas.LargeChange = Math.Max(1, scrollPanel.ClientSize.Height);

            hScrollBarCanvas.Maximum = maxX + hScrollBarCanvas.LargeChange - 1;
            vScrollBarCanvas.Maximum = maxY + vScrollBarCanvas.LargeChange - 1;

            if (hScrollBarCanvas.Value > maxX) hScrollBarCanvas.Value = maxX;
            if (vScrollBarCanvas.Value > maxY) vScrollBarCanvas.Value = maxY;
        }

        private void ApplyViewportScroll()
        {
            if (designCanvas == null) return;

            int sx = hScrollBarCanvas != null ? hScrollBarCanvas.Value : 0;
            int sy = vScrollBarCanvas != null ? vScrollBarCanvas.Value : 0;

            designCanvas.Location = new Point(canvasBaseLocation.X - sx, canvasBaseLocation.Y - sy);

            if (horizontalRuler != null) horizontalRuler.ScrollOffset = sx;
            if (verticalRuler != null) verticalRuler.ScrollOffset = sy;

            UpdateRulerOrigin();
        }

        private void CanvasMouseWheel(object sender, MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) != Keys.Control) return;
            // 120 = 1 notch wheel standar
            int notches = e.Delta / SystemInformation.MouseWheelScrollDelta;

            if (notches > 0)
            {
                for (int i = 0; i < notches; i++)
                    ZoomIn();
            }
            else if (notches < 0)
            {
                for (int i = 0; i < -notches; i++)
                    ZoomOut();
            }
        }

        //private void UpdateScrollWorkspace()
        //{
        //    if (scrollPanel == null || designCanvas == null) return;

        //    // Virtual area lebih besar dari canvas + padding, supaya scrollbar tersedia
        //    int virtualWidth = Math.Max(designCanvas.Right + WorkspacePadding, scrollPanel.ClientSize.Width + 1);
        //    int virtualHeight = Math.Max(designCanvas.Bottom + WorkspacePadding, scrollPanel.ClientSize.Height + 1);

        //    scrollPanel.AutoScrollMinSize = new Size(virtualWidth, virtualHeight);
        //}
        private void UpdateScrollWorkspace()
        {
            if (scrollPanel == null || designCanvas == null) return;

            // Batasi lebar layout abu-abu
            int virtualWidth = canvasBaseLocation.X + designCanvas.Width + WorkspacePadding;
            int virtualHeight = canvasBaseLocation.Y + designCanvas.Height + WorkspacePadding;

            scrollPanel.AutoScrollMinSize = new Size(virtualWidth, virtualHeight);
        }
        private void SyncRulersToScroll()
        {
            if (horizontalRuler != null)
                horizontalRuler.ScrollOffset = -scrollPanel.AutoScrollPosition.X;
            if (verticalRuler != null)
                verticalRuler.ScrollOffset = -scrollPanel.AutoScrollPosition.Y;
        }

        // ── Ruler menu & toolbar items ────────────────────────────────────────
        private void AddRulerMenuItems()
        {
            ToolStripMenuItem viewMenu = FindViewMenu();
            if (viewMenu == null) return;

            viewMenu.DropDownItems.Add(new ToolStripSeparator());

            showRulerMenuItem = new ToolStripMenuItem("Show &Ruler")
            {
                Checked      = true,
                CheckOnClick = true,
                ShortcutKeys = Keys.Control | Keys.R
            };
            showRulerMenuItem.Click += (s, e) => ToggleRulerVisibility();
            viewMenu.DropDownItems.Add(showRulerMenuItem);

            var rulerUnitMenu = new ToolStripMenuItem("Ruler &Unit");

            var mmItem = new ToolStripMenuItem("Millimeters (mm)") { Tag = RulerUnit.Millimeters, Checked = true };
            var cmItem = new ToolStripMenuItem("Centimeters (cm)") { Tag = RulerUnit.Centimeters };
            var inItem = new ToolStripMenuItem("Inches (in)")      { Tag = RulerUnit.Inches };
            var pxItem = new ToolStripMenuItem("Pixels (px)")      { Tag = RulerUnit.Pixels };

            EventHandler unitClick = (s, e) =>
            {
                if ((s as ToolStripMenuItem)?.Tag is RulerUnit unit)
                {
                    ChangeRulerUnit(unit);
                    mmItem.Checked = unit == RulerUnit.Millimeters;
                    cmItem.Checked = unit == RulerUnit.Centimeters;
                    inItem.Checked = unit == RulerUnit.Inches;
                    pxItem.Checked = unit == RulerUnit.Pixels;
                }
            };

            mmItem.Click += unitClick; cmItem.Click += unitClick;
            inItem.Click += unitClick; pxItem.Click += unitClick;

            rulerUnitMenu.DropDownItems.AddRange(new ToolStripItem[] { mmItem, cmItem, inItem, pxItem });
            viewMenu.DropDownItems.Add(rulerUnitMenu);
        }

        private void AddRulerToolbarItems()
        {
            if (toolStrip1 == null) return;

            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(new ToolStripLabel("Unit:"));

            rulerUnitComboBox = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
            rulerUnitComboBox.Items.AddRange(new object[] { "mm", "cm", "inch", "px" });
            rulerUnitComboBox.SelectedIndex = 0;
            rulerUnitComboBox.SelectedIndexChanged += (s, e) =>
            {
                RulerUnit[] units = { RulerUnit.Millimeters, RulerUnit.Centimeters, RulerUnit.Inches, RulerUnit.Pixels };
                if (rulerUnitComboBox.SelectedIndex >= 0)
                    ChangeRulerUnit(units[rulerUnitComboBox.SelectedIndex]);
            };
            toolStrip1.Items.Add(rulerUnitComboBox);

            var toggleBtn = new ToolStripButton
            {
                Text           = "📏",
                ToolTipText    = "Toggle Ruler (Ctrl+R)",
                DisplayStyle   = ToolStripItemDisplayStyle.Text
            };
            toggleBtn.Click += (s, e) => ToggleRulerVisibility();
            toolStrip1.Items.Add(toggleBtn);
        }

        private ToolStripMenuItem FindViewMenu()
        {
            foreach (ToolStripItem item in menuStrip1.Items)
                if (item is ToolStripMenuItem mi && (mi.Text == "&View" || mi.Text == "View"))
                    return mi;
            return null;
        }

        // ── Ruler helpers ─────────────────────────────────────────────────────
        private void ChangeRulerUnit(RulerUnit unit)
        {
            if (rulerSettings == null) return;
            rulerSettings.Unit = unit;
            horizontalRuler?.Invalidate();
            verticalRuler?.Invalidate();
            SetStatus($"Ruler unit: {rulerSettings.GetUnitLabel()}");
        }
        private void UpdateRulerOrigin()
        {
            if (scrollPanel == null) return;

            // Tambahkan padding scroll panel supaya origin ruler pas di tepi panel putih
            int padX = scrollPanel.Padding.Left;
            int padY = scrollPanel.Padding.Top;

            if (horizontalRuler != null)
            {
                horizontalRuler.CanvasOffset = canvasBaseLocation.X + padY;
                horizontalRuler.CanvasLength = designCanvas.Width; // Batasi tick di sepanjang lebar kanvas
            }

            if (verticalRuler != null)
            {
                verticalRuler.CanvasOffset = canvasBaseLocation.Y; 
                verticalRuler.CanvasLength = designCanvas.Height; // Batasi tick di sepanjang tinggi kanvas
            }
        }

        // GANTI method ini (jangan throw lagi)
        private void SetStatus(string v)
        {
            if (statusStrip != null && statusStrip.Items.Count > 0)
                statusStrip.Items[0].Text = v;
        }

        // TAMBAHKAN helper ini
        private Rectangle GetSelectionBounds()
        {
            if (selectedElements == null || selectedElements.Count == 0)
                return Rectangle.Empty;

            int left = int.MaxValue, top = int.MaxValue;
            int right = int.MinValue, bottom = int.MinValue;

            foreach (var el in selectedElements)
            {
                var r = GetElementRect(el);
                if (r.Left < left) left = r.Left;
                if (r.Top < top) top = r.Top;
                if (r.Right > right) right = r.Right;
                if (r.Bottom > bottom) bottom = r.Bottom;
            }

            return Rectangle.FromLTRB(left, top, right, bottom);
        }

        private void ToggleRulerVisibility()
        {
            if (rulerSettings == null) return;
            rulerSettings.ShowRuler = !rulerSettings.ShowRuler;
            if (horizontalRuler != null) horizontalRuler.Visible = rulerSettings.ShowRuler;
            if (verticalRuler   != null) verticalRuler.Visible   = rulerSettings.ShowRuler;
            if (showRulerMenuItem != null) showRulerMenuItem.Checked = rulerSettings.ShowRuler;
        }

        // ── Canvas paint ──────────────────────────────────────────────────────
        private void DesignCanvas_Paint(object sender, PaintEventArgs e)
        {
            /// sementara di paint dulu, biar gak ribet passing data source ke element
            //ApplyDataSourcesToElements();

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            var state = e.Graphics.Save();
            e.Graphics.ScaleTransform(zoomLevel, zoomLevel);

            foreach (var element in elements)
                DrawElementWithRotation(e.Graphics, element);

            if (selectedElements.Count > 1)
            {
                foreach (var el in selectedElements)
                    DrawSelectionHandles(e.Graphics, el);

                var groupRect = GetSelectionBounds();
                if (!groupRect.IsEmpty)
                {
                    //using (var p = new Pen(Color.DodgerBlue, 1) { DashStyle = DashStyle.Dash })
                    //    e.Graphics.DrawRectangle(p, groupRect);
                    if (currentLabelSettings != null)
                    {
                        int ml = currentLabelSettings.GetMarginLeftInPixels();
                        int mr = currentLabelSettings.GetMarginRightInPixels();
                        int mt = currentLabelSettings.GetMarginTopInPixels();
                        int mb = currentLabelSettings.GetMarginBottomInPixels();

                        var marginRect = Rectangle.FromLTRB(
                            ml,
                            mt,
                            Math.Max(ml + 1, designCanvas.Width - mr),
                            Math.Max(mt + 1, designCanvas.Height - mb));

                        using (var p = new Pen(Color.DodgerBlue, 1) { DashStyle = DashStyle.Dash })
                        {
                            e.Graphics.DrawRectangle(p, marginRect);
                        }
                    }
                }
            }
            else if (selectedElement != null)
            {
                DrawSelectionHandles(e.Graphics, selectedElement);
            }

            if (isMarqueeSelecting && marqueeRect.Width > 0 && marqueeRect.Height > 0)
            {
                using (var b = new SolidBrush(Color.FromArgb(40, Color.DodgerBlue)))
                using (var p = new Pen(Color.DodgerBlue, 1) { DashStyle = DashStyle.Dash })
                {
                    e.Graphics.FillRectangle(b, marqueeRect);
                    e.Graphics.DrawRectangle(p, marqueeRect);
                }
            }

            e.Graphics.Restore(state);
        }

        private void DrawSelectionHandles(Graphics g, LabelElement element)
        {
        var rect = new Rectangle(element.X, element.Y, element.Width, element.Height);

        using (var pen = new Pen(Color.Blue, 1) { DashStyle = DashStyle.Dash })
            g.DrawRectangle(pen, rect);

        int handleSize = 6;
        using (var brush = new SolidBrush(Color.White))
        using (var pen = new Pen(Color.Blue, 1))
        {
            foreach (var handle in GetResizeHandles(rect, handleSize).Values)
            {
                g.FillRectangle(brush, handle);
                g.DrawRectangle(pen, handle);
            }
        }
    }

        // ── Mouse events ──────────────────────────────────────────────────────
        private void DesignCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            bool ctrl = (ModifierKeys & Keys.Control) == Keys.Control;
            Point modelPt = ToModelPoint(e.Location);

            if (selectedElement != null && selectedElements.Count == 1)
            {
                elementStartPos = new Point(selectedElement.X, selectedElement.Y);
                elementStartSize = new Size(selectedElement.Width, selectedElement.Height);

                var handles = GetResizeHandles(
                    new Rectangle(selectedElement.X, selectedElement.Y, selectedElement.Width, selectedElement.Height), 6);

                foreach (var kvp in handles)
                {
                    if (kvp.Value.Contains(modelPt))
                    {
                        isResizing = true;
                        activeHandle = kvp.Key;
                        dragStartPoint = modelPt;
                        return;
                    }
                }
            }

            LabelElement hit = null;
            for (int i = elements.Count - 1; i >= 0; i--)
            {
                if (HitTestElement(elements[i], modelPt))
                {
                    hit = elements[i];
                    break;
                }
            }

            if (hit != null)
            {
                if (ctrl)
                {
                    var next = new List<LabelElement>(selectedElements);
                    if (next.Contains(hit)) next.Remove(hit);
                    else next.Add(hit);
                    SetSelection(next);
                }
                else
                {
                    if (hit.GroupId.HasValue)
                        SetSelection(elements.Where(x => x.GroupId == hit.GroupId).ToList());
                    else
                        SetSelection(new List<LabelElement> { hit });
                }

                dragStartPoint = modelPt;
                dragStartPositions.Clear();
                foreach (var el in selectedElements)
                    dragStartPositions[el] = new Point(el.X, el.Y);

                isDragging = selectedElements.Count > 0;
                return;
            }

            if (!ctrl) SetSelection(new List<LabelElement>());
            isMarqueeSelecting = true;
            marqueeStartPoint = modelPt;
            marqueeRect = Rectangle.Empty;
        }

        private void DesignCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point modelPt = ToModelPoint(e.Location);

            if (isDragging && selectedElements.Count > 0)
            {
                int dx = modelPt.X - dragStartPoint.X;
                int dy = modelPt.Y - dragStartPoint.Y;

                foreach (var el in selectedElements)
                {
                    el.X += dx;
                    el.Y += dy;
                }

                dragStartPoint = modelPt;
                designCanvas.Invalidate();
                return;
            }

            if (isResizing && selectedElement != null)
            {
                ResizeElement(selectedElement, activeHandle, modelPt.X - dragStartPoint.X, modelPt.Y - dragStartPoint.Y);
                dragStartPoint = modelPt;
                designCanvas.Invalidate();
                return;
            }

            if (isMarqueeSelecting)
            {
                marqueeRect = NormalizeRect(marqueeStartPoint, modelPt);
                SetSelection(elements.Where(x => marqueeRect.IntersectsWith(new Rectangle(x.X, x.Y, x.Width, x.Height))).ToList());
                return;
            }

            if (selectedElement != null && selectedElements.Count == 1)
                designCanvas.Cursor = GetCursorAtPoint(modelPt);
            else
                designCanvas.Cursor = Cursors.Default;
        }

        private void DesignCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDragging && selectedElements.Count > 0)
            {
                foreach (var el in selectedElements)
                {
                    Point oldPos;
                    if (!dragStartPositions.TryGetValue(el, out oldPos)) continue;

                    if (oldPos.X != el.X || oldPos.Y != el.Y)
                    {
                        commandManager.ExecuteCommand(new MoveElementCommand(
                            el, oldPos.X, oldPos.Y, el.X, el.Y));
                    }
                }
            }
            else if (isResizing && selectedElement != null)
            {
                commandManager.ExecuteCommand(new ResizeElementCommand(
                    selectedElement,
                    elementStartPos.X, elementStartPos.Y,
                    elementStartSize.Width, elementStartSize.Height,
                    selectedElement.X, selectedElement.Y,
                    selectedElement.Width, selectedElement.Height));
            }

            isDragging = false;
            isResizing = false;
            isMarqueeSelecting = false;
            activeHandle = ResizeHandle.None;
            marqueeRect = Rectangle.Empty;

            designCanvas.Invalidate();
        }

        // tambahkan helper + action group/ungroup
        private Rectangle NormalizeRect(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p2.X - p1.X);
            int h = Math.Abs(p2.Y - p1.Y);
            return new Rectangle(x, y, w, h);
        }

        private void GroupSelectedElements()
        {
            if (selectedElements == null || selectedElements.Count < 2)
            {
                MessageBox.Show("Pilih minimal 2 elemen untuk group.", "Group",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            commandManager.ExecuteCommand(new GroupElementsCommand(new List<LabelElement>(selectedElements)));
            designCanvas.Invalidate();
            SetStatus("Elements grouped.");
        }

        private void UngroupSelectedElements()
        {
            if (selectedElements == null || selectedElements.Count == 0)
            {
                MessageBox.Show("Pilih elemen group yang ingin di-ungroup.", "Ungroup",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var targets = selectedElements
                .Where(x => x.GroupId.HasValue)
                .ToList();

            if (targets.Count == 0)
            {
                MessageBox.Show("Tidak ada group pada selection saat ini.", "Ungroup",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            commandManager.ExecuteCommand(new UngroupElementsCommand(targets));
            designCanvas.Invalidate();
            SetStatus("Elements ungrouped.");
        }

        private Rectangle GetElementRect(LabelElement el)
        {
            int x = Math.Min(el.X, el.X + el.Width);
            int y = Math.Min(el.Y, el.Y + el.Height);
            int w = Math.Abs(el.Width);
            int h = Math.Abs(el.Height);

            // supaya garis horizontal (height=0) tetap punya area handle
            if (w < 1) w = 1;
            if (h < 1) h = 1;

            return new Rectangle(x, y, w, h);
        }

        private Dictionary<ResizeHandle, Rectangle> GetResizeHandles(Rectangle rect, int size)
        {
            int half = size / 2;
            return new Dictionary<ResizeHandle, Rectangle>
            {
                [ResizeHandle.TopLeft]      = new Rectangle(rect.Left - half,              rect.Top - half,               size, size),
                [ResizeHandle.TopCenter]    = new Rectangle(rect.Left + rect.Width/2-half, rect.Top - half,               size, size),
                [ResizeHandle.TopRight]     = new Rectangle(rect.Right - half,             rect.Top - half,               size, size),
                [ResizeHandle.MiddleLeft]   = new Rectangle(rect.Left - half,              rect.Top + rect.Height/2-half, size, size),
                [ResizeHandle.MiddleRight]  = new Rectangle(rect.Right - half,             rect.Top + rect.Height/2-half, size, size),
                [ResizeHandle.BottomLeft]   = new Rectangle(rect.Left - half,              rect.Bottom - half,            size, size),
                [ResizeHandle.BottomCenter] = new Rectangle(rect.Left + rect.Width/2-half, rect.Bottom - half,            size, size),
                [ResizeHandle.BottomRight]  = new Rectangle(rect.Right - half,             rect.Bottom - half,            size, size),
            };
        }

        private void ResizeElement(LabelElement el, ResizeHandle handle, int dx, int dy)
        {
            // khusus garis: tetap horizontal
            if (el is LineElement)
            {
                const int minLength = 10;

                switch (handle)
                {
                    case ResizeHandle.TopLeft:
                    case ResizeHandle.MiddleLeft:
                    case ResizeHandle.BottomLeft:
                        el.X += dx;
                        el.Width -= dx;
                        break;

                    case ResizeHandle.TopRight:
                    case ResizeHandle.MiddleRight:
                    case ResizeHandle.BottomRight:
                        el.Width += dx;
                        break;

                    case ResizeHandle.TopCenter:
                    case ResizeHandle.BottomCenter:
                        el.Y += dy;
                        break;
                }

                if (el.Width < 0)
                {
                    el.X += el.Width;
                    el.Width = Math.Abs(el.Width);
                }

                if (el.Width < minLength) el.Width = minLength;
                el.Height = 0;
                return;
            }

            // default untuk elemen lain
            switch (handle)
            {
                case ResizeHandle.TopLeft:     el.X += dx; el.Y += dy; el.Width -= dx; el.Height -= dy; break;
                case ResizeHandle.TopCenter:              el.Y += dy;                  el.Height -= dy; break;
                case ResizeHandle.TopRight:               el.Y += dy; el.Width += dx;  el.Height -= dy; break;
                case ResizeHandle.MiddleLeft:  el.X += dx;             el.Width -= dx;                  break;
                case ResizeHandle.MiddleRight:                          el.Width += dx;                  break;
                case ResizeHandle.BottomLeft:  el.X += dx;             el.Width -= dx; el.Height += dy; break;
                case ResizeHandle.BottomCenter:                                         el.Height += dy; break;
                case ResizeHandle.BottomRight:                          el.Width += dx; el.Height += dy; break;
            }

            if (el.Width < 10) el.Width = 10;
            if (el.Height < 10) el.Height = 10;
        }

        private Cursor GetCursorAtPoint(Point pt)
        {
            if (selectedElement == null) return Cursors.Default;

            var rect = GetElementRect(selectedElement);
            var handles = GetResizeHandles(rect, 6);

            foreach (var kvp in handles)
            {
                if (kvp.Value.Contains(pt))
                    return GetCursorForHandle(kvp.Key);
            }

            return rect.Contains(pt) ? Cursors.SizeAll : Cursors.Default;
        }

        private Cursor GetCursorForHandle(ResizeHandle handle)
        {
            switch (handle)
            {
                case ResizeHandle.TopLeft:
                case ResizeHandle.BottomRight:  return Cursors.SizeNWSE;
                case ResizeHandle.TopRight:
                case ResizeHandle.BottomLeft:   return Cursors.SizeNESW;
                case ResizeHandle.TopCenter:
                case ResizeHandle.BottomCenter: return Cursors.SizeNS;
                case ResizeHandle.MiddleLeft:
                case ResizeHandle.MiddleRight:  return Cursors.SizeWE;
                default:                        return Cursors.Default;
            }
        }

        private void DrawElementWithRotation(Graphics g, LabelElement element)
        {
            if (Math.Abs(element.RotationAngle) < 0.01f)
            {
                element.Draw(g);
                return;
            }

            var state = g.Save();
            var rect = GetElementRect(element);
            float cx = rect.Left + rect.Width / 2f;
            float cy = rect.Top + rect.Height / 2f;

            g.TranslateTransform(cx, cy);
            g.RotateTransform(element.RotationAngle);
            g.TranslateTransform(-cx, -cy);

            element.Draw(g);
            g.Restore(state);
        }

        private bool HitTestElement(LabelElement element, Point point)
        {
            if (Math.Abs(element.RotationAngle) < 0.01f)
                return element.HitTest(point);

            var rect = GetElementRect(element);
            float cx = rect.Left + rect.Width / 2f;
            float cy = rect.Top + rect.Height / 2f;

            using (var m = new Matrix())
            {
                m.RotateAt(-element.RotationAngle, new PointF(cx, cy));
                var pts = new[] { new PointF(point.X, point.Y) };
                m.TransformPoints(pts);

                var p = Point.Round(pts[0]);
                return element.HitTest(p);
            }
        }

        /// update canvas to zoom in and zoom out
        private Point ToModelPoint(Point viewPoint)
        {
            if (zoomLevel <= 0f || Math.Abs(zoomLevel - 1f) < 0.0001f)
                return viewPoint;

            return new Point(
                (int)Math.Round(viewPoint.X / zoomLevel),
                (int)Math.Round(viewPoint.Y / zoomLevel));
        }
    }
}
