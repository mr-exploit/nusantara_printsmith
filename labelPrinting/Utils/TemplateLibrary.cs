using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace labelPrinting
{
    [Serializable]
    public class LabelTemplate
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public List<LabelElement> Elements { get; set; }
        public byte[] Thumbnail { get; set; }
        public DateTime CreatedDate { get; set; }

        public LabelTemplate()
        {
            Elements = new List<LabelElement>();
            CreatedDate = DateTime.Now;
        }
    }

    public class TemplateLibrary
    {
        private string templateDirectory;
        private List<LabelTemplate> templates;

        public TemplateLibrary(string directory = null)
        {
            templateDirectory = directory ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "LabelDesigner", "Templates");

            if (!Directory.Exists(templateDirectory))
            {
                Directory.CreateDirectory(templateDirectory);
            }

            templates = new List<LabelTemplate>();
            LoadTemplates();
            CreateDefaultTemplates();
        }

        public List<LabelTemplate> GetTemplates(string category = null)
        {
            if (string.IsNullOrEmpty(category))
            {
                return templates;
            }
            return templates.Where(t => t.Category == category).ToList();
        }

        public List<string> GetCategories()
        {
            return templates.Select(t => t.Category).Distinct().OrderBy(c => c).ToList();
        }

        public void SaveTemplate(LabelTemplate template)
        {
            try
            {
                string fileName = Path.Combine(templateDirectory,
                    $"{SanitizeFileName(template.Name)}.template");

                var serializer = new XmlSerializer(typeof(LabelTemplate),
                    new Type[] { typeof(TextElement), typeof(BarcodeElement),
                        typeof(ImageElement), typeof(LineElement),
                        typeof(RectangleElement), typeof(CircleElement),
                        typeof(DatabaseFieldElement), typeof(AdvancedBarcodeElement) });

                using (var stream = File.Create(fileName))
                {
                    serializer.Serialize(stream, template);
                }

                if (!templates.Any(t => t.Name == template.Name))
                {
                    templates.Add(template);
                }
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        public LabelTemplate LoadTemplate(string name)
        {
            return templates.FirstOrDefault(t => t.Name == name);
        }

        public void DeleteTemplate(string name)
        {
            var template = templates.FirstOrDefault(t => t.Name == name);
            if (template != null)
            {
                templates.Remove(template);

                string fileName = Path.Combine(templateDirectory,
                    $"{SanitizeFileName(name)}.template");

                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }
            }
        }

        private void LoadTemplates()
        {
            try
            {
                var files = Directory.GetFiles(templateDirectory, "*.template");

                var serializer = new XmlSerializer(typeof(LabelTemplate),
                    new Type[] { typeof(TextElement), typeof(BarcodeElement),
                        typeof(ImageElement), typeof(LineElement),
                        typeof(RectangleElement), typeof(CircleElement),
                        typeof(DatabaseFieldElement), typeof(AdvancedBarcodeElement) });

                foreach (var file in files)
                {
                    try
                    {
                        using (var stream = File.OpenRead(file))
                        {
                            var template = (LabelTemplate)serializer.Deserialize(stream);
                            templates.Add(template);
                        }
                    }
                    catch
                    {
                        // Skip corrupted templates
                    }
                }
            }
            catch
            {
                // Handle error
            }
        }

        private void CreateDefaultTemplates()
        {
            if (!templates.Any(t => t.Name == "Shipping Label"))
            {
                var template = new LabelTemplate
                {
                    Name = "Shipping Label",
                    Description = "Standard shipping label with address and barcode",
                    Category = "Shipping",
                    Width = 400,
                    Height = 600
                };

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 20,
                    Width = 360,
                    Height = 30,
                    Text = "FROM:",
                    FontSize = 10,
                    FontBold = true
                });

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 50,
                    Width = 360,
                    Height = 100,
                    Text = "Your Company Name\n123 Main St\nCity, State 12345",
                    FontSize = 10
                });

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 170,
                    Width = 360,
                    Height = 30,
                    Text = "TO:",
                    FontSize = 10,
                    FontBold = true
                });

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 200,
                    Width = 360,
                    Height = 150,
                    Text = "Customer Name\n456 Oak Ave\nCity, State 67890",
                    FontSize = 12,
                    FontBold = true
                });

                template.Elements.Add(new BarcodeElement
                {
                    X = 50,
                    Y = 400,
                    Width = 300,
                    Height = 100,
                    Data = "SHIP123456789",
                    BarcodeType = "CODE128"
                });

                SaveTemplate(template);
            }

            if (!templates.Any(t => t.Name == "Product Label"))
            {
                var template = new LabelTemplate
                {
                    Name = "Product Label",
                    Description = "Product label with name, price, and barcode",
                    Category = "Retail",
                    Width = 300,
                    Height = 200
                };

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 20,
                    Width = 260,
                    Height = 40,
                    Text = "Product Name",
                    FontSize = 14,
                    FontBold = true
                });

                template.Elements.Add(new TextElement
                {
                    X = 20,
                    Y = 70,
                    Width = 260,
                    Height = 30,
                    Text = "$19.99",
                    FontSize = 16,
                    FontBold = true
                });

                template.Elements.Add(new BarcodeElement
                {
                    X = 50,
                    Y = 110,
                    Width = 200,
                    Height = 70,
                    Data = "1234567890",
                    BarcodeType = "EAN13"
                });

                SaveTemplate(template);
            }

            if (!templates.Any(t => t.Name == "Name Badge"))
            {
                var template = new LabelTemplate
                {
                    Name = "Name Badge",
                    Description = "Conference name badge",
                    Category = "Events",
                    Width = 400,
                    Height = 300
                };

                template.Elements.Add(new RectangleElement
                {
                    X = 10,
                    Y = 10,
                    Width = 380,
                    Height = 280,
                    LineWidth = 3
                });

                template.Elements.Add(new TextElement
                {
                    X = 30,
                    Y = 30,
                    Width = 340,
                    Height = 30,
                    Text = "HELLO",
                    FontSize = 12
                });

                template.Elements.Add(new TextElement
                {
                    X = 30,
                    Y = 60,
                    Width = 340,
                    Height = 30,
                    Text = "my name is",
                    FontSize = 10
                });

                template.Elements.Add(new TextElement
                {
                    X = 30,
                    Y = 100,
                    Width = 340,
                    Height = 80,
                    Text = "John Doe",
                    FontSize = 32,
                    FontBold = true
                });

                template.Elements.Add(new TextElement
                {
                    X = 30,
                    Y = 200,
                    Width = 340,
                    Height = 60,
                    Text = "Company Name\nDepartment",
                    FontSize = 12
                });

                SaveTemplate(template);
            }
        }

        private string SanitizeFileName(string fileName)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName;
        }
    }
}