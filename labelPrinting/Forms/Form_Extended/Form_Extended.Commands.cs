using labelPrinting.Forms;
using labelPrinting.Model;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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
        // Simpan instance ke level class jika mau mencegah multi-dialog
        private Form rotateDialogHost;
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

            designCanvas.Size = new Size(
                (int)(labelWidth * zoomLevel),
                (int)(labelHeight * zoomLevel));

            // Ruler ikut skala zoom
            if (rulerSettings != null)
                rulerSettings.ZoomFactor = zoomLevel;

            // Hitung ulang posisi agar otomatis ke tengah (center) meskipun zoom
            CenterCanvasInScrollPanel();

            horizontalRuler?.Invalidate();
            verticalRuler?.Invalidate();

            // Karena pakai custom scrollbar
            RefreshCustomScrollbars();
            ApplyViewportScroll();

            designCanvas.Invalidate();

            if (statusStrip != null && statusStrip.Items.Count > 0)
                statusStrip.Items[0].Text = "Zoom: " + (int)(zoomLevel * 100) + "%";
        }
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
            if (rotateDialogHost != null && !rotateDialogHost.IsDisposed)
            {
                rotateDialogHost.BringToFront();
                return;
            }
            rotateDialogHost = new Form
            {
                Text = "Rotate Elements",
                FormBorderStyle = FormBorderStyle.FixedToolWindow,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(208, 210),
                ShowInTaskbar = false
            };

            var rotateControl = new Form_Rotate { Dock = DockStyle.Fill };
            rotateDialogHost.Controls.Add(rotateControl);

            // Karena kita ubah tombol OK agar tidak Close, ini dipanggil tiap klik OK di form rotate
            rotateControl.RotateSaved += d =>
            {
                RotateSelection(d);
            };

            // Tombol cancel tetap memanggil DialogResult.Cancel, jadi akan tertutup otomatis
            rotateDialogHost.Show(this);

        }
        private void BringSelectionToFront()
        {
            var selection = GetActiveSelection();
            if (selection.Count == 0) return;

            var newOrder = BuildReorderedList(selection, true);
            commandManager.ExecuteCommand(new ReorderElementsCommand(elements, newOrder));
            designCanvas.Invalidate();
            UpdatePropertiesPanel();
        }

        private void SendSelectionToBack()
        {
            var selection = GetActiveSelection();
            if (selection.Count == 0) return;

            var newOrder = BuildReorderedList(selection, false);
            commandManager.ExecuteCommand(new ReorderElementsCommand(elements, newOrder));
            designCanvas.Invalidate();
            UpdatePropertiesPanel();
        }

        private List<LabelElement> BuildReorderedList(IEnumerable<LabelElement> selection, bool toFront)
        {
            var selectedSet = new HashSet<LabelElement>(selection);
            var selectedOrdered = elements.Where(e => selectedSet.Contains(e)).ToList();
            var unselectedOrdered = elements.Where(e => !selectedSet.Contains(e)).ToList();

            return toFront
                ? unselectedOrdered.Concat(selectedOrdered).ToList()
                : selectedOrdered.Concat(unselectedOrdered).ToList();
        }
    }
}
