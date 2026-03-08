import {Component, Input} from '@angular/core';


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
}

@Component({
  selector: 'app-event-card',
  standalone: false,
  templateUrl: './event-card.component.html',
  styleUrl: './event-card.component.css',
})
export class EventCardComponent {

  @Input() event!: EventCard;
}
