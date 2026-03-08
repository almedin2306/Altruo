import {
  Component, Input, Output, EventEmitter,
  OnChanges, SimpleChanges, HostListener
} from '@angular/core';
import { AvailableEventDto } from '../../../_services/volunteer.service';

const MONTHS = ['Januar','Februar','Mart','April','Maj','Juni','Juli','Avgust','Septembar','Oktobar','Novembar','Decembar'];

const CATEGORY_IMAGES: Record<string, string> = {
  'Ekologija':           'https://images.unsplash.com/photo-1542601906990-b4d3fb778b09?w=800',
  'Obrazovanje':         'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=800',
  'Socijalna pomoć':     'https://images.unsplash.com/photo-1488521787991-ed7bbaae773c?w=800',
  'Zdravlje':            'https://images.unsplash.com/photo-1559757148-5c350d0d3c56?w=800',
  'Sport i rekreacija':  'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800',
  'Kultura i tradicija': 'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800',
};
const FALLBACK_IMAGE = 'https://images.unsplash.com/photo-1559027615-cd4628902d4a?w=800';

const CATEGORY_ICONS: Record<string, string> = {
  'Ekologija': '🌱', 'Obrazovanje': '📚', 'Socijalna pomoć': '🤝',
  'Zdravlje': '❤️', 'Sport i rekreacija': '⚽', 'Kultura i tradicija': '🎭',
};

@Component({
  selector: 'app-event-detail-modal',
  standalone: false,
  templateUrl: './event-detail-modal.component.html',
  styleUrl: './event-detail-modal.component.css',
})
export class EventDetailModalComponent implements OnChanges {

  @Input()  event: AvailableEventDto | null = null;
  @Output() closed = new EventEmitter<void>();

  imageUrl     = FALLBACK_IMAGE;
  categoryIcon = '📌';

  startDateStr = '';
  endDateStr   = '';
  timeRange    = '';
  fullDateRange = '';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['event'] && this.event) {
      this.imageUrl     = CATEGORY_IMAGES[this.event.categoryName] ?? FALLBACK_IMAGE;
      this.categoryIcon = CATEGORY_ICONS[this.event.categoryName] ?? '📌';
      this.buildDates();
    }
  }

  private buildDates(): void {
    if (!this.event) return;
    const start = new Date(this.event.startDate);
    const end   = new Date(this.event.endDate);
    const pad   = (n: number) => String(n).padStart(2, '0');

    this.startDateStr  = `${start.getDate()}. ${MONTHS[start.getMonth()]} ${start.getFullYear()}.`;
    this.endDateStr    = `${end.getDate()}. ${MONTHS[end.getMonth()]} ${end.getFullYear()}.`;
    this.timeRange     = `${pad(start.getHours())}:${pad(start.getMinutes())} – ${pad(end.getHours())}:${pad(end.getMinutes())}`;

    if (this.startDateStr === this.endDateStr) {
      this.fullDateRange = this.startDateStr;
    } else {
      this.fullDateRange = `${this.startDateStr} – ${this.endDateStr}`;
    }
  }

  encodeURIComponent(s: string): string {
    return encodeURIComponent(s);
  }

  close(): void {
    this.closed.emit();
  }

  // Zatvori modal pritiskom na Escape
  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.event) this.close();
  }
}
