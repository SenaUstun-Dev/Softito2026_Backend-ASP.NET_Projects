using System;
using System.Collections.Generic;

namespace Dapper_MagicShop.ViewModels
{
    public class AtelierReportRow
    {
        public int AtelierId { get; set; }
        public string AtelierName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int ApprenticeCount { get; set; }
        public int TotalSpellsDiscovered { get; set; }
    }

    public class ForbiddenSpellsReportRow
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int TotalSpells { get; set; }
        public int ForbiddenSpellCount { get; set; }
    }

    public class MentorReportRow
    {
        public int MentorId { get; set; }
        public string MentorName { get; set; } = string.Empty;
        public int ApprenticeCount { get; set; }
        public double AverageApprenticeId { get; set; }
    }

    public class SpellIntensityReportRow
    {
        public string BaseElement { get; set; } = string.Empty;
        public int SpellCount { get; set; }
        public double AverageIntensity { get; set; }
        public int ForbiddenCount { get; set; }
    }

    public class InactiveWitchReportRow
    {
        public int WitchId { get; set; }
        public string WitchName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class AdminReportViewModel
    {
        public IEnumerable<AtelierReportRow> AtelierAverages { get; set; } = new List<AtelierReportRow>();
        public IEnumerable<ForbiddenSpellsReportRow> ForbiddenSpells { get; set; } = new List<ForbiddenSpellsReportRow>();
        public IEnumerable<MentorReportRow> MentorApprentices { get; set; } = new List<MentorReportRow>();
        public IEnumerable<SpellIntensityReportRow> SpellIntensity { get; set; } = new List<SpellIntensityReportRow>();
        public IEnumerable<InactiveWitchReportRow> InactiveWitches { get; set; } = new List<InactiveWitchReportRow>();
    }
}
