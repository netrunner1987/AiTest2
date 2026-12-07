namespace TenantHub.Web;

public static class JobSkillCodes
{
    public static IReadOnlyList<string> FromDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return [];

        var skills = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var mode = Mode.None;
        foreach (var raw in description.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0)
                continue;

            var closed = line.EndsWith('~');
            if (closed)
                line = line.TrimEnd('~').Trim();
            if (line.Length == 0)
            {
                mode = Mode.None;
                continue;
            }

            if (IsStop(line))
            {
                mode = Mode.None;
                continue;
            }

            if (line.Contains("expected", StringComparison.OrdinalIgnoreCase)
                && line.Contains("not", StringComparison.OrdinalIgnoreCase))
            {
                mode = Mode.Skip;
                continue;
            }

            if (Heading(line).Equals("Equipment Knowledge", StringComparison.OrdinalIgnoreCase))
            {
                mode = Mode.Equipment;
                continue;
            }

            if (IsSkillHeader(line))
            {
                mode = Mode.Skills;
                continue;
            }

            if (mode is Mode.None or Mode.Skip || line.EndsWith(':'))
            {
                if (closed)
                    mode = Mode.None;
                continue;
            }

            var skill = line.TrimEnd('.').Trim();
            if (skill.Length > 0 && seen.Add(skill))
                skills.Add(skill);
            if (closed)
                mode = Mode.None;
        }

        return skills;
    }

    private enum Mode { None, Skills, Equipment, Skip }

    private static string Heading(string line) => line.Trim().TrimEnd(':').Trim();

    private static bool IsSkillHeader(string line)
    {
        var heading = Heading(line);
        return heading.Contains("REQUIRED SKILLS", StringComparison.OrdinalIgnoreCase)
            || heading.Contains("DESIRED SKILLS", StringComparison.OrdinalIgnoreCase)
            || heading.Equals("Preferred Qualifications", StringComparison.OrdinalIgnoreCase)
            || heading.StartsWith("Knowledge & Skill", StringComparison.OrdinalIgnoreCase)
            || heading.StartsWith("Knowledge and Skill", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsStop(string line)
    {
        var heading = Heading(line);
        return heading.Contains("POSITION RESPONSIBILITIES", StringComparison.OrdinalIgnoreCase)
            || heading.Contains("REQUIRED EDUCATION", StringComparison.OrdinalIgnoreCase)
            || heading.StartsWith("WORK HOURS", StringComparison.OrdinalIgnoreCase)
            || heading.Equals("Key Competencies", StringComparison.OrdinalIgnoreCase)
            || heading.StartsWith("ADDITIONAL", StringComparison.OrdinalIgnoreCase);
    }
}
