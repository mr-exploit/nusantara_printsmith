using System;
using System.Drawing;
using System.Xml.Serialization;

namespace labelPrinting
{
    //[Serializable]
    //public class DatabaseFieldElement : LabelElement
    //{
    //    public string FieldName { get; set; } = "FieldName";
    //    public string FontName { get; set; } = "Arial";
    //    public float FontSize { get; set; } = 12;
    //    public bool FontBold { get; set; }
    //    public bool FontItalic { get; set; }
    //    public string PlaceholderText { get; set; } = "[Database Field]";

    //    [XmlIgnore]
    //    public string DisplayValue { get; set; }

    //    public override void Draw(Graphics g)
    //    {
    //        var style = FontStyle.Regular;
    //        if (FontBold) style |= FontStyle.Bold;
    //        if (FontItalic) style |= FontStyle.Italic;

    //        using (var font = new Font(FontName, FontSize, style))
    //        using (var brush = new SolidBrush(Color.Blue))
    //        using (var pen = new Pen(Color.LightBlue, 1))
    //        {
    //            var rect = new RectangleF(X, Y, Width, Height);

    //            // Draw background to indicate it's a database field
    //            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), rect);
    //            g.DrawRectangle(pen, X, Y, Width, Height);

    //            string displayText = string.IsNullOrEmpty(DisplayValue)
    //                ? $"{{{{ {FieldName} }}}}"
    //                : DisplayValue;

    //            g.DrawString(displayText, font, brush, rect);
    //        }
    //    }

    //    public override bool HitTest(Point point)
    //    {
    //        return new Rectangle(X, Y, Width, Height).Contains(point);
    //    }
    //}

    [Serializable]
    public class DatabaseFieldElement : LabelElement
    {
        public string FieldName { get; set; }
        public string FontName { get; set; }
        public float FontSize { get; set; }
        public bool FontBold { get; set; }
        public bool FontItalic { get; set; }
        public string PlaceholderText { get; set; }
        public string DisplayValue { get; set; }
        public string DefaultValue { get; set; } // <-- Add this property

        public override void Draw(Graphics g)
        {
            using (var font = new Font(FontName, FontSize, FontBold ? FontStyle.Bold : FontStyle.Regular))
            using (var brush = new SolidBrush(Color.Black))
            {
                var text = string.IsNullOrEmpty(DisplayValue) ? PlaceholderText : DisplayValue;
                var size = g.MeasureString(text, font);
                var rect = new RectangleF(X, Y, Width, Height);

                // Center the text in the rectangle
                var sf = new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                g.DrawString(text, font, brush, rect, sf);
            }
        }

        public override bool HitTest(Point point)
        {
            return base.HitTest(point);
        }
    }
}