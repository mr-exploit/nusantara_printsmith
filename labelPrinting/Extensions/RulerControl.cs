using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace labelPrinting.Extensions
{
    public class RulerControl : Control
    {
        public enum RulerOrientation
        {
            Horizontal,
            Vertical
        }

        private RulerOrientation orientation;
        private RulerSettings settings;
        private float scrollOffset = 0;
        private int canvasOffset = 0;
        private int canvasLength = 0;

        public RulerOrientation Orientation
        {
            get => orientation;
            set { orientation = value; Invalidate(); }
        }

        public RulerSettings Settings
        {
            get => settings;
            set { settings = value; Invalidate(); }
        }

        public float ScrollOffset
        {
            get => scrollOffset;
            set { scrollOffset = value; Invalidate(); }
        }

        public int CanvasOffset
        {
            get => canvasOffset;
            set { canvasOffset = value; Invalidate(); }
        }

        public int CanvasLength
        {
            get => canvasLength;
            set { canvasLength = value; Invalidate(); }
        }

        public RulerControl(RulerOrientation orientation)
        {
            this.orientation = orientation;
            this.settings = new RulerSettings();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            if (orientation == RulerOrientation.Horizontal)
            {
                this.Height = settings.RulerThickness;
                this.Dock = DockStyle.Top;
            }
            else
            {
                this.Width = settings.RulerThickness;
                this.Dock = DockStyle.Left;
            }

            this.BackColor = settings.RulerColor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!settings.ShowRuler) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float pixelsPerUnit = settings.GetPixelsPerUnit();

            using (var tickPen = new Pen(settings.TickColor, 1))
            using (var font = new System.Drawing.Font("Segoe UI", 7f))
            using (var textBrush = new SolidBrush(settings.TextColor))
            {
                if (orientation == RulerOrientation.Horizontal)
                {
                    DrawHorizontalRuler(g, tickPen, font, textBrush, pixelsPerUnit);
                }
                else
                {
                    DrawVerticalRuler(g, tickPen, font, textBrush, pixelsPerUnit);
                }
            }

            // Draw corner square if horizontal ruler
            if (orientation == RulerOrientation.Horizontal)
            {
                using (var brush = new SolidBrush(settings.RulerColor))
                {
                    g.FillRectangle(brush, 0, 0, settings.RulerThickness, settings.RulerThickness);
                }

                // Draw unit indicator in corner
                using (var font = new System.Drawing.Font("Segoe UI", 6f))
                using (var textBrush = new SolidBrush(settings.TextColor))
                {
                    string unitLabel = settings.GetUnitLabel();
                    var size = g.MeasureString(unitLabel, font);
                    g.DrawString(unitLabel, font, textBrush,
                        (settings.RulerThickness - size.Width) / 2,
                        (settings.RulerThickness - size.Height) / 2);
                }
            }
        }

        private void DrawHorizontalRuler(Graphics g, Pen tickPen, System.Drawing.Font font, Brush textBrush, float pixelsPerUnit)
        {
            int rulerLength = this.Width;
            int rulerHeight = settings.RulerThickness;
            float startOffset = canvasOffset - scrollOffset;

            float majorTickInterval = GetMajorTickInterval();
            float minorTickInterval = majorTickInterval / GetMinorTickDivisions();

            float majorTickPixels = majorTickInterval * pixelsPerUnit;
            float minorTickPixels = minorTickInterval * pixelsPerUnit;

            float startUnit = (float)Math.Floor((scrollOffset - canvasOffset) / majorTickPixels) * majorTickInterval;
            float startPixel = startOffset + (startUnit * pixelsPerUnit);

            int minorTickTop = rulerHeight - 5;
            int majorTickTop = rulerHeight - 11;
            int labelY = rulerHeight - 30;

            // Tentukan batas maksimal menggambar Tick (Ujung kertas)
            float maxPos = (canvasLength > 0) ? (startOffset + canvasLength) : rulerLength;

            // Draw minor ticks (Batasi dengan maxPos)
            for (float pos = startPixel; pos <= maxPos + 0.1f; pos += minorTickPixels)
            {
                if (pos >= settings.RulerThickness)
                {
                    g.DrawLine(tickPen, pos, minorTickTop, pos, rulerHeight);
                }
            }

            // Draw major ticks and labels (Batasi dengan maxPos)
            float unitValue = startUnit;
            for (float pos = startPixel; pos <= maxPos + 0.1f; pos += majorTickPixels)
            {
                if (pos >= settings.RulerThickness)
                {
                    g.DrawLine(tickPen, pos, majorTickTop, pos, rulerHeight);

                    string label = FormatUnitLabel(unitValue);
                    var size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, pos - size.Width / 2, labelY);
                }
                unitValue += majorTickInterval;
            }

            g.DrawLine(tickPen, 0, rulerHeight - 1, rulerLength, rulerHeight - 1);
        }

        private void DrawVerticalRuler(Graphics g, Pen tickPen, System.Drawing.Font font, Brush textBrush, float pixelsPerUnit)
        {
            int rulerLength = this.Height;
            int rulerWidth = settings.RulerThickness;
            float startOffset = canvasOffset - scrollOffset;

            float majorTickInterval = GetMajorTickInterval();
            float minorTickInterval = majorTickInterval / GetMinorTickDivisions();

            float majorTickPixels = majorTickInterval * pixelsPerUnit;
            float minorTickPixels = minorTickInterval * pixelsPerUnit;

            float startUnit = (float)Math.Floor((scrollOffset - canvasOffset) / majorTickPixels) * majorTickInterval;
            float startPixel = startOffset + (startUnit * pixelsPerUnit);

            // Tentukan batas maksimal menggambar Tick (Ujung kertas)
            float maxPos = (canvasLength > 0) ? (startOffset + canvasLength) : rulerLength;

            // Draw minor ticks
            for (float pos = startPixel; pos <= maxPos + 0.1f; pos += minorTickPixels)
            {
                if (pos >= settings.RulerThickness)
                {
                    g.DrawLine(tickPen, rulerWidth - 5, pos, rulerWidth, pos);
                }
            }

            // Draw major ticks and labels
            float unitValue = startUnit;
            for (float pos = startPixel; pos <= maxPos + 0.1f; pos += majorTickPixels)
            {
                if (pos >= settings.RulerThickness)
                {
                    g.DrawLine(tickPen, rulerWidth - 12, pos, rulerWidth, pos);

                    // Label - rotated for vertical ruler
                    string label = FormatUnitLabel(unitValue);
                    var state = g.Save();
                    g.TranslateTransform(rulerWidth / 2, pos);
                    g.RotateTransform(-90);
                    var size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, -size.Width / 2, -size.Height / 2);
                    g.Restore(state);
                }
                unitValue += majorTickInterval;
            }

            g.DrawLine(tickPen, rulerWidth - 1, 0, rulerWidth - 1, rulerLength);
        }

        private float GetMajorTickInterval()
        {
            switch (settings.Unit)
            {
                case RulerUnit.Millimeters:
                    return 10f; // Every 10mm (1cm)
                case RulerUnit.Centimeters:
                    return 1f;  // Every 1cm
                case RulerUnit.Inches:
                    return 1f;  // Every 1 inch
                case RulerUnit.Pixels:
                    return 50f; // Every 50 pixels
                default:
                    return 10f;
            }
        }

        private int GetMinorTickDivisions()
        {
            switch (settings.Unit)
            {
                case RulerUnit.Millimeters:
                    return 10; // 10 divisions = 1mm each
                case RulerUnit.Centimeters:
                    return 10; // 10 divisions = 1mm each
                case RulerUnit.Inches:
                    return 8;  // 8 divisions = 1/8 inch each
                case RulerUnit.Pixels:
                    return 5;  // 5 divisions = 10px each
                default:
                    return 10;
            }
        }

        private string FormatUnitLabel(float value)
        {
            if (Math.Abs(value) < 0.001f) return "0";

            switch (settings.Unit)
            {
                case RulerUnit.Millimeters:
                case RulerUnit.Pixels:
                    return ((int)value).ToString();
                case RulerUnit.Centimeters:
                case RulerUnit.Inches:
                    return value.ToString("0.#");
                default:
                    return value.ToString();
            }
        }

    }
}
