using System;
using System.IO;
using System.Text;
using System.Diagnostics;

namespace EvHevMasterApp
{
    public static class WebStudioExporter
    {
        public static string GetStudioHtmlPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string studioDir = Path.Combine(baseDir, "web_studyo");
            if (!Directory.Exists(studioDir))
                Directory.CreateDirectory(studioDir);
            return Path.Combine(studioDir, "index.html");
        }

        public static void EnsureGenerated()
        {
            try
            {
                AppDatabase.Initialize();
                string htmlPath = GetStudioHtmlPath();
                string dir = Path.GetDirectoryName(htmlPath);
                string dataJsPath = Path.Combine(dir, "data.js");
                WriteDataJs(dataJsPath);
            }
            catch
            {
                // Ignore export errors if read-only
            }
        }

        public static void LaunchInBrowser()
        {
            EnsureGenerated();
            string htmlPath = GetStudioHtmlPath();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "msedge.exe",
                    Arguments = "--app=\"" + new Uri(htmlPath).AbsoluteUri + "\" --window-size=1440,900",
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch
            {
                Process.Start(new ProcessStartInfo { FileName = htmlPath, UseShellExecute = true });
            }
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n");
        }

        private static string EscArr(string[] arr)
        {
            if (arr == null || arr.Length == 0) return "[]";
            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(Esc(arr[i])).Append("\"");
            }
            sb.Append("]");
            return sb.ToString();
        }

        private static void WriteDataJs(string path)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("window.EV_DB = {");

            // Chapters
            sb.AppendLine("  chapters: [");
            for (int i = 0; i < AppDatabase.Chapters.Count; i++)
            {
                var c = AppDatabase.Chapters[i];
                sb.AppendLine("    {");
                sb.AppendFormat("      number: {0}, title: \"{1}\", subtitle: \"{2}\", category: \"{3}\",\n", c.Number, Esc(c.Title), Esc(c.Subtitle), Esc(c.Category));
                sb.AppendFormat("      overview: \"{0}\", howItWorks: \"{1}\",\n", Esc(c.Overview), Esc(c.SystemHowItWorks));
                sb.AppendFormat("      warnings: {0}, diag: {1},\n", EscArr(c.CriticalWarnings), EscArr(c.DiagnosticSummary));
                sb.AppendLine("      sections: [");
                for (int j = 0; j < c.Sections.Count; j++)
                {
                    var s = c.Sections[j];
                    sb.AppendFormat("        {{ title: \"{0}\", content: \"{1}\", specs: \"{2}\", points: {3} }}{4}\n",
                        Esc(s.Title), Esc(s.Content), Esc(s.TechnicalSpecs), EscArr(s.KeyPoints), j < c.Sections.Count - 1 ? "," : "");
                }
                sb.AppendLine("      ]");
                sb.AppendLine(i < AppDatabase.Chapters.Count - 1 ? "    }," : "    }");
            }
            sb.AppendLine("  ],");

            // Parts
            sb.AppendLine("  parts: [");
            for (int i = 0; i < AppDatabase.Parts.Count; i++)
            {
                var p = AppDatabase.Parts[i];
                sb.AppendFormat("    {{ id: \"{0}\", name: \"{1}\", eng: \"{2}\", cat: \"{3}\", ch: {4}, loc: \"{5}\", what: \"{6}\", how: \"{7}\", structure: \"{8}\", values: \"{9}\", symptoms: \"{10}\", dtcs: {11}, test: \"{12}\", repair: \"{13}\" }}{14}\n",
                    Esc(p.Id), Esc(p.Name), Esc(p.EnglishName), Esc(p.SystemCategory), p.ChapterNumber, Esc(p.Location),
                    Esc(p.WhatItDoes), Esc(p.HowItWorks), Esc(p.InternalStructure), Esc(p.NormalValues),
                    Esc(p.FailureSymptoms), EscArr(p.RelatedDtcs), Esc(p.HowToTest), Esc(p.HowToRepairOrReplace),
                    i < AppDatabase.Parts.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Repairs
            sb.AppendLine("  repairs: [");
            for (int i = 0; i < AppDatabase.Repairs.Count; i++)
            {
                var r = AppDatabase.Repairs[i];
                sb.AppendFormat("    {{ id: \"{0}\", title: \"{1}\", cat: \"{2}\", risk: \"{3}\", tools: \"{4}\", symptoms: \"{5}\", causes: \"{6}\", steps: {7}, verify: \"{8}\", tips: \"{9}\" }}{10}\n",
                    Esc(r.Id), Esc(r.Title), Esc(r.SystemCategory), Esc(r.RiskLevel), Esc(r.RequiredPpeAndTools),
                    Esc(r.Symptoms), Esc(r.RootCauses), EscArr(r.StepByStepProcedure), Esc(r.VerificationAndCalibration), Esc(r.CriticalTechTips),
                    i < AppDatabase.Repairs.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Cases
            sb.AppendLine("  cases: [");
            for (int i = 0; i < AppDatabase.CaseStudies.Count; i++)
            {
                var cs = AppDatabase.CaseStudies[i];
                sb.AppendFormat("    {{ id: \"{0}\", title: \"{1}\", vehicle: \"{2}\", ch: {3}, complaint: \"{4}\", cause: \"{5}\", correction: \"{6}\", lesson: \"{7}\" }}{8}\n",
                    Esc(cs.Id), Esc(cs.Title), Esc(cs.Vehicle), cs.ChapterNumber, Esc(cs.Complaint), Esc(cs.Cause), Esc(cs.Correction), Esc(cs.TechnicalLesson),
                    i < AppDatabase.CaseStudies.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // DTCs
            sb.AppendLine("  dtcs: [");
            for (int i = 0; i < AppDatabase.Dtcs.Count; i++)
            {
                var d = AppDatabase.Dtcs[i];
                sb.AppendFormat("    {{ code: \"{0}\", sys: \"{1}\", title: \"{2}\", sub: \"{3}\", desc: \"{4}\", symp: \"{5}\", causes: {6}, steps: {7}, fix: \"{8}\" }}{9}\n",
                    Esc(d.Code), Esc(d.System), Esc(d.Title), Esc(d.SubCodesExplanation), Esc(d.DetailedDescription),
                    Esc(d.SymptomsAndFailSafe), EscArr(d.PossibleCauses), EscArr(d.DiagnosticSteps), Esc(d.HowToFix),
                    i < AppDatabase.Dtcs.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Questions
            sb.AppendLine("  questions: [");
            for (int i = 0; i < AppDatabase.Questions.Count; i++)
            {
                var q = AppDatabase.Questions[i];
                sb.AppendFormat("    {{ num: {0}, src: \"{1}\", q: \"{2}\", a: \"{3}\", b: \"{4}\", c: \"{5}\", d: \"{6}\", ans: \"{7}\", exp: \"{8}\" }}{9}\n",
                    q.Number, Esc(q.Source), Esc(q.Question), Esc(q.OptionA), Esc(q.OptionB), Esc(q.OptionC), Esc(q.OptionD), Esc(q.CorrectOption), Esc(q.Explanation),
                    i < AppDatabase.Questions.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Glossary
            sb.AppendLine("  glossary: [");
            for (int i = 0; i < AppDatabase.Glossary.Count; i++)
            {
                var g = AppDatabase.Glossary[i];
                sb.AppendFormat("    {{ term: \"{0}\", eng: \"{1}\", tr: \"{2}\", cat: \"{3}\", def: \"{4}\" }}{5}\n",
                    Esc(g.Term), Esc(g.EnglishExpansion), Esc(g.TurkishTitle), Esc(g.Category), Esc(g.Definition),
                    i < AppDatabase.Glossary.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Scenarios (Virtual Fault-Finding Game)
            sb.AppendLine("  scenarios: [");
            for (int i = 0; i < AppDatabase.Scenarios.Count; i++)
            {
                var sc = AppDatabase.Scenarios[i];
                string[] opts = sc.RepairOptions ?? new string[] { "", "", "", "" };
                string ansLetter = sc.CorrectOptionIndex == 0 ? "A" : (sc.CorrectOptionIndex == 1 ? "B" : (sc.CorrectOptionIndex == 2 ? "C" : "D"));
                sb.AppendFormat("    {{ id: \"{0}\", title: \"{1}\", vehicle: \"{2}\", diff: \"{3}\", complaint: \"{4}\", visual: \"{5}\", dtc: \"{6}\", pid: \"{7}\", dmm: \"{8}\", meg: \"{9}\", dso: \"{10}\", mech: \"{11}\", hint: \"{12}\", optA: \"{13}\", optB: \"{14}\", optC: \"{15}\", optD: \"{16}\", ans: \"{17}\", exp: \"{18}\" }}{19}\n",
                    Esc(sc.Id), Esc(sc.Title), Esc(sc.Vehicle), Esc(sc.Difficulty), Esc(sc.CustomerComplaint),
                    Esc(sc.VisualInspectionResult), Esc(sc.ScanDtcResult), Esc(sc.ScanPidResult), Esc(sc.DmmResult),
                    Esc(sc.MegohmResult), Esc(sc.DsoResult), Esc(sc.MechanicalTestResult), Esc(sc.TechHint),
                    opts.Length > 0 ? Esc(opts[0]) : "", opts.Length > 1 ? Esc(opts[1]) : "",
                    opts.Length > 2 ? Esc(opts[2]) : "", opts.Length > 3 ? Esc(opts[3]) : "",
                    ansLetter, Esc(sc.DetailedExplanation + "\n\nEn Verimli Teşhis Yolu: " + sc.OptimalPath),
                    i < AppDatabase.Scenarios.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ],");

            // Sensors (30 EV/HEV/FCEV Sensors Encyclopedia & Vehicle Location Map)
            sb.AppendLine("  sensors: [");
            for (int i = 0; i < AppDatabase.Sensors.Count; i++)
            {
                var sn = AppDatabase.Sensors[i];
                sb.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,
                    "    {{ id: \"{0}\", name: \"{1}\", eng: \"{2}\", cat: \"{3}\", zone: \"{4}\", loc: \"{5}\", type: \"{6}\", pinout: \"{7}\", what: \"{8}\", how: \"{9}\", specs: \"{10}\", symp: \"{11}\", dtcs: {12}, test: \"{13}\", mx: {14:0.00}, my: {15:0.00} }}{16}\n",
                    Esc(sn.Id), Esc(sn.Name), Esc(sn.EnglishName), Esc(sn.SystemCategory), Esc(sn.VehicleZone),
                    Esc(sn.ExactLocation), Esc(sn.SensorType), Esc(sn.PinoutAndWiring), Esc(sn.WhatItDoes),
                    Esc(sn.HowItWorks), Esc(sn.NormalSpecs), Esc(sn.FailureSymptoms), EscArr(sn.RelatedDtcs),
                    Esc(sn.HowToTest), sn.MapX, sn.MapY,
                    i < AppDatabase.Sensors.Count - 1 ? "," : "");
            }
            sb.AppendLine("  ]");
            sb.AppendLine("};");

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
