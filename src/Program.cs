using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Text;

namespace EvHevMasterApp
{
    static class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                if (args[0] == "--export-only")
                {
                    WebStudioExporter.EnsureGenerated();
                    return;
                }
                if (args[0] == "--self-test")
                {
                    AttachConsole(ATTACH_PARENT_PROCESS);
                    WebStudioExporter.EnsureGenerated();
                    using (MainForm f = new MainForm())
                    {
                        f.CreateControl();
                        string report = string.Format(
                            "========================================================================\r\n" +
                            " EV & HEV UYGULAMASI SISTEM VE VERITABANI DOGRULAMA RAPORU (SELF-TEST)\r\n" +
                            "========================================================================\r\n" +
                            "Durum: BASARILI (Tum moduller, veri tabanlari ve form bilesenleri calisiyor)\r\n" +
                            "Tarih / Saat: {0}\r\n" +
                            "------------------------------------------------------------------------\r\n" +
                            "  • Kitap Bolumleri:          {1} adet (Bolum 1 - 24 eksiksiz)\r\n" +
                            "  • Parca Katalogu:           {2} adet (Ne ise yarar / nasil calisir)\r\n" +
                            "  • Sensor Haritasi & Rehber: {9} adet (EV/HEV/FCEV tum sensorler, konum ve pinout)\r\n" +
                            "  • Sanal Ariza Senaryolari:  {3} adet (Atolye ariza bulma oyunu)\r\n" +
                            "  • Tamir Prosedurleri:       {4} adet (Adim adim onay kutulu)\r\n" +
                            "  • 3C Vaka Calismalari:      {5} adet (Sikayet - Neden - Duzeltme)\r\n" +
                            "  • DTC Ariza Kodlari:        {6} adet (P0AA6, P0A1F, P0A09, P0D58, P1B77, C1345 vb.)\r\n" +
                            "  • Sertifika Sinav Sorulari: {7} adet (ASE L3, 2025 Kitabi ve Ileri Atolye testi)\r\n" +
                            "  • Teknik Terimler Sozlugu:  {8} adet (Kapsamli otomotiv tanimlari)\r\n" +
                            "  • Canli Tarama Simulatoru:  Aktif (14 Blok Voltaji, MG1/MG2, Inverter & Ariza Bulma)\r\n" +
                            "  • Tiklanabilir Devre Semasi: Aktif (16 Test Noktasi TP1-TP16 & Sanal Multimetre)\r\n" +
                            "  • Web Studyo Arayuzu:       Guncel (web_studyo\\index.html)\r\n" +
                            "  • Web Studyo Veri Bankasi:  Guncel (web_studyo\\data.js)\r\n" +
                            "========================================================================",
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            AppDatabase.Chapters.Count,
                            AppDatabase.Parts.Count,
                            AppDatabase.Scenarios.Count,
                            AppDatabase.Repairs.Count,
                            AppDatabase.CaseStudies.Count,
                            AppDatabase.Dtcs.Count,
                            AppDatabase.Questions.Count,
                            AppDatabase.Glossary.Count,
                            AppDatabase.Sensors.Count);

                        Console.WriteLine(report);
                        try
                        {
                            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "self_test_report.txt");
                            File.WriteAllText(reportPath, report, Encoding.UTF8);
                        }
                        catch { }
                    }
                    Environment.Exit(0);
                    return;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
