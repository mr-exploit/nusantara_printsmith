using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace labelPrinting
{
    public class NetworkPrinter
    {
        public string IPAddress { get; set; }
        public int Port { get; set; } = 9100; // Default ZPL port

        public NetworkPrinter(string ipAddress, int port = 9100)
        {
            IPAddress = ipAddress;
            Port = port;
        }

        public async Task<bool> SendZPLAsync(string zplCode)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    await client.ConnectAsync(IPAddress, Port);

                    using (var stream = client.GetStream())
                    {
                        byte[] data = Encoding.UTF8.GetBytes(zplCode);
                        await stream.WriteAsync(data, 0, data.Length);
                        await stream.FlushAsync();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool SendZPL(string zplCode)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    client.Connect(IPAddress, Port);

                    using (var stream = client.GetStream())
                    {
                        byte[] data = Encoding.UTF8.GetBytes(zplCode);
                        stream.Write(data, 0, data.Length);
                        stream.Flush();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<string> GetPrinterStatusAsync()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    await client.ConnectAsync(IPAddress, Port);

                    using (var stream = client.GetStream())
                    {
                        // Send status request command
                        byte[] statusCommand = Encoding.UTF8.GetBytes("~HQES");
                        await stream.WriteAsync(statusCommand, 0, statusCommand.Length);

                        // Read response
                        byte[] buffer = new byte[1024];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        return Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}