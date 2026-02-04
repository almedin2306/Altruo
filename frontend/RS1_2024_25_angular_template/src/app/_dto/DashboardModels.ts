export interface DashboardCounts {
  organizations: number;
  volunteers: number;
  events: number;
}

export interface ChartData {
  labels: string[];
  data: number[];
}

export interface ActiveOrganizer {
  organizerName: string;
  email: string;
  eventCount: number;
  // profilePicture?: string;
}
