namespace TenantHub.Contracts;

public static class JobEducation
{
    public static IReadOnlyList<string> All { get; } =
        ["None", "HS/GED", "Associate", "Bachelor's", "Master's", "PhD"];
}

public static class JobClearances
{
    public static IReadOnlyList<string> All { get; } =
        ["None", "Confidential", "Secret", "Top Secret", "TS/SCI"];
}

public static class JobTypes
{
    public static IReadOnlyList<string> All { get; } =
        ["Temporary", "Temp to hire", "Direct hire"];
}
