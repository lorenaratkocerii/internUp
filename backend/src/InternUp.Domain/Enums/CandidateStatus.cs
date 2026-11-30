namespace InternUp.Domain.Enums;

public static class CandidateStatus
{
    public const string Pending = "Pending";
    public const string UnderReview = "Under Review";
    public const string Shortlisted = "Shortlisted";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";

    private static readonly Dictionary<string, string[]> Transitions = new()
    {
        [Pending] = [UnderReview, Shortlisted, Accepted, Rejected],
        [UnderReview] = [Shortlisted, Accepted, Rejected],
        [Shortlisted] = [UnderReview, Accepted, Rejected],
        [Accepted] = [],
        [Rejected] = [UnderReview],
    };

    public static bool CanTransition(string from, string to) =>
        Transitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
}
