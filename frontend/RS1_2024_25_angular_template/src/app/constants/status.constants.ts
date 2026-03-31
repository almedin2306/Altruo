export const OrganizerStatus = {
  Pending:  'pending',
  Approved: 'approved',
  Rejected: 'rejected',
} as const;

export type OrganizerStatusType = typeof OrganizerStatus[keyof typeof OrganizerStatus];
// rezultat: 'pending' | 'approved' | 'rejected'

export const ALL_ORGANIZER_STATUSES: OrganizerStatusType[] = Object.values(OrganizerStatus);

/**
 * State machine: defines which status transitions are allowed.
 * pending  → approved, rejected
 * rejected → approved
 * approved → (terminal — no transitions)
 */
export const ORGANIZER_STATUS_TRANSITIONS: Record<OrganizerStatusType, OrganizerStatusType[]> = {
  [OrganizerStatus.Pending]:  [OrganizerStatus.Approved, OrganizerStatus.Rejected],
  [OrganizerStatus.Rejected]: [OrganizerStatus.Approved],
  [OrganizerStatus.Approved]: [],
};

/**
 * Returns the list of statuses an organizer can transition to from their current status.
 * Always includes the current status itself (so the dropdown shows it as selected).
 */
export function getAllowedStatusOptions(currentStatus: OrganizerStatusType): OrganizerStatusType[] {
  const transitions = ORGANIZER_STATUS_TRANSITIONS[currentStatus] ?? [];
  return [currentStatus, ...transitions];
}

// ────────────── Event Status ──────────────
export const EventStatus = {
  Active:    'active',
  Completed: 'completed',
  Cancelled: 'cancelled',
} as const;

export type EventStatusType = typeof EventStatus[keyof typeof EventStatus];

export const ALL_EVENT_STATUSES: EventStatusType[] = Object.values(EventStatus);

// ────────────── UserEvent Status ──────────────
export const UserEventStatus = {
  SignedUp:  'signed_up',
  Cancelled: 'cancelled',
  Assigned:  'assigned',
} as const;

export type UserEventStatusType = typeof UserEventStatus[keyof typeof UserEventStatus];

export const ALL_USER_EVENT_STATUSES: UserEventStatusType[] = Object.values(UserEventStatus);

// ────────────── Task Assignment Status ──────────────
export const TaskAssignmentStatus = {
  NotAssigned: 'notassigned',
  Assigned:    'assigned',
  InProgress:  'in_progress',
  Completed:   'completed',
} as const;

export type TaskAssignmentStatusType = typeof TaskAssignmentStatus[keyof typeof TaskAssignmentStatus];

export const ALL_TASK_ASSIGNMENT_STATUSES: TaskAssignmentStatusType[] = Object.values(TaskAssignmentStatus);

// ────────────── Event Filter (API query parametar) ──────────────
export const EventFilter = {
  All:      'all',
  Active:   'active',
  Past:     'past',
  Upcoming: 'upcoming',
} as const;

export type EventFilterType = typeof EventFilter[keyof typeof EventFilter];
