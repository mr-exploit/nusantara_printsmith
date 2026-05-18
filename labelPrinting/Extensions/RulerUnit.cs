using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labelPrinting.Extensions
{
    public enum RulerUnit
    {
        Millimeters,
        Centimeters,
        Inches,
        Pixels
    }


    public class RulerSettings
    {
        public RulerUnit Unit { get; set; } = RulerUnit.Millimeters;
        public bool ShowRuler { get; set; } = true;
        public Color RulerColor { get; set; } = Color.FromArgb(240, 240, 240);
        public Color TickColor { get; set; } = Color.Black;
        public Color TextColor { get; set; } = Color.Black;
        public int RulerThickness { get; set; } = 55;

        // DPI untuk konversi (default 96 DPI)
        public float DPI { get; set; } = 96f;
        public float ZoomFactor { get; set; } = 1f;
        public float GetPixelsPerUnit()
        {
            float basePixelsPerUnit;
            switch (Unit)
            {
                case RulerUnit.Millimeters:
                    basePixelsPerUnit = DPI / 25.4f; // FIXED: diubah dari 15.4f ke 25.4f
                    break;
                case RulerUnit.Centimeters:
                    basePixelsPerUnit = DPI / 2.54f; // 1 inch = 2.54cm
                    break;
                case RulerUnit.Inches:
                    basePixelsPerUnit = DPI;
                    break;
                case RulerUnit.Pixels:
                default:
                    basePixelsPerUnit = 1f;
                    break;
            }

            return basePixelsPerUnit * ZoomFactor;
        }

        public string GetUnitLabel()
        {
            switch (Unit)
            {
                case RulerUnit.Millimeters: return "mm";
                case RulerUnit.Centimeters: return "cm";
                case RulerUnit.Inches: return "in";
                case RulerUnit.Pixels: return "px";
                default: return "";
            }
        }
    }
}
