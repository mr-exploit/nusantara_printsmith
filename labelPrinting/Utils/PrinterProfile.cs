using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labelPrinting
{
    [Serializable]
    public class PrinterProfile
    {
        public string Name { get; set; }
        public string PrinterModel { get; set; }
        public int DPI { get; set; }
        public int DefaultWidthMM { get; set; }
        public int DefaultHeightMM { get; set; }
        public string IPAddress { get; set; }
        public int Port { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }

        // Calculated properties
        public int WidthInPixels => (int)(DefaultWidthMM * DPI / 25.4);
        public int HeightInPixels => (int)(DefaultHeightMM * DPI / 25.4);

        public PrinterProfile()
        {
            Name = "Custom Printer";
            PrinterModel = "Generic";
            DPI = 203;
            DefaultWidthMM = 100;
            DefaultHeightMM = 50;
            IPAddress = "192.168.1.100";
            Port = 9100;
            Description = "";
            Category = "Custom";
        }

        public override string ToString()
        {
            return $"{Name} - {PrinterModel} ({DefaultWidthMM}x{DefaultHeightMM}mm @ {DPI}DPI)";
        }
    }

    public static class PrinterProfileManager
    {
        private static List<PrinterProfile> profiles;

        public static List<PrinterProfile> GetDefaultProfiles()
        {
            if (profiles == null)
            {
                profiles = new List<PrinterProfile>
                {
                    // Label Panel - Zebra 110Xi4 600DPI
                    new PrinterProfile
                    {
                        Name = "Label Panel",
                        PrinterModel = "Zebra 110Xi4",
                        DPI = 600,
                        DefaultWidthMM = 100,
                        DefaultHeightMM = 50,
                        IPAddress = "192.168.1.101",
                        Port = 9100,
                        Description = "High-resolution labels for panel identification",
                        Category = "Manufacturing"
                    },

                    // Label PCB - Zebra 110Xi4 600DPI
                    new PrinterProfile
                    {
                        Name = "Label PCB",
                        PrinterModel = "Zebra 110Xi4",
                        DPI = 600,
                        DefaultWidthMM = 50,
                        DefaultHeightMM = 30,
                        IPAddress = "192.168.1.102",
                        Port = 9100,
                        Description = "Small labels for PCB identification with QR codes",
                        Category = "Manufacturing"
                    },

                    // Label GR - Xprinter 420B
                    new PrinterProfile
                    {
                        Name = "Label GR",
                        PrinterModel = "Xprinter 420B",
                        DPI = 203,
                        DefaultWidthMM = 100,
                        DefaultHeightMM = 70,
                        IPAddress = "192.168.1.103",
                        Port = 9100,
                        Description = "Goods Receipt labels for warehouse",
                        Category = "Warehouse"
                    },

                    // Label Reel - Zebra 110Xi4 600DPI
                    new PrinterProfile
                    {
                        Name = "Label Reel",
                        PrinterModel = "Zebra 110Xi4",
                        DPI = 600,
                        DefaultWidthMM = 80,
                        DefaultHeightMM = 40,
                        IPAddress = "192.168.1.104",
                        Port = 9100,
                        Description = "Labels for component reels",
                        Category = "Manufacturing"
                    },

                    // Label Lot Card - Epson APD 459E
                    new PrinterProfile
                    {
                        Name = "Label Lot Card",
                        PrinterModel = "Epson APD 459E",
                        DPI = 203,
                        DefaultWidthMM = 105,
                        DefaultHeightMM = 148,
                        IPAddress = "192.168.1.105",
                        Port = 9100,
                        Description = "A6 size lot card labels",
                        Category = "Manufacturing"
                    },

                    // Label Tray - Zebra 110Xi4 600DPI
                    new PrinterProfile
                    {
                        Name = "Label Tray",
                        PrinterModel = "Zebra 110Xi4",
                        DPI = 600,
                        DefaultWidthMM = 100,
                        DefaultHeightMM = 60,
                        IPAddress = "192.168.1.106",
                        Port = 9100,
                        Description = "Labels for storage trays",
                        Category = "Manufacturing"
                    },

                    // Label GR Batch - Zebra 110Xi4 600DPI
                    new PrinterProfile
                    {
                        Name = "Label GR Batch",
                        PrinterModel = "Zebra 110Xi4",
                        DPI = 600,
                        DefaultWidthMM = 100,
                        DefaultHeightMM = 75,
                        IPAddress = "192.168.1.107",
                        Port = 9100,
                        Description = "Batch labels for goods receipt",
                        Category = "Warehouse"
                    }
                };
            }

            return profiles;
        }

        public static PrinterProfile GetProfile(string name)
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static List<PrinterProfile> GetProfilesByCategory(string category)
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public static List<string> GetCategories()
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        }

        public static List<string> GetPrinterModels()
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.Select(p => p.PrinterModel).Distinct().OrderBy(m => m).ToList();
        }

        public static void AddCustomProfile(PrinterProfile profile)
        {
            if (profiles == null)
            {
                GetDefaultProfiles();
            }

            // Check if profile with same name exists
            var existing = profiles.FirstOrDefault(p => p.Name.Equals(profile.Name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                profiles.Remove(existing);
            }

            profiles.Add(profile);
        }

        public static bool RemoveProfile(string name)
        {
            if (profiles == null)
            {
                GetDefaultProfiles();
            }

            var profile = profiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (profile != null)
            {
                profiles.Remove(profile);
                return true;
            }

            return false;
        }

        public static PrinterProfile CreateCustomProfile(string name, string printerModel, int dpi,
            int widthMM, int heightMM, string ipAddress = "192.168.1.100", int port = 9100)
        {
            return new PrinterProfile
            {
                Name = name,
                PrinterModel = printerModel,
                DPI = dpi,
                DefaultWidthMM = widthMM,
                DefaultHeightMM = heightMM,
                IPAddress = ipAddress,
                Port = port,
                Description = "Custom printer profile",
                Category = "Custom"
            };
        }

        // Helper method to convert MM to Pixels
        public static int MMToPixels(double mm, int dpi)
        {
            return (int)(mm * dpi / 25.4);
        }

        // Helper method to convert Pixels to MM
        public static double PixelsToMM(int pixels, int dpi)
        {
            return pixels * 25.4 / dpi;
        }

        // Get printer profile by DPI
        public static List<PrinterProfile> GetProfilesByDPI(int dpi)
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.Where(p => p.DPI == dpi).ToList();
        }

        // Get printer profile by model
        public static List<PrinterProfile> GetProfilesByModel(string model)
        {
            var allProfiles = GetDefaultProfiles();
            return allProfiles.Where(p => p.PrinterModel.Equals(model, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
