using labelPrinting.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labelPrinting.Model
{
   
    public class LabelSettings
    {
        // ── Konversi ke pixel (96 DPI) ────────────────────────────────────────
        private const double DPI = 96.0;
        private const double MmPerInch = 25.4;
        // ── Dimensi (dalam mm) ────────────────────────────────────────────────
        public decimal Width { get; set; } = 100m;
        public decimal Height { get; set; } = 150m;

        // ── Margin (dalam mm) ─────────────────────────────────────────────────
        public decimal MarginLeft { get; set; } = 3m;
        public decimal MarginRight { get; set; } = 3m;
        public decimal MarginTop { get; set; } = 3m;
        public decimal MarginBottom { get; set; } = 3m;

        // ── Unit yang dipilih user ────────────────────────────────────────────
        public RulerUnit Unit { get; set; } = RulerUnit.Millimeters;

        // ── Posisi awal canvas di scroll panel ────────────────────────────────
        /// <summary>
        /// Posisi X canvas relatif terhadap scroll panel.
        /// 0 = kiri. Diisi oleh Form_Extended saat inisialisasi agar canvas di tengah.
        /// </summary>
        public int CanvasStartX { get; set; } = 0;

        /// <summary>
        /// Posisi Y canvas relatif terhadap scroll panel.
        /// 0 = atas. Diisi oleh Form_Extended saat inisialisasi agar canvas di tengah.
        /// </summary>
        public int CanvasStartY { get; set; } = 0;

        // ── Default preset ────────────────────────────────────────────────────
        public static LabelSettings Default => new LabelSettings
        {
            Width = 100m,
            Height = 150m,
            MarginLeft = 3m,
            MarginRight = 3m,
            MarginTop = 3m,
            MarginBottom = 3m,
            Unit = RulerUnit.Millimeters
        };


        //public int GetWidthInPixels() => MmToPixels(Width);
        //public int GetHeightInPixels() => MmToPixels(Height);

        //public int GetMarginLeftInPixels() => MmToPixels(MarginLeft);
        //public int GetMarginRightInPixels() => MmToPixels(MarginRight);
        //public int GetMarginTopInPixels() => MmToPixels(MarginTop);
        //public int GetMarginBottomInPixels() => MmToPixels(MarginBottom);

        private static int MmToPixels(decimal mm)
            => (int)Math.Round((double)mm / MmPerInch * DPI);
        public static decimal PixelsToMm(int pixels)
           => Math.Round((decimal)pixels / (decimal)DPI * (decimal)MmPerInch, 2);
        // ── Helper display ────────────────────────────────────────────────────
        public string GetSizeLabel()
            => $"{Width:0.#} × {Height:0.#} mm";

        #region unitToPixel
        public int GetWidthInPixels() => UnitToPixels(Width, Unit);
        public int GetHeightInPixels() => UnitToPixels(Height, Unit);

        public int GetMarginLeftInPixels() => UnitToPixels(MarginLeft, Unit);
        public int GetMarginRightInPixels() => UnitToPixels(MarginRight, Unit);
        public int GetMarginTopInPixels() => UnitToPixels(MarginTop, Unit);
        public int GetMarginBottomInPixels() => UnitToPixels(MarginBottom, Unit);

        private static int UnitToPixels(decimal value, RulerUnit unit)
        {
            switch (unit)
            {
                case RulerUnit.Millimeters:
                    return (int)Math.Round((double)value / MmPerInch * DPI);
                case RulerUnit.Centimeters:
                    return (int)Math.Round((double)(value * 10m) / MmPerInch * DPI);
                case RulerUnit.Inches:
                    return (int)Math.Round((double)value * DPI);
                case RulerUnit.Pixels:
                    return (int)Math.Round((double)value);
                default:
                    return (int)Math.Round((double)value / MmPerInch * DPI);
            }
        }
        #endregion unitToPixel
    }
}
