using System;
using System.Drawing;
using System.Xml.Serialization;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;

namespace labelPrinting
{
    [Serializable]
    public class AdvancedBarcodeElement : LabelElement
    {
        public string Data { get; set; } = "123456789";
        public BarcodeFormat BarcodeFormat { get; set; } = BarcodeFormat.CODE_128;
        public bool ShowText { get; set; } = true;
        public int Margin { get; set; } = 0;
        public string BoundFieldName { get; set; } = "";
        [XmlIgnore]
        public string BoundValue { get; set; } = "";
        [XmlIgnore]
        private Bitmap cachedBarcode;

        public override void Draw(Graphics g)
        {
            try
            {
                if (cachedBarcode == null || cachedBarcode.Width != Width || cachedBarcode.Height != Height)
                {
                    GenerateBarcode();
                }

                if (cachedBarcode != null)
                {
                    g.DrawImage(cachedBarcode, X, Y, Width, Height);
                }
                else
                {
                    DrawPlaceholder(g);
                }
            }
            catch
            {
                DrawPlaceholder(g);
            }
        }

        private void GenerateBarcode()
        {
            try
            {
                var writer = new BarcodeWriterPixelData
                {
                    Format = BarcodeFormat,
                    Options = new EncodingOptions
                    {
                        Width = Width,
                        Height = Height,
                        Margin = Margin,
                        PureBarcode = !ShowText
                    }
                };

                var pixelData = writer.Write(Data);

                using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
                {
                    var bitmapData = bitmap.LockBits(
                        new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppRgb);

                    try
                    {
                        System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                    }
                    finally
                    {
                        bitmap.UnlockBits(bitmapData);
                    }

                    cachedBarcode = new Bitmap(bitmap);
                }
            }
            catch
            {
                cachedBarcode = null;
            }
        }

        private void DrawPlaceholder(Graphics g)
        {
            using (var brush = new SolidBrush(Color.LightGray))
            using (var pen = new System.Drawing.Pen(Color.Gray))
            using (var font = new Font("Arial", 10))
            {
                g.FillRectangle(brush, X, Y, Width, Height);
                g.DrawRectangle(pen, X, Y, Width, Height);

                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("Barcode Error", font, Brushes.DarkGray,
                    new RectangleF(X, Y, Width, Height), sf);
            }
        }

        public void RefreshBarcode()
        {
            cachedBarcode = null;
            GenerateBarcode();
        }
    }
}