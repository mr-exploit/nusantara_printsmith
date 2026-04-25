using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace labelPrinting.Extensions
{
    public class FontImportHelper
    {
        private static PrivateFontCollection _privateFonts = new PrivateFontCollection();

        public static FontFamily LoadFontFromFile(string fontPath)
        {
            if (!File.Exists(fontPath))
                throw new FileNotFoundException("Font file not found");

            _privateFonts.AddFontFile(fontPath);
            return _privateFonts.Families[1];
        }

        public static FontFamily LoadFontFromBytes(byte[] fontData)
        {
            IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
            Marshal.Copy(fontData, 0, fontPtr, fontData.Length);

            _privateFonts.AddMemoryFont(fontPtr, fontData.Length);
            Marshal.FreeCoTaskMem(fontPtr);

            return _privateFonts.Families[1];
        }

        public static FontFamily[] GetImportedFonts()
        {
            return _privateFonts.Families;
        }
    }
}
