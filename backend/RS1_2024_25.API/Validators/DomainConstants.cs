namespace RS1_2024_25.API.Validators;

/// <summary>
/// Single source of truth for all domain-specific allowed values.
/// Used by validation attributes and controller logic alike.
/// If a new status or gender is added, it only needs to be updated here.
/// </summary>
public static class DomainConstants
{
    /// <summary>Organizer account statuses.</summary>
    public static class OrganizerStatus
    {
        public const string Pending = "pending";
        public const string Approved = "approved";
        public const string Rejected = "rejected";

        public static readonly string[] All = { Pending, Approved, Rejected };

        /// <summary>
        /// State machine: defines which status transitions are allowed.
        /// pending  → approved, rejected
        /// rejected → approved
        /// approved → (no transitions — terminal state)
        /// </summary>
        public static readonly Dictionary<string, string[]> AllowedTransitions = new()
        {
            { Pending,  new[] { Approved, Rejected } },
            { Rejected, new[] { Approved } },
            { Approved, Array.Empty<string>() }
        };

        /// <summary>
        /// Returns true if transitioning from <paramref name="currentStatus"/>
        /// to <paramref name="newStatus"/> is allowed by domain rules.
        /// Same-status "transitions" are allowed (no-op).
        /// </summary>
        public static bool IsTransitionAllowed(string currentStatus, string newStatus)
        {
            // Same status → no actual change, always OK
            if (string.Equals(currentStatus, newStatus, StringComparison.OrdinalIgnoreCase))
                return true;

            if (AllowedTransitions.TryGetValue(currentStatus.ToLower(), out var allowed))
                return allowed.Contains(newStatus.ToLower());

            return false;
        }
    }

    /// <summary>Event lifecycle statuses.</summary>
    public static class EventStatus
    {
        public const string Active = "active";
        public const string Completed = "completed";
        public const string Cancelled = "cancelled";

        public static readonly string[] All = { Active, Completed, Cancelled };
    }

    /// <summary>Volunteer gender options (matching seed data: "Muški", "Ženski").</summary>
    public static class Gender
    {
        public const string Male = "Muški";
        public const string Female = "Ženski";

        public static readonly string[] All = { Male, Female };
    }

    /// <summary>UserEvent participation statuses.</summary>
    public static class UserEventStatus
    {
        public const string SignedUp = "signed_up";
        public const string Cancelled = "cancelled";
        public const string Assigned = "assigned";

        public static readonly string[] All = { SignedUp, Cancelled, Assigned };
    }

    /// <summary>Task assignment statuses.</summary>
    public static class TaskAssignmentStatus
    {
        public const string NotAssigned = "notassigned";
        public const string Assigned = "assigned";
        public const string InProgress = "in_progress";
        public const string Completed = "completed";

        public static readonly string[] All = { NotAssigned, Assigned, InProgress, Completed };
    }

    /// <summary>Event query filter values (used in GET /my-events?filter=...).</summary>
    public static class EventFilter
    {
        public const string All = "all";
        public const string Active = "active";
        public const string Past = "past";
        public const string Upcoming = "upcoming";

        public static readonly string[] All_Values = { All, Active, Past, Upcoming };
    }
}