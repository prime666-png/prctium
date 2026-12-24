using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QRCoder;
namespace ScreenCinema
{
    public class TransferFrame
    {
        public string Caption { get; set; }
        public string Payload { get; set; }
    }

    public class SessionCalculator
    {
        private static readonly Dictionary<string, int> FormatPrices = new Dictionary<string, int>
        {
            { "2D", 350 },
            { "3D", 480 },
            { "IMAX", 700 }
        };

        private const int MorningDivisor = 2;

        private readonly string historyFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "history.txt");
        private readonly string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "journal.log");
        private readonly List<string> historyLines = new List<string>();

        public string LoadHistoryText()
        {
            historyLines.Clear();
            if (File.Exists(historyFilePath))
            {
                string[] lines = File.ReadAllLines(historyFilePath, Encoding.UTF8);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        historyLines.Add(line);
                }
            }

            return GetHistoryText();
        }

        public string GetHistoryText()
        {
            return historyLines.Count > 0
                ? string.Join(Environment.NewLine, historyLines)
                : "История пуста";
        }

        public List<TransferFrame> GetTransferFrames()
        {
            List<string> chunks = new List<string>();
            foreach (string h in historyLines)
                chunks.Add("H|" + h);

            if (File.Exists(logFilePath))
            {
                string[] logs = File.ReadAllLines(logFilePath, Encoding.UTF8);
                foreach (string l in logs)
                {
                    if (!string.IsNullOrWhiteSpace(l))
                        chunks.Add("L|" + l);
                }
            }

            List<TransferFrame> frames = new List<TransferFrame>();
            int total = chunks.Count;
            frames.Add(new TransferFrame
            {
                Caption = "Начало",
                Payload = string.Format("START|{0}", total)
            });

            for (int i = 0; i < total; i++)
            {
                frames.Add(new TransferFrame
                {
                    Caption = string.Format("Кусок {0} из {1}", i + 1, total),
                    Payload = string.Format("CHUNK|{0}|{1}|{2}", i + 1, total, chunks[i])
                });
            }

            frames.Add(new TransferFrame
            {
                Caption = "Конец",
                Payload = "END"
            });

            return frames;
        }

        public string ProcessRequest(string employee, string hall, string seatsStr, string format, string session)
        {
            if (!inputAccepted(hall, seatsStr, format, session))
            {
                string rejectMessage = showReject();
                string errorEntry = formatEntry(employee, hall, seatsStr, format, session, rejectMessage);
                writeLog("ERROR", errorEntry);
                return rejectMessage;
            }

            int price = priceOfFormat(format);
            if (isMorning(session))
                price = halfPrice(price);

            int total = lineTotal(seatsStr, price);
            string message = showResult(total);
            string entry = addHistoryLine(employee, hall, seatsStr, format, session, message);
            writeLog("INFO", entry);
            return message;
        }

        public string ClearHistory(string employee)
        {
            historyLines.Clear();
            File.WriteAllText(historyFilePath, string.Empty, Encoding.UTF8);

            string time = DateTime.Now.ToString("HH:mm");
            string userPart = string.IsNullOrEmpty(employee) ? "" : ", " + employee;
            writeLog("INFO", string.Format("{0}{1} — История очищена", time, userPart));

            return GetHistoryText();
        }

        private string formatEntry(string employee, string hall, string seatsStr, string format, string session, string message)
        {
            string time = DateTime.Now.ToString("HH:mm");
            string userPart = string.IsNullOrEmpty(employee) ? "" : ", " + employee;
            return string.Format("{0}{1}, {2}, {3}, {4}, {5} — {6}", time, userPart, hall, seatsStr, format, session, message);
        }

        private string addHistoryLine(string employee, string hall, string seatsStr, string format, string session, string message)
        {
            string entry = formatEntry(employee, hall, seatsStr, format, session, message);
            historyLines.Add(entry);
            File.WriteAllLines(historyFilePath, historyLines, Encoding.UTF8);
            return entry;
        }

        private void writeLog(string level, string text)
        {
            string line = string.Format("[{0}] {1}", level, text);
            File.AppendAllText(logFilePath, line + Environment.NewLine, Encoding.UTF8);
        }

        private bool inputAccepted(string hall, string seatsStr, string format, string session)
        {
            int seats;
            if (string.IsNullOrEmpty(hall) || !int.TryParse(seatsStr, out seats) || seats <= 0)
                return false;

            if (!FormatPrices.ContainsKey(format))
                return false;

            if (session != "обычно" && session != "утро")
                return false;

            return true;
        }

        private int priceOfFormat(string format)
        {
            return FormatPrices[format];
        }

        private bool isMorning(string session)
        {
            return session == "утро";
        }

        private int halfPrice(int price)
        {
            return price / MorningDivisor;
        }

        private int lineTotal(string seatsStr, int price)
        {
            return int.Parse(seatsStr) * price;
        }

        private string showResult(int total)
        {
            return "Билетный сбор сеанса: " + total;
        }

        private string showReject()
        {
            return "Ввод не принят";
        }
    }
}
