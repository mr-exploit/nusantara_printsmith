using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace labelPrinting
{
    #region Label Element Classes

    public enum ResizeHandle
    {
        None,
        TopLeft,
        TopCenter,
        TopRight,
        MiddleLeft,
        MiddleRight,
        BottomLeft,
        BottomCenter,
        BottomRight
    }

    [Serializable]
    [XmlInclude(typeof(TextElement))]
    [XmlInclude(typeof(BarcodeElement))]
    [XmlInclude(typeof(ImageElement))]
    [XmlInclude(typeof(LineElement))]
    [XmlInclude(typeof(RectangleElement))]
    [XmlInclude(typeof(CircleElement))]
    [XmlInclude(typeof(DatabaseFieldElement))]
    [XmlInclude(typeof(AdvancedBarcodeElement))]
    public abstract class LabelElement
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        // Group identity
        public Guid? GroupId { get; set; }

        // Rotation in degree
        public float RotationAngle { get; set; }

        public abstract void Draw(Graphics g);

        public virtual bool HitTest(Point point)
        {
            return new Rectangle(X, Y, Width, Height).Contains(point);
        }
        
        
    }

    [Serializable]
    public class TextElement : LabelElement
    {
        public string Text { get; set; } = "Text";
        public string FontName { get; set; } = "Arial";
        public float FontSize { get; set; } = 12;
        public bool FontBold { get; set; }
        public bool FontItalic { get; set; }
        public Color TextColor { get; set; } = Color.Black;

        // DataSource binding
        public string BoundFieldName { get; set; } = "";
        [XmlIgnore]
        public string BoundValue { get; set; } = "";

        public override void Draw(Graphics g)
        {
            var style = FontStyle.Regular;
            if (FontBold) style |= FontStyle.Bold;
            if (FontItalic) style |= FontStyle.Italic;

            using (var font = new Font(FontName, FontSize, style))
            using (var brush = new SolidBrush(TextColor))
            {
                var rect = new RectangleF(X, Y, Width, Height);
                var renderText = string.IsNullOrEmpty(BoundValue) ? Text : BoundValue;
                g.DrawString(renderText, font, brush, rect);
            }
        }
    }

    [Serializable]
    public class BarcodeElement : LabelElement
    {
        public string Data { get; set; } = "123456789";
        public string BarcodeType { get; set; } = "CODE128";

        // DataSource binding
        public string BoundFieldName { get; set; } = "";
        [XmlIgnore]
        public string BoundValue { get; set; } = "";

        public override void Draw(Graphics g)
        {
            string renderData = string.IsNullOrEmpty(BoundValue) ? Data : BoundValue;
            if (string.IsNullOrEmpty(renderData)) renderData = " ";

            using (var brush = new SolidBrush(Color.Black))
            using (var font = new Font("Arial", 8))
            {
                var rect = new Rectangle(X, Y, Width, Height - 20);

                int barWidth = Math.Max(1, Width / Math.Max(1, renderData.Length));
                for (int i = 0; i < renderData.Length; i++)
                {
                    if (i % 2 == 0)
                    {
                        g.FillRectangle(brush, X + i * barWidth, Y, barWidth, Height - 20);
                    }
                }

                var textRect = new RectangleF(X, Y + Height - 18, Width, 18);
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(renderData, font, brush, textRect, sf);

                using (var grayBrush = new SolidBrush(Color.Gray))
                {
                    var typeRect = new RectangleF(X, Y, Width, 12);
                    g.DrawString(BarcodeType, new Font("Arial", 7), grayBrush, typeRect, sf);
                }
            }
        }
    }

    [Serializable]
    public class ImageElement : LabelElement
    {
        public string ImagePath { get; set; }

        [XmlIgnore]
        public Image Image { get; set; }

        public override void Draw(Graphics g)
        {
            if (Image != null)
            {
                g.DrawImage(Image, new Rectangle(X, Y, Width, Height));
            }
            else
            {
                using (var brush = new SolidBrush(Color.LightGray))
                using (var pen = new Pen(Color.Gray, 1) { DashStyle = DashStyle.Dash })
                {
                    g.FillRectangle(brush, X, Y, Width, Height);
                    g.DrawRectangle(pen, X, Y, Width, Height);

                    using (var font = new Font("Arial", 10))
                    {
                        var sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        g.DrawString("Image", font, Brushes.DarkGray,
                            new RectangleF(X, Y, Width, Height), sf);
                    }
                }
            }
        }
    }

    [Serializable]
    public class LineElement : LabelElement
    {
        public int X1 { get; set; }
        public int Y1 { get; set; }
        public int X2 { get; set; }
        public int Y2 { get; set; }
        public Color LineColor { get; set; } = Color.Black;
        public int LineWidth { get; set; } = 2;

        public override void Draw(Graphics g)
        {
            using (var pen = new Pen(LineColor, LineWidth))
            {
                g.DrawLine(pen, X, Y, X + Width, Y + Height);
            }
        }

        public override bool HitTest(Point point)
        {
            var p1 = new PointF(X, Y);
            var p2 = new PointF(X + Width, Y + Height);

            // Toleransi klik agar garis tipis tetap mudah diseleksi
            float tolerance = Math.Max(6f, LineWidth + 2f);
            return DistancePointToSegment(point, p1, p2) <= tolerance;
        }

        private static float DistancePointToSegment(Point p, PointF a, PointF b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;

            // Jika panjang garis 0
            if (Math.Abs(dx) < float.Epsilon && Math.Abs(dy) < float.Epsilon)
            {
                float px = p.X - a.X;
                float py = p.Y - a.Y;
                return (float)Math.Sqrt(px * px + py * py);
            }

            float t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / (dx * dx + dy * dy);
            t = Math.Max(0f, Math.Min(1f, t));

            float cx = a.X + (t * dx);
            float cy = a.Y + (t * dy);

            float distX = p.X - cx;
            float distY = p.Y - cy;

            return (float)Math.Sqrt(distX * distX + distY * distY);
        }
    }

    [Serializable]
    public class RectangleElement : LabelElement
    {
        public int LineWidth { get; set; } = 2;
        public bool IsFilled { get; set; }
        public Color LineColor { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Black;

        public override void Draw(Graphics g)
        {
            if (IsFilled)
            {
                using (var brush = new SolidBrush(FillColor))
                {
                    g.FillRectangle(brush, X, Y, Width, Height);
                }
            }
            else
            {
                using (var pen = new Pen(LineColor, LineWidth))
                {
                    g.DrawRectangle(pen, X, Y, Width, Height);
                }
            }
        }
    }
    [Serializable]
    public class RoundedRectangleElement : LabelElement
    {
        public int LineWidth { get; set; } = 2;
        public bool IsFilled { get; set; }
        public int CornerRadius { get; set; } = 10;
        public Color LineColor { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Black;

        public override void Draw(Graphics g)
        {
            using (var path = GetRoundedRectanglePath(X, Y, Width, Height, CornerRadius))
            {
                if (IsFilled)
                {
                    using (var brush = new SolidBrush(FillColor))
                    {
                        g.FillPath(brush, path);
                    }
                }
                else
                {
                    using (var pen = new Pen(LineColor, LineWidth))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        private GraphicsPath GetRoundedRectanglePath(int x, int y, int width, int height, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            // Top-left arc
            path.AddArc(x, y, diameter, diameter, 180, 90);
            // Top-right arc
            path.AddArc(x + width - diameter, y, diameter, diameter, 270, 90);
            // Bottom-right arc
            path.AddArc(x + width - diameter, y + height - diameter, diameter, diameter, 0, 90);
            // Bottom-left arc
            path.AddArc(x, y + height - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
    [Serializable]
    public class CircleElement : LabelElement
    {
        public int LineWidth { get; set; } = 2;
        public bool IsFilled { get; set; }
        public Color LineColor { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Black;

        public override void Draw(Graphics g)
        {
            if (IsFilled)
            {
                using (var brush = new SolidBrush(FillColor))
                {
                    g.FillEllipse(brush, X, Y, Width, Height);
                }
            }
            else
            {
                using (var pen = new Pen(LineColor, LineWidth))
                {
                    g.DrawEllipse(pen, X, Y, Width, Height);
                }
            }
        }
    }

    #endregion
}
