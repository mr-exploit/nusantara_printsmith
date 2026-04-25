using labelPrinting.Model;
using System;
using System.Drawing;
using System.Windows.Forms;
using ZXing;

namespace labelPrinting
{
    /// <summary>
    /// Semua method untuk menambah dan menghapus elemen dari canvas.
    /// Setiap method: buat element → bungkus dalam command → execute → pilih → invalidate.
    /// </summary>
    public partial class Form_Extended
    {
        // ── Text ──────────────────────────────────────────────────────────────
        private void AddTextElement()
        {
            var b = GetSafeInitialBounds(150, 30, 50, 50);
            AddElement(new TextElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height,
                Text = "Sample Text", FontName = "Arial", FontSize = 12
            });
        }

        // ── Barcode ───────────────────────────────────────────────────────────
        private void AddBarcodeElement()
        {
            var b = GetSafeInitialBounds(200, 80, 50, 100);
            AddElement(new BarcodeElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height,
                Data = "123456789012", BarcodeType = "CODE128"
            });
        }

        // ── QR Code ───────────────────────────────────────────────────────────
        private void AddQRCodeElement()
        {
            var b = GetSafeInitialBounds(150, 150, 50, 50);
            AddElement(new AdvancedBarcodeElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height,
                Data = "https://example.com",
                BarcodeFormat = BarcodeFormat.QR_CODE,
                ShowText = false
            });
        }

        // ── Image ─────────────────────────────────────────────────────────────
        private void AddImageElement()
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Select Image"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            var b = GetSafeInitialBounds(100, 100, 50, 150);
            AddElement(new ImageElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height,
                ImagePath = ofd.FileName,
                Image = Image.FromFile(ofd.FileName)
            });
        }

        // ── Shapes ────────────────────────────────────────────────────────────
        private void AddLineElement()
        {
            int lineWidth = Math.Max(80, (int)(labelWidth * 0.5f));
            lineWidth = Math.Min(lineWidth, Math.Max(20, labelWidth - 20));

            int x = (labelWidth - lineWidth) / 2;
            int y = labelHeight / 2;

            AddElement(new LineElement
            {
                X = x,
                Y = y,
                Width = lineWidth,
                Height = 0,
                LineWidth = 2
            });
        }

        private void AddRectangleElement()
        {
            var b = GetSafeInitialBounds(150, 100, 50, 220);
            AddElement(new RectangleElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height, LineWidth = 2
            });
        }

        private void AddRoundedRectangleElement()
        {
            var b = GetSafeInitialBounds(150, 100, 50, 220);
            AddElement(new RoundedRectangleElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height, LineWidth = 2
            });
        }

        private void AddCircleElement()
        {
            var b = GetSafeInitialBounds(100, 100, 250, 220);
            AddElement(new CircleElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height, LineWidth = 2
            });
        }

        // ── Database field ────────────────────────────────────────────────────
        private void AddDatabaseFieldElement()
        {
            var b = GetSafeInitialBounds(200, 30, 50, 50);
            AddElement(new DatabaseFieldElement
            {
                X = b.X, Y = b.Y, Width = b.Width, Height = b.Height,
                FieldName = "CustomerName", FontName = "Arial", FontSize = 12,
                DefaultValue = "[Database Field]"
            });
        }

        // ── Delete ────────────────────────────────────────────────────────────
        private void DeleteSelectedElement()
        {
            if (selectedElement == null) return;
            commandManager.ExecuteCommand(new RemoveElementCommand(elements, selectedElement));
            SelectElement(null);
            designCanvas.Invalidate();
        }

        // ── Private helper ─────────────────────────────────────────────────
        /// <summary>
        /// Wrapper tunggal: tambah element ke command manager, pilih, refresh canvas.
        /// </summary>
        private void AddElement(LabelElement element)
        {
            commandManager.ExecuteCommand(new AddElementCommand(elements, element));
            SelectElement(element);
            designCanvas.Invalidate();
        }

        /// <summary>Nama human-readable untuk status bar / pesan.</summary>
        private string GetElementTypeName(LabelElement element)
        {
            if (element is TextElement)          return "Text";
            if (element is BarcodeElement)       return "Barcode";
            if (element is AdvancedBarcodeElement) return "QR Code";
            if (element is ImageElement)         return "Image";
            if (element is LineElement)          return "Line";
            if (element is RectangleElement)     return "Rectangle";
            if (element is CircleElement)        return "Circle";
            if (element is DatabaseFieldElement) return "Database Field";
            return "Element";
        }

        // Helper: pastikan elemen awal selalu masuk area canvas
        private Rectangle GetSafeInitialBounds(int desiredWidth, int desiredHeight, int desiredX, int desiredY)
        {
            const int padding = 10;
            int maxW = Math.Max(20, labelWidth - (padding * 2));
            int maxH = Math.Max(20, labelHeight - (padding * 2));

            int w = Math.Min(desiredWidth, maxW);
            int h = Math.Min(desiredHeight, maxH);

            int maxX = Math.Max(padding, labelWidth - w - padding);
            int maxY = Math.Max(padding, labelHeight - h - padding);

            int x = Math.Min(Math.Max(desiredX, padding), maxX);
            int y = Math.Min(Math.Max(desiredY, padding), maxY);

            return new Rectangle(x, y, w, h);
        }
    }
}
