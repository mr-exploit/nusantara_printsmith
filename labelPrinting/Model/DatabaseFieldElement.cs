//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Xml.Serialization;

//namespace labelPrinting
//{
//    [Serializable]
//    public class DatabaseFieldElement : LabelElement  // Hapus 'abstract'
//    {
//        public string FieldName { get; set; } = "FieldName";
//        public string ConnectionString { get; set; } = "";
//        public string Query { get; set; } = "";
//        public string FontName { get; set; } = "Arial";
//        public float FontSize { get; set; } = 12;
//        public bool FontBold { get; set; }
//        public bool FontItalic { get; set; }
//        public string DefaultValue { get; set; } = "[Database Field]";

//        [XmlIgnore]
//        public string CurrentValue { get; set; }

//        public override void Draw(Graphics g)
//        {
//            var style = FontStyle.Regular;
//            if (FontBold) style |= FontStyle.Bold;
//            if (FontItalic) style |= FontStyle.Italic;

//            using (var font = new Font(FontName, FontSize, style))
//            using (var brush = new SolidBrush(Color.Blue))
//            {
//                var rect = new RectangleF(X, Y, Width, Height);
//                string displayText = string.IsNullOrEmpty(CurrentValue) ? DefaultValue : CurrentValue;
//                g.DrawString(displayText, font, brush, rect);
//            }
//        }

//        public void LoadDataFromDatabase(int recordIndex = 0)
//        {
//            if (string.IsNullOrEmpty(ConnectionString) || string.IsNullOrEmpty(Query))
//            {
//                CurrentValue = DefaultValue;
//                return;
//            }

//            try
//            {
//                using (var conn = new SqlConnection(ConnectionString))
//                {
//                    conn.Open();
//                    using (var cmd = new SqlCommand(Query, conn))
//                    {
//                        using (var reader = cmd.ExecuteReader())
//                        {
//                            int currentRecord = 0;
//                            while (reader.Read())
//                            {
//                                if (currentRecord == recordIndex)
//                                {
//                                    if (reader[FieldName] != DBNull.Value)
//                                    {
//                                        CurrentValue = reader[FieldName].ToString();
//                                    }
//                                    else
//                                    {
//                                        CurrentValue = DefaultValue;
//                                    }
//                                    break;
//                                }
//                                currentRecord++;
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                CurrentValue = $"Error: {ex.Message}";
//            }
//        }

//        public override bool HitTest(Point point)
//        {
//            return new Rectangle(X, Y, Width, Height).Contains(point);
//        }
//    }
//}