import { Component, Input } from '@angular/core';

export interface TaskCard {
  eventName: string;
  organizationName: string;
  location: string;
  time: string;
  duration: string;
  taskTitle: string;
  isBlurred?: boolean; // Opcionalno — za blur efekat kod scrollanja
}

@Component({
  selector: 'app-task-card',
  standalone: false,
  templateUrl: './task-card.component.html',
  styleUrl: './task-card.component.css',
})
export class TaskCardComponent {
  @Input() task!: TaskCard;
}
