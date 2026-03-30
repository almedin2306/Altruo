import {
  Component, OnInit, OnDestroy, ChangeDetectorRef
} from '@angular/core';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import {
  VolunteerService,
  AvailableEventDto,
  CategoryDto
} from '../../../_services/volunteer.service';
import { EventCard } from '../../shared/event-card/event-card.component';
import { LangService } from '../../../_services/lang.service';
import { NotificationService } from '../../../_services/notification.service';

const MONTHS = ['JAN','FEB','MAR','APR','MAJ','JUN','JUL','AUG','SEP','OKT','NOV','DEC'];

const CATEGORY_IMAGES: Record<string, string> = {
  'Ekologija':           'https://images.unsplash.com/photo-1542601906990-b4d3fb778b09?w=600',
  'Obrazovanje':         'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600',
  'Socijalna pomoć':     'https://images.unsplash.com/photo-1488521787991-ed7bbaae773c?w=600',
  'Zdravlje':            'https://images.unsplash.com/photo-1559757148-5c350d0d3c56?w=600',
  'Sport i rekreacija':  'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=600',
  'Kultura i tradicija': 'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=600',
};
const FALLBACK_IMAGE = 'https://images.unsplash.com/photo-1559027615-cd4628902d4a?w=600';

const CATEGORY_ICONS: Record<string, string> = {
  'Ekologija': '🌱', 'Obrazovanje': '📚', 'Socijalna pomoć': '🤝',
  'Zdravlje': '❤️', 'Sport i rekreacija': '⚽', 'Kultura i tradicija': '🎭',
};

@Component({
  selector: 'app-volunteer-events',
  standalone: false,
  templateUrl: './volunteer-events.component.html',
  styleUrl:    './volunteer-events.component.css',
})
export class VolunteerEventsComponent implements OnInit, OnDestroy {

  events: EventCard[]            = [];
  categories: CategoryDto[]      = [];
  cities: string[]               = [];
  isLoading                      = true;
  hasError                       = false;
  selectedEvent: AvailableEventDto | null = null;

  searchTerm       = '';
  selectedCategory = 0;
  selectedCity     = '';
  sortBy           = 'soonest';

  readonly sortOptions = [
    { value: 'soonest',  label: 'Najskoriji' },
    { value: 'furthest', label: 'Najdalji' },
    { value: 'newest',   label: 'Nedavno dodani' },
  ];

  private searchSubject = new Subject<string>();
  private subs: Subscription[] = [];

  constructor(
    private volunteerService: VolunteerService,
    private cdr: ChangeDetectorRef,
    public  langService: LangService,
    private notify: NotificationService,
  ) {}

  t(key: string): string { return this.langService.instant(key); }

  ngOnInit(): void {
    this.loadFiltersData();

    const searchSub = this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged(),
    ).subscribe(() => this.loadEvents());
    this.subs.push(searchSub);

    this.loadEvents();
  }

  ngOnDestroy(): void {
    this.subs.forEach(s => s.unsubscribe());
  }

  onSearchInput(value: string): void {
    this.searchTerm = value;
    this.searchSubject.next(value);
  }

  onFilterChange(): void { this.loadEvents(); }

  clearFilters(): void {
    this.searchTerm       = '';
    this.selectedCategory = 0;
    this.selectedCity     = '';
    this.sortBy           = 'soonest';
    this.loadEvents();
  }

  get hasActiveFilters(): boolean {
    return !!this.searchTerm || this.selectedCategory > 0
      || !!this.selectedCity || this.sortBy !== 'soonest';
  }

  private loadFiltersData(): void {
    this.volunteerService.getEventCategories().subscribe({
      next: cats => {
        this.categories = cats;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju kategorija.')
    });

    this.volunteerService.getEventCities().subscribe({
      next: cities => {
        this.cities = cities;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju gradova.')
    });
  }

  loadEvents(): void {
    this.isLoading = true;
    this.hasError  = false;
    this.cdr.detectChanges();

    this.volunteerService.getAvailableEvents({
      search:     this.searchTerm      || undefined,
      categoryId: this.selectedCategory || undefined,
      city:       this.selectedCity    || undefined,
      sortBy:     this.sortBy,
    }).subscribe({
      next: (data) => {
        this.events    = data.map(e => this.mapToEventCard(e));
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isLoading = false;
        this.hasError  = true;
        this.notify.error('Greška pri učitavanju događaja.');
        this.cdr.detectChanges();
      }
    });
  }

  // ── FIX: categoryName + categoryIcon se sada proslijeđuju kartici ────
  private mapToEventCard(e: AvailableEventDto): EventCard {
    const start = new Date(e.startDate);
    const end   = new Date(e.endDate);
    const pad   = (n: number) => String(n).padStart(2, '0');
    const timeRange = `${pad(start.getHours())}:${pad(start.getMinutes())} – ${pad(end.getHours())}:${pad(end.getMinutes())}`;

    return {
      day:             start.getDate(),
      month:           MONTHS[start.getMonth()],
      title:           e.name,
      location:        e.location,
      timeRange,
      remainingPlaces: e.totalVolunteersNeeded > 0
        ? `${e.totalVolunteersNeeded} mjesta`
        : `${e.taskCount} zadataka`,
      organizerName:    e.organizerName,
      organizerLogoUrl: `https://ui-avatars.com/api/?name=${encodeURIComponent(e.organizerName)}&background=f97828&color=fff&size=64`,
      imageUrl:         CATEGORY_IMAGES[e.categoryName] ?? FALLBACK_IMAGE,
      categoryName:     e.categoryName,
      categoryIcon:     CATEGORY_ICONS[e.categoryName] ?? '📌',
      eventDto:         e,
    };
  }

  getCategoryName(id: number): string {
    return this.categories.find(c => c.id === id)?.name ?? '';
  }

  getCategoryIcon(name: string): string {
    return CATEGORY_ICONS[name] ?? '📌';
  }

  openModal(event: AvailableEventDto): void {
    this.selectedEvent = event;
    document.body.style.overflow = 'hidden'; // Spriječi scroll ispod modala
  }

  closeModal(): void {
    this.selectedEvent = null;
    document.body.style.overflow = '';
  }

  // Poziva se kad volonter promijeni status prijave unutar modala
  onEventRegistrationChanged(): void {
    this.loadEvents();
  }
}
