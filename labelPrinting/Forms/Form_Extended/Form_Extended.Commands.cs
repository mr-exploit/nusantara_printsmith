using labelPrinting.Forms;
using labelPrinting.Model;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace labelPrinting
{
    /// <summary>
    /// Bertanggung jawab atas:
    /// - Undo / Redo
    /// - Copy / Cut / Paste / Duplicate
    /// </summary>
    public partial class Form_Extended
    {
        // ── Undo / Redo ───────────────────────────────────────────────────────
        private void Undo()
        {
            if (!commandManager.CanUndo) return;
            commandManager.Undo();
            designCanvas.Invalidate();
            UpdatePropertiesPanel();
        }

        private void Redo()
        {
            if (!commandManager.CanRedo) return;
            commandManager.Redo();
            designCanvas.Invalidate();
            UpdatePropertiesPanel();
        }

        // ── Copy ──────────────────────────────────────────────────────────────
        private void CopySelectedElement()
        {
            if (selectedElement == null)
            {
                MessageBox.Show("No element selected to copy.", "Copy",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClipboardManager.Copy(selectedElement);
            SetStatus($"Copied: {GetElementTypeName(selectedElement)}");
        }

        // ── Cut ───────────────────────────────────────────────────────────────
        private void CutSelectedElement()
        {
            if (selectedElement == null)
            {
                MessageBox.Show("No element selected to cut.", "Cut",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClipboardManager.Cut(selectedElement);
            elementToCut = selectedElement;
            designCanvas.Invalidate();
            SetStatus($"Cut: {GetElementTypeName(selectedElement)}");
        }

        // ── Paste ─────────────────────────────────────────────────────────────
        private void PasteElement()
        {
            if (!ClipboardManager.HasClipboardData())
            {
                MessageBox.Show("No element in clipboard to paste.", "Paste",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var pasted = ClipboardManager.Paste();
            if (pasted == null) return;

            // Jika ini operasi Cut, hapus elemen asli
            if (ClipboardManager.IsCutOperation() && elementToCut != null)
            {
                commandManager.ExecuteCommand(new RemoveElementCommand(elements, elementToCut));
                elementToCut = null;
            }

            commandManager.ExecuteCommand(new AddElementCommand(elements, pasted));
            SelectElement(pasted);
            designCanvas.Invalidate();
            SetStatus($"Pasted: {GetElementTypeName(pasted)}");
        }

        // ── Duplicate ─────────────────────────────────────────────────────────
        private void DuplicateSelectedElement()
        {
            if (selectedElement == null)
            {
                MessageBox.Show("No element selected to duplicate.", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClipboardManager.Copy(selectedElement);
            var duplicated = ClipboardManager.Paste();
            if (duplicated == null) return;

            commandManager.ExecuteCommand(new AddElementCommand(elements, duplicated));
            SelectElement(duplicated);
            designCanvas.Invalidate();
            SetStatus($"Duplicated: {GetElementTypeName(duplicated)}");
        }

        // zoom in / out
        private void ZoomIn()
        {
            zoomLevel = System.Math.Min(zoomLevel + 0.1f, 3.0f);
            ApplyZoom();
        }

        private void ZoomOut()
        {
            zoomLevel = System.Math.Max(zoomLevel - 0.1f, 0.3f);
            ApplyZoom();
        }

        private void ZoomReset()
        {
            zoomLevel = 1.0f;
            ApplyZoom();
        }

        private void ApplyZoom()
        {
            
            if (designCanvas == null) return;

            designCanvas.Size = new System.Drawing.Size(
                (int)(labelWidth * zoomLevel),
                (int)(labelHeight * zoomLevel));

            // Ruler ikut skala zoom
            if (rulerSettings != null)
                rulerSettings.ZoomFactor = zoomLevel;

            horizontalRuler?.Invalidate();
            verticalRuler?.Invalidate();

            // Karena pakai custom scrollbar
            RefreshCustomScrollbars();
            ApplyViewportScroll();

            designCanvas.Invalidate();

            if (statusStrip != null && statusStrip.Items.Count > 0)
                statusStrip.Items[0].Text = "Zoom: " + (int)(zoomLevel * 100) + "%";
        }

        //private void SetStatus(string v)
        //{
        //    if (statusStrip != null && statusStrip.Items.Count > 0)
        //        statusStrip.Items[0].Text = v;
        //}

        //private Rectangle GetSelectionBounds()
        //{
        //    if (selectedElements == null || selectedElements.Count == 0)
        //        return Rectangle.Empty;

        //    int left = int.MaxValue, top = int.MaxValue;
        //    int right = int.MinValue, bottom = int.MinValue;

        //    foreach (var el in selectedElements)
        //    {
        //        var r = GetElementRect(el);
        //        if (r.Left < left) left = r.Left;
        //        if (r.Top < top) top = r.Top;
        //        if (r.Right > right) right = r.Right;
        //        if (r.Bottom > bottom) bottom = r.Bottom;
        //    }

        //    return Rectangle.FromLTRB(left, top, right, bottom);
        //}

        private List<LabelElement> GetActiveSelection()
        {
            if (selectedElements != null && selectedElements.Count > 0)
                return new List<LabelElement>(selectedElements);

            if (selectedElement != null)
                return new List<LabelElement> { selectedElement };

            return new List<LabelElement>();
        }

        private void DeleteCurrentSelection()
        {
            var selection = GetActiveSelection();
            if (selection.Count == 0) return;

            // hapus dari belakang biar aman index command remove
            for (int i = selection.Count - 1; i >= 0; i--)
                commandManager.ExecuteCommand(new RemoveElementCommand(elements, selection[i]));

            SelectElement(null);
            designCanvas.Invalidate();
        }

        private void RotateSelection(float degree)
        {
            var selection = GetActiveSelection();
            if (selection.Count == 0)
            {
                MessageBox.Show("No element selected.", "Rotate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            commandManager.ExecuteCommand(new RotateElementsCommand(selection, degree));
            designCanvas.Invalidate();
            UpdatePropertiesPanel();
        }

        private void ShowRotateDialog()
        {
            using (var host = new Form())
            {
                host.Text = "Rotate";
                host.FormBorderStyle = FormBorderStyle.FixedDialog;
                host.StartPosition = FormStartPosition.CenterParent;
                host.MaximizeBox = false;
                host.MinimizeBox = false;
                host.ClientSize = new Size(208, 210);
                host.ShowInTaskbar = false;

                var rotateControl = new Form_Rotate { Dock = DockStyle.Fill };
                float selectedDegree = 0f;

                rotateControl.RotateSaved += d => selectedDegree = d;
                host.Controls.Add(rotateControl);

                if (host.ShowDialog(this) == DialogResult.OK)
                {
                    RotateSelection(selectedDegree);
                }
            }
        }
    }
}
