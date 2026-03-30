import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MyConfig } from '../my-config';
import { Observable } from 'rxjs';
import { EventStatusType } from '../constants/status.constants';

export interface VolunteerDetailsResponse {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  city: string;
  country: string;
  dateOfBirth: string;
  gender: string;
  profilePicture?: string; // čisti base64
  dateOfRegistration: string;
}

export interface UpdateVolunteerRequest {
  email?: string;
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  city?: string;
  country?: string;
  dateOfBirth?: string; // ISO string "YYYY-MM-DD"
  gender?: string;
  profilePicture?: string; // čisti base64 bez prefiksa
}


export interface EventLocationDto {
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  description?: string;
}

export interface AvailableEventDto {
  id: number;
  name: string;
  description?: string;
  location: string;
  city: string;
  startDate: string;
  endDate: string;
  status: EventStatusType;
  categoryName: string;
  categoryId: number;
  organizerName: string;
  taskCount: number;
  totalVolunteersNeeded: number;
  registeredCount: number;     // broj aktivnih prijava
  isRegistered: boolean;       // da li je trenutni user prijavljen
  eventLocation?: EventLocationDto;  // koordinate za Google Maps
}

export interface CategoryDto {
  id: number;
  name: string;
}

export interface EventFilterParams {
  search?: string;
  categoryId?: number;
  city?: string;
  sortBy?: string;
}

@Injectable({ providedIn: 'root' })
export class VolunteerService {
  private http = inject(HttpClient);
  private baseUrl = `${MyConfig.api_address}/api/Volunteer/`;

  getMyProfile(): Observable<VolunteerDetailsResponse> {
    return this.http.get<VolunteerDetailsResponse>(this.baseUrl + 'me');
  }

  updateProfile(dto: UpdateVolunteerRequest): Observable<VolunteerDetailsResponse> {
    return this.http.put<VolunteerDetailsResponse>(this.baseUrl + 'update', dto);
  }

  deleteProfile(): Observable<void> {
    return this.http.delete<void>(this.baseUrl + 'delete');
  }

  getAvailableEvents(params: EventFilterParams): Observable<AvailableEventDto[]> {
    let httpParams = new HttpParams();
    if (params.search)     httpParams = httpParams.set('search', params.search);
    if (params.categoryId) httpParams = httpParams.set('categoryId', params.categoryId.toString());
    if (params.city)       httpParams = httpParams.set('city', params.city);
    if (params.sortBy)     httpParams = httpParams.set('sortBy', params.sortBy);
    return this.http.get<AvailableEventDto[]>(this.baseUrl + 'events', { params: httpParams });
  }

  getEventCategories(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${MyConfig.api_address}/api/Events/categories`);
  }

  getEventCities(): Observable<string[]> {
    return this.http.get<string[]>(this.baseUrl + 'events/cities');
  }

  registerForEvent(eventId: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}events/${eventId}/register`, {});
  }

  unregisterFromEvent(eventId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}events/${eventId}/register`);
  }

  getMyRegisteredEvents(): Observable<AvailableEventDto[]> {
    return this.http.get<AvailableEventDto[]>(this.baseUrl + 'events/registered');
  }

}
