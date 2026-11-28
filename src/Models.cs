using System;
using System.Collections.Generic;

namespace EvHevMasterApp
{
    public class ChapterSection
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string[] KeyPoints { get; set; }
        public string TechnicalSpecs { get; set; }
    }

    public class ChapterInfo
    {
        public int Number { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Category { get; set; }
        public string DiagramType { get; set; }
        public string Overview { get; set; }
        public string SystemHowItWorks { get; set; }
        public List<ChapterSection> Sections { get; set; }
        public string[] CriticalWarnings { get; set; }
        public string[] DiagnosticSummary { get; set; }

        public ChapterInfo()
        {
            Sections = new List<ChapterSection>();
            CriticalWarnings = new string[0];
            DiagnosticSummary = new string[0];
        }
    }

    public class PartInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string EnglishName { get; set; }
        public string SystemCategory { get; set; }
        public int ChapterNumber { get; set; }
        public string Location { get; set; }
        public string DiagramType { get; set; }
        public string WhatItDoes { get; set; }
        public string HowItWorks { get; set; }
        public string InternalStructure { get; set; }
        public string NormalValues { get; set; }
        public string FailureSymptoms { get; set; }
        public string[] RelatedDtcs { get; set; }
        public string HowToTest { get; set; }
        public string HowToRepairOrReplace { get; set; }
    }

    public class RepairGuide
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string SystemCategory { get; set; }
        public string RiskLevel { get; set; }
        public string RequiredPpeAndTools { get; set; }
        public string Symptoms { get; set; }
        public string RootCauses { get; set; }
        public string[] StepByStepProcedure { get; set; }
        public string VerificationAndCalibration { get; set; }
        public string CriticalTechTips { get; set; }
    }

    public class CaseStudyInfo
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Vehicle { get; set; }
        public int ChapterNumber { get; set; }
        public string Complaint { get; set; }
        public string Cause { get; set; }
        public string Correction { get; set; }
        public string TechnicalLesson { get; set; }
    }

    public class DtcInfo
    {
        public string Code { get; set; }
        public string System { get; set; }
        public string Title { get; set; }
        public string SubCodesExplanation { get; set; }
        public string SubCodesInfo { get { return SubCodesExplanation; } set { SubCodesExplanation = value; } }
        public string DetailedDescription { get; set; }
        public string SymptomsAndFailSafe { get; set; }
        public string[] PossibleCauses { get; set; }
        public string[] DiagnosticSteps { get; set; }
        public string HowToFix { get; set; }
    }

    public class ExamQuestion
    {
        public int Number { get; set; }
        public string Source { get; set; }
        public string Question { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
        public string Explanation { get; set; }
    }

    public class GlossaryTerm
    {
        public string Term { get; set; }
        public string EnglishExpansion { get; set; }
        public string TurkishTitle { get; set; }
        public string Category { get; set; }
        public string Definition { get; set; }
    }

    public class FaultScenario
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Vehicle { get; set; }
        public string Difficulty { get; set; }
        public string SystemCategory { get; set; }
        public string CustomerComplaint { get; set; }
        public string VisualInspectionResult { get; set; }
        public string ScanDtcResult { get; set; }
        public string ScanPidResult { get; set; }
        public string DmmResult { get; set; }
        public string MegohmResult { get; set; }
        public string DsoResult { get; set; }
        public string MechanicalTestResult { get; set; }
        public string TechHint { get; set; }
        public string[] RepairOptions { get; set; }
        public int CorrectOptionIndex { get; set; }
        public string DetailedExplanation { get; set; }
        public string OptimalPath { get; set; }
    }

    public class SensorInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string EnglishName { get; set; }
        public string SystemCategory { get; set; }
        public string VehicleZone { get; set; }
        public string ExactLocation { get; set; }
        public string SensorType { get; set; }
        public string PinoutAndWiring { get; set; }
        public string WhatItDoes { get; set; }
        public string HowItWorks { get; set; }
        public string NormalSpecs { get; set; }
        public string FailureSymptoms { get; set; }
        public string[] RelatedDtcs { get; set; }
        public string HowToTest { get; set; }
        public float MapX { get; set; }
        public float MapY { get; set; }
    }

    public static class AppDatabase
    {
        public static List<ChapterInfo> Chapters = new List<ChapterInfo>();
        public static List<PartInfo> Parts = new List<PartInfo>();
        public static List<RepairGuide> Repairs = new List<RepairGuide>();
        public static List<CaseStudyInfo> CaseStudies = new List<CaseStudyInfo>();
        public static List<DtcInfo> Dtcs = new List<DtcInfo>();
        public static List<ExamQuestion> Questions = new List<ExamQuestion>();
        public static List<GlossaryTerm> Glossary = new List<GlossaryTerm>();
        public static List<FaultScenario> Scenarios = new List<FaultScenario>();
        public static List<SensorInfo> Sensors = new List<SensorInfo>();

        private static bool _initialized = false;

        public static void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            ChaptersData1_10.Load(Chapters);
            ChaptersData11_20.Load(Chapters);
            PartsData.Load(Parts);
            RepairsAndCasesData.Load(Repairs, CaseStudies);
            DtcsAndExamsData.Load(Dtcs, Questions, Glossary);
            FaultFindingGameData.Load(Scenarios);
            SensorsData.Load(Sensors);
        }
    }
}
