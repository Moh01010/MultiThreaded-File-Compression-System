using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

class Server
{
    static async Task Main()
    {
        Socket server = new Socket(
            AddressFamily.InterNetwork,
            SocketType.Stream,
            ProtocolType.Tcp);

        server.Bind(
            new IPEndPoint(IPAddress.Any, 9050));

        server.Listen(10);

        Console.WriteLine("Server Started...");

        while (true)
        {
            Socket client =
                await server.AcceptAsync();

            Console.WriteLine("Client Connected");

            // Multi-thread
            _ = Task.Run(() =>
                HandleClient(client));
        }
    }

    static async Task HandleClient(Socket client)
    {
        try
        {
            NetworkStream ns =
                new NetworkStream(client);

            // =========================
            // Receive File Size
            // =========================

            byte[] sizeBuffer = new byte[8];

            await ns.ReadAsync(sizeBuffer, 0, 8);

            long fileSize =
                BitConverter.ToInt64(sizeBuffer, 0);

            Console.WriteLine(
                "Receiving File...");

            // =========================
            // Receive File
            // =========================

            byte[] fileBuffer =
                new byte[fileSize];

            int total = 0;

            while (total < fileSize)
            {
                int read =
                    await ns.ReadAsync(
                        fileBuffer,
                        total,
                        (int)(fileSize - total));

                total += read;
            }

            Console.WriteLine(
                "File Received");

            // =========================
            // Compress File
            // =========================

            byte[] compressedData;

            using (MemoryStream output =
                new MemoryStream())
            {
                using (GZipStream gzip =
                    new GZipStream(
                        output,
                        CompressionMode.Compress))
                {
                    gzip.Write(
                        fileBuffer,
                        0,
                        fileBuffer.Length);
                }

                compressedData =
                    output.ToArray();
            }

            Console.WriteLine(
                "Compression Done");

            // =========================
            // Send Compressed Size
            // =========================

            byte[] compressedSize =
                BitConverter.GetBytes(
                    (long)compressedData.Length);

            await ns.WriteAsync(
                compressedSize,
                0,
                compressedSize.Length);

            // =========================
            // Send Compressed File
            // =========================

            await ns.WriteAsync(
                compressedData,
                0,
                compressedData.Length);

            Console.WriteLine(
                "Compressed File Sent");

            ns.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}