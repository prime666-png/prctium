using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ScreenCinema
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private readonly SessionCalculator calculator = new SessionCalculator();

        private readonly TextBox txtEmployee = new TextBox { Left = 110, Top = 45, Width = 280 };
        private readonly TextBox txtHall = new TextBox { Left = 110, Top = 80, Width = 280 };
        private readonly TextBox txtSeats = new TextBox { Left = 110, Top = 115, Width = 280 };
        private readonly TextBox txtFormat = new TextBox { Left = 110, Top = 150, Width = 280 };
        private readonly TextBox txtSession = new TextBox { Left = 110, Top = 185, Width = 280 };
        private readonly Button btnCalc = new Button { Text = "Рассчитать", Left = 110, Top = 225, Width = 135, Height = 30 };
        private readonly Button btnClear = new Button { Text = "Очистить", Left = 255, Top = 225, Width = 135, Height = 30 };
        private readonly Button btnTransfer = new Button { Text = "Передать на телефон", Left = 110, Top = 262, Width = 280, Height = 30 };
        private readonly Label lblResult = new Label { Left = 20, Top = 302, Width = 460, Height = 24, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        private readonly TextBox txtHistory = new TextBox
        {
            Left = 20,
            Top = 352,
            Width = 460,
            Height = 130,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White,
            Text = "История пуста"
        };

        public MainForm()
        {
            Text = "Киносеть «Экран»";
            ClientSize = new Size(500, 502);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Билетный сбор сеанса", Left = 20, Top = 12, Width = 360, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
            Controls.Add(new Label { Text = "Сотрудник", Left = 20, Top = 48, Width = 85 });
            Controls.Add(new Label { Text = "Зал", Left = 20, Top = 83, Width = 85 });
            Controls.Add(new Label { Text = "Места", Left = 20, Top = 118, Width = 85 });
            Controls.Add(new Label { Text = "Формат", Left = 20, Top = 153, Width = 85 });
            Controls.Add(new Label { Text = "Сеанс", Left = 20, Top = 188, Width = 85 });
            Controls.Add(new Label { Text = "История запросов", Left = 20, Top = 330, Width = 200 });

            Controls.AddRange(new Control[]
            {
                txtEmployee, txtHall, txtSeats, txtFormat, txtSession,
                btnCalc, btnClear, btnTransfer, lblResult, txtHistory
            });

            txtEmployee.Text = getCurrentUser();
            txtHistory.Text = calculator.LoadHistoryText();

            btnCalc.Click += OnCalculate;
            btnClear.Click += OnClearHistory;
            btnTransfer.Click += OnTransferToPhone;
        }

        private string getCurrentUser()
        {
            try
            {
                return Environment.UserName ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private void OnCalculate(object sender, EventArgs e)
        {
            string employee = txtEmployee.Text.Trim();
            string hall = txtHall.Text.Trim();
            string seatsStr = txtSeats.Text.Trim();
            string format = txtFormat.Text.Trim();
            string session = txtSession.Text.Trim().ToLower();

            lblResult.Text = calculator.ProcessRequest(employee, hall, seatsStr, format, session);
            txtHistory.Text = calculator.GetHistoryText();
        }

        private void OnClearHistory(object sender, EventArgs e)
        {
            string employee = txtEmployee.Text.Trim();
            txtHistory.Text = calculator.ClearHistory(employee);
        }

        private void OnTransferToPhone(object sender, EventArgs e)
        {
            List<TransferFrame> frames = calculator.GetTransferFrames();
            using (QrTransferForm dialog = new QrTransferForm(frames))
            {
                dialog.ShowDialog(this);
            }
        }
    }

    public class QrTransferForm : Form
    {
        private readonly List<TransferFrame> frames;
        private readonly PictureBox picQr = new PictureBox { Left = 50, Top = 20, Width = 240, Height = 240, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        private readonly Label lblCaption = new Label { Left = 20, Top = 272, Width = 300, Height = 28, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        private readonly Button btnStop = new Button { Text = "Остановить передачу", Left = 85, Top = 310, Width = 170, Height = 32 };
        private readonly Timer timer = new Timer { Interval = 2000 };
        private int currentIndex = 0;

        public QrTransferForm(List<TransferFrame> frames)
        {
            this.frames = frames;
            Text = "Передача на телефон (QR)";
            ClientSize = new Size(340, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[] { picQr, lblCaption, btnStop });

            btnStop.Click += (s, e) => Close();
            timer.Tick += (s, e) =>
            {
                currentIndex = (currentIndex + 1) % this.frames.Count;
                ShowCurrentFrame();
            };
            FormClosed += (s, e) => timer.Stop();

            ShowCurrentFrame();
            timer.Start();
        }

        private void ShowCurrentFrame()
        {
            if (frames == null || frames.Count == 0)
                return;

            TransferFrame frame = frames[currentIndex];
            lblCaption.Text = frame.Caption;
            if (picQr.Image != null)
                picQr.Image.Dispose();
            picQr.Image = RenderQrBitmap(frame.Payload, 240);
        }

        private Bitmap RenderQrBitmap(string payload, int size)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload ?? string.Empty, QRCodeGenerator.ECCLevel.M))
            using (QRCode qrCode = new QRCode(qrCodeData))
            using (Bitmap raw = qrCode.GetGraphic(8))
            {
                return new Bitmap(raw, new Size(size, size));
            }
        }
    }
}
