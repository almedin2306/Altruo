import { Component, Input, Output, EventEmitter } from '@angular/core';
import { AvailableEventDto } from '../../../_services/volunteer.service';

export interface EventCard {
  day: number;
  month: string;
  title: string;
  location: string;
  timeRange: string;
  remainingPlaces: string;
  organizerName: string;
  organizerLogoUrl: string;
  imageUrl: string;
  categoryName?: string;
  categoryIcon?: string;
  eventDto?: AvailableEventDto;  // Originalni DTO za modal
}

@Component({
  selector: 'app-event-card',
  standalone: false,
  templateUrl: './event-card.component.html',
  styleUrl: './event-card.component.css',
})
export class EventCardComponent {
  @Input()  event!: EventCard;
  @Output() cardClicked = new EventEmitter<AvailableEventDto>();

  onCardClick(): void {
    if (this.event.eventDto) {
      this.cardClicked.emit(this.event.eventDto);
    }
  }
}
