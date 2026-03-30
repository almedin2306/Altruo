import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../my-config';
import { Observable } from 'rxjs';
import { EventStatusType, TaskAssignmentStatusType, UserEventStatusType, EventFilterType, EventFilter } from '../constants/status.constants';

export interface EventListDto {
  id: number;
  name: string;
  description?: string;
  location: string;
  startDate: string;
  endDate: string;
  status: EventStatusType;
  categoryId: number;
  categoryName: string;
  organizerName: string;
  organizerId: number;
  volunteerCount: number;
  taskCount: number;
  image?: string; // base64
}

export interface EventDetailDto {
  id: number;
  name: string;
  description?: string;
  location: string;
  latitude?: number | null;    // ── NEW ──
  longitude?: number | null;   // ── NEW ──
  startDate: string;
  endDate: string;
  status: EventStatusType;
  categoryId: number;
  categoryName: string;
  organizerName: string;
  organizerId: number;
  image?: string;
  totalVolunteers: number;
  presentVolunteers: number;
  totalTasks: number;
  pendingTasks: number;
  inProgressTasks: number;
  completedTasks: number;
  tasks: TaskDto[];
  volunteers: EventVolunteerDto[];
}

export interface CreateEventDto {
  name: string;
  description?: string;
  location: string;
  latitude?: number | null;    // ── NEW ──
  longitude?: number | null;   // ── NEW ──
  startDate: string;
  endDate: string;
  categoryId: number;
  image?: string;
}

export interface UpdateEventDto {
  name: string;
  description?: string;
  location: string;
  latitude?: number | null;    // ── NEW ──
  longitude?: number | null;   // ── NEW ──
  startDate: string;
  endDate: string;
  categoryId: number;
  status?: EventStatusType;
  image?: string;
}

export interface TaskDto {
  id: number;
  name: string;
  description?: string;
  requiredVolunteers: number;
  assignedVolunteersCount: number;
  status: TaskAssignmentStatusType;
  eventId: number;
  eventName: string;
  assignedVolunteers: TaskVolunteerDto[];
}

export interface TaskVolunteerDto {
  assignmentId: number;
  volunteerId: number;
  name: string;
  email: string;
  gender?: string;
  assignedAt: string;
  status: TaskAssignmentStatusType;
}

export interface EventVolunteerDto {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  gender?: string;
  status: UserEventStatusType;
  isPresent: boolean;
  totalHours: number;
  totalParticipations: number;
  interests: string[];
  assignedTaskName?: string;
  assignmentId?: number;
}

export interface CreateTaskDto {
  name: string;
  description?: string;
  requiredVolunteers: number;
}

export interface UpdateTaskDto {
  name: string;
  description?: string;
  requiredVolunteers: number;
}

export interface CategoryDto {
  id: number;
  name: string;
  description?: string;
}

// ==================== SERVICE ====================

@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = `${MyConfig.api_address}/api/Events`;

  constructor(private http: HttpClient) {}


  getMyEvents(filter: EventFilterType = EventFilter.All): Observable<EventListDto[]> {
    return this.http.get<EventListDto[]>(`${this.apiUrl}/my-events`, { params: { filter } });
  }

  getEventDetail(id: number): Observable<EventDetailDto> {
    return this.http.get<EventDetailDto>(`${this.apiUrl}/${id}`);
  }

  createEvent(dto: CreateEventDto): Observable<EventListDto> {
    return this.http.post<EventListDto>(this.apiUrl, dto);
  }

  updateEvent(id: number, dto: UpdateEventDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, dto);
  }

  deleteEvent(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  // ---- Tasks ----
  createTask(eventId: number, dto: CreateTaskDto): Observable<TaskDto> {
    return this.http.post<TaskDto>(`${this.apiUrl}/${eventId}/tasks`, dto);
  }

  updateTask(taskId: number, dto: UpdateTaskDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/tasks/${taskId}`, dto);
  }

  deleteTask(taskId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/tasks/${taskId}`);
  }

  // ---- Volunteers ----
  toggleAttendance(eventId: number, userId: number, isPresent: boolean): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${eventId}/volunteers/${userId}/attendance`,
      { isPresent }
    );
  }

  removeVolunteer(eventId: number, userId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${eventId}/volunteers/${userId}`);
  }

  // ---- Assignments ----
  assignVolunteer(volunteerId: number, taskId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/tasks/assign`, { volunteerId, taskId });
  }

  removeAssignment(assignmentId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/tasks/assignments/${assignmentId}`);
  }

  autoAssignVolunteers(eventId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${eventId}/tasks/auto-assign`, {});
  }

  // ---- Categories ----
  getCategories(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${this.apiUrl}/categories`);
  }
}
