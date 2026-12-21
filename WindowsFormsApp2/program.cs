using System;
using System.Drawing;
using System.Windows.Forms;
using ScreenCinema;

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
        private readonly Label lblResult = new Label { Left = 20, Top = 268, Width = 460, Height = 26, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        private readonly TextBox txtHistory = new TextBox
        {
            Left = 20,
            Top = 320,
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
            ClientSize = new Size(500, 470);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Билетный сбор сеанса", Left = 20, Top = 12, Width = 360, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
            Controls.Add(new Label { Text = "Сотрудник", Left = 20, Top = 48, Width = 85 });
            Controls.Add(new Label { Text = "Зал", Left = 20, Top = 83, Width = 85 });
            Controls.Add(new Label { Text = "Места", Left = 20, Top = 118, Width = 85 });
            Controls.Add(new Label { Text = "Формат", Left = 20, Top = 153, Width = 85 });
            Controls.Add(new Label { Text = "Сеанс", Left = 20, Top = 188, Width = 85 });
            Controls.Add(new Label { Text = "История запросов", Left = 20, Top = 298, Width = 200 });

            Controls.AddRange(new Control[]
            {
                txtEmployee, txtHall, txtSeats, txtFormat, txtSession,
                btnCalc, btnClear, lblResult, txtHistory
            });

            txtEmployee.Text = getCurrentUser();
            txtHistory.Text = calculator.LoadHistoryText();

            btnCalc.Click += OnCalculate;
            btnClear.Click += OnClearHistory;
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
    }
}