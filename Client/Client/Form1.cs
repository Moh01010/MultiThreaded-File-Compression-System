using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Client
{
    public partial class Form1 : Form
    {
        Socket sock;
        NetworkStream ns;

        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // Browse
        // =========================

        private void btnBrowse_Click_1(object sender,EventArgs e)
        {
            OpenFileDialog ofd =
                new OpenFileDialog();

            if (ofd.ShowDialog()
                == DialogResult.OK)
            {
                txtFilePath.Text =
                    ofd.FileName;
            }
        }

        // =========================
        // Connect
        // =========================

        private async void btnConnect_Click_1(object sender,EventArgs e)
        {
            try
            {
                sock = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);

                await sock.ConnectAsync(
                    new IPEndPoint(
                        IPAddress.Parse("127.0.0.1"),
                        9050));

                ns = new NetworkStream(sock);

                Log("Connected");
            }
            catch (Exception ex)
            {
                Log(ex.Message);
            }
        }

        // =========================
        // Send File
        // =========================

        private async void btnSend_Click_1(object sender,EventArgs e)
        {
            try
            {
                string path =
                    txtFilePath.Text;

                byte[] fileData =
                    File.ReadAllBytes(path);

                // =====================
                // Send File Size
                // =====================

                byte[] size =
                    BitConverter.GetBytes(
                        (long)fileData.Length);

                await ns.WriteAsync(
                    size,
                    0,
                    size.Length);

                // =====================
                // Send File
                // =====================

                await ns.WriteAsync(
                    fileData,
                    0,
                    fileData.Length);

                Log("File Sent");

                // =====================
                // Receive Compressed Size
                // =====================

                byte[] compressedSizeBuffer =
                    new byte[8];

                await ns.ReadAsync(
                    compressedSizeBuffer,
                    0,
                    8);

                long compressedSize =
                    BitConverter.ToInt64(
                        compressedSizeBuffer,
                        0);

                // =====================
                // Receive Compressed File
                // =====================

                byte[] compressedData =
                    new byte[compressedSize];

                int total = 0;

                while (total < compressedSize)
                {
                    int read =
                        await ns.ReadAsync(
                            compressedData,
                            total,
                            (int)(compressedSize - total));

                    total += read;

                    progressBar1.Value =
                        (int)((total * 100)
                        / compressedSize);
                }

                // =====================
                // Save Compressed File
                // =====================

                string savePath =
                    path + ".gz";

                File.WriteAllBytes(
                    savePath,
                    compressedData);

                Log("Compressed File Saved");
                Log(savePath);

                MessageBox.Show(
                    "Done");
            }
            catch (Exception ex)
            {
                Log(ex.Message);
            }
        }

        // =========================
        // Log
        // =========================

        void Log(string msg)
        {
            txtLog.AppendText(
                msg + Environment.NewLine);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}