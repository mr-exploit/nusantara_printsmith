using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace labelPrinting
{
    public class ClipboardManager
    {
        private static LabelElement clipboardElement = null;
        private static bool isCutOperation = false;

        public static void Copy(LabelElement element)
        {
            if (element == null) return;

            clipboardElement = CloneElement(element);
            isCutOperation = false;
        }

        public static void Cut(LabelElement element)
        {
            if (element == null) return;

            clipboardElement = CloneElement(element);
            isCutOperation = true;
        }

        public static LabelElement Paste()
        {
            if (clipboardElement == null) return null;

            var pastedElement = CloneElement(clipboardElement);

            // Offset pasted element so it doesn't overlap exactly
            pastedElement.X += 10;
            pastedElement.Y += 10;

            // If it was a cut operation, clear clipboard after paste
            if (isCutOperation)
            {
                clipboardElement = null;
                isCutOperation = false;
            }

            return pastedElement;
        }

        public static bool HasClipboardData()
        {
            return clipboardElement != null;
        }

        public static bool IsCutOperation()
        {
            return isCutOperation;
        }

        public static void Clear()
        {
            clipboardElement = null;
            isCutOperation = false;
        }

        private static LabelElement CloneElement(LabelElement element)
        {
            if (element == null) return null;

            try
            {
                // Use XML serialization for deep copy
                var serializer = new XmlSerializer(element.GetType(),
                    new Type[] {
                        typeof(TextElement),
                        typeof(BarcodeElement),
                        typeof(ImageElement),
                        typeof(LineElement),
                        typeof(RectangleElement),
                        typeof(CircleElement),
                        typeof(DatabaseFieldElement),
                        typeof(AdvancedBarcodeElement)
                    });

                using (var ms = new MemoryStream())
                {
                    serializer.Serialize(ms, element);
                    ms.Position = 0;
                    var cloned = (LabelElement)serializer.Deserialize(ms);

                    // Special handling for ImageElement
                    if (element is ImageElement imgEl && cloned is ImageElement clonedImg)
                    {
                        if (imgEl.Image != null)
                        {
                            clonedImg.Image = (System.Drawing.Image)imgEl.Image.Clone();
                        }
                    }

                    return cloned;
                }
            }
            catch
            {
                // Fallback to manual copy
                return ManualClone(element);
            }
        }

        private static LabelElement ManualClone(LabelElement element)
        {
            if (element is TextElement textEl)
            {
                return new TextElement
                {
                    X = textEl.X,
                    Y = textEl.Y,
                    Width = textEl.Width,
                    Height = textEl.Height,
                    Text = textEl.Text,
                    FontName = textEl.FontName,
                    FontSize = textEl.FontSize,
                    FontBold = textEl.FontBold,
                    FontItalic = textEl.FontItalic
                };
            }
            else if (element is BarcodeElement bcEl)
            {
                return new BarcodeElement
                {
                    X = bcEl.X,
                    Y = bcEl.Y,
                    Width = bcEl.Width,
                    Height = bcEl.Height,
                    Data = bcEl.Data,
                    BarcodeType = bcEl.BarcodeType
                };
            }
            else if (element is ImageElement imgEl)
            {
                return new ImageElement
                {
                    X = imgEl.X,
                    Y = imgEl.Y,
                    Width = imgEl.Width,
                    Height = imgEl.Height,
                    ImagePath = imgEl.ImagePath,
                    Image = imgEl.Image != null ? (System.Drawing.Image)imgEl.Image.Clone() : null
                };
            }
            else if (element is LineElement lineEl)
            {
                return new LineElement
                {
                    X = lineEl.X,
                    Y = lineEl.Y,
                    Width = lineEl.Width,
                    Height = lineEl.Height,
                    LineWidth = lineEl.LineWidth
                };
            }
            else if (element is RectangleElement rectEl)
            {
                return new RectangleElement
                {
                    X = rectEl.X,
                    Y = rectEl.Y,
                    Width = rectEl.Width,
                    Height = rectEl.Height,
                    LineWidth = rectEl.LineWidth,
                    IsFilled = rectEl.IsFilled
                };
            }
            else if (element is CircleElement circEl)
            {
                return new CircleElement
                {
                    X = circEl.X,
                    Y = circEl.Y,
                    Width = circEl.Width,
                    Height = circEl.Height,
                    LineWidth = circEl.LineWidth,
                    IsFilled = circEl.IsFilled
                };
            }
            else if (element is DatabaseFieldElement dbEl)
            {
                return new DatabaseFieldElement
                {
                    X = dbEl.X,
                    Y = dbEl.Y,
                    Width = dbEl.Width,
                    Height = dbEl.Height,
                    FieldName = dbEl.FieldName,
                    FontName = dbEl.FontName,
                    FontSize = dbEl.FontSize,
                    FontBold = dbEl.FontBold,
                    FontItalic = dbEl.FontItalic,
                    DefaultValue = dbEl.DefaultValue
                };
            }
            else if (element is AdvancedBarcodeElement advBcEl)
            {
                return new AdvancedBarcodeElement
                {
                    X = advBcEl.X,
                    Y = advBcEl.Y,
                    Width = advBcEl.Width,
                    Height = advBcEl.Height,
                    Data = advBcEl.Data,
                    BarcodeFormat = advBcEl.BarcodeFormat,
                    ShowText = advBcEl.ShowText,
                    Margin = advBcEl.Margin
                };
            }

            return null;
        }
    }
}
