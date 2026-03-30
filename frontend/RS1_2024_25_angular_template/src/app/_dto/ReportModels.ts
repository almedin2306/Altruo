import { EventStatusType } from '../constants/status.constants';
// ==================== ORGANIZER REPORT ====================

export interface OrganizerSummary {
  totalEvents: number;
  totalVolunteers: number;
  totalHours: number;
}

export interface EventReportDetail {
  title: string;
  location: string;
  type: string;
  description: string;
  volunteers: number;
  hours: number;
  tasks: number;
  status: EventStatusType;
  startDate: string;
}

export interface OrganizerMonthlyActivity {
  labels: string[];
  eventCounts: number[];
  volunteerCounts: number[];
}

export interface OrganizerReport {
  summary: OrganizerSummary;
  events: EventReportDetail[];
  monthlyActivity: OrganizerMonthlyActivity;
}

// ==================== ADMIN REPORT ====================

export interface AdminPlatformSummary {
  totalOrganizations: number;
  totalVolunteers: number;
  totalEvents: number;
  totalHoursLogged: number;
  activeEvents: number;
  completedEvents: number;
  pendingOrganizations: number;
}

export interface TopOrganizer {
  organizerId: number;
  organizerName: string;
  email: string;
  eventCount: number;
  totalVolunteers: number;
}

export interface TopVolunteer {
  volunteerId: number;
  fullName: string;
  email: string;
  eventsParticipated: number;
  totalHours: number;
}

export interface CategoryDistribution {
  categoryName: string;
  eventCount: number;
}

export interface EventStatusDistribution {
  status: EventStatusType;
  count: number;
}

export interface PlatformMonthlyActivity {
  labels: string[];
  newOrganizations: number[];
  newVolunteers: number[];
  newEvents: number[];
}

export interface RecentEvent {
  id: number;
  name: string;
  organizerName: string;
  status: EventStatusType;
  startDate: string;
  location: string;
}

export interface AdminReport {
  summary: AdminPlatformSummary;
  topOrganizers: TopOrganizer[];
  topVolunteers: TopVolunteer[];
  categoryDistribution: CategoryDistribution[];
  eventStatusDistribution: EventStatusDistribution[];
  monthlyActivity: PlatformMonthlyActivity;
  recentEvents: RecentEvent[];
}
