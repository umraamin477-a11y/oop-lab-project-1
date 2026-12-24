using FintechEducation2.Models;

namespace FintechEducation2.Services
{
    public class ScoreCalculator
    {
        // Comma-separated text mein items ginta hai
        private static readonly string[] Ignore = { "no", "none", "n/a", "na", "nil", "-", "nothing" };

        private static int Count(string? s) =>
            (s ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Count(x => !Ignore.Contains(x.ToLower()));

        // Per-person income ke hisaab se need 0-100
        public double NeedPercent(double income, int members)
        {
            double perPerson = income / Math.Max(members, 1);
            if (perPerson <= 8000) return 100;
            if (perPerson <= 15000) return 80;
            if (perPerson <= 25000) return 60;
            if (perPerson <= 40000) return 40;
            return 20;
        }

        // Skills 0-100: 8/skill (max 5), 10/cert (max 3), 10/volunteer (max 2), 5/activity (max 2)
        public double SkillsPercent(Application a) =>
            Math.Min(Count(a.TechnicalSkills), 5) * 8 +
            Math.Min(Count(a.Certifications), 3) * 10 +
            Math.Min(Count(a.VolunteerExperience), 2) * 10 +
            Math.Min(Count(a.Extracurriculars), 2) * 5;

        // Raw fields se tamam scores nikal kar application mein bhar deta hai
        public double CalculateAll(Application a)
        {
            a.FinancialNeedScore = NeedPercent(a.MonthlyFamilyIncome, a.FamilyMembers);
            a.SkillsActivitiesScore = SkillsPercent(a);
            return CalculateTotalScore(a);
        }

        public double CalculateTotalScore(Application a)
        {
            double cgpa = Math.Clamp(a.CGPA, 0, 4) / 4.0 * 40;
            double need = Math.Clamp(a.FinancialNeedScore, 0, 100) * 0.30;
            double att = Math.Clamp(a.Attendance, 0, 100) * 0.15;
            double skills = Math.Clamp(a.SkillsActivitiesScore, 0, 100) * 0.15;
            a.TotalScore = Math.Round(cgpa + need + att + skills, 2);
            return a.TotalScore;
        }
    }
}