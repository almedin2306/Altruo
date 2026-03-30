import {
  Component, OnInit, OnDestroy, AfterViewInit,
  ViewChild, ElementRef, ChangeDetectorRef
} from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Subscription } from 'rxjs';

import { EventCard } from '../../shared/event-card/event-card.component';
import { TaskCard } from '../../shared/task-card/task-card.component';
import { LangService } from '../../../_services/lang.service';
import { AvailableEventDto, VolunteerService } from '../../../_services/volunteer.service';
import { NotificationService } from '../../../_services/notification.service';

@Component({
  selector: 'app-volunteer-main-page',
  standalone: false,
  templateUrl: './volunteer-main-page.component.html',
  styleUrl: './volunteer-main-page.component.css'
})
export class VolunteerMainPageComponent implements OnInit, OnDestroy, AfterViewInit {
  currentTime: string = '';
  currentDate: string = '';
  private clockInterval: any;
  private langSub!: Subscription;

  activeTasks: TaskCard[] = [];
  myEvents: EventCard[] = [];
  selectedEvent: AvailableEventDto | null = null;

  @ViewChild('tasksContainer') tasksContainer!: ElementRef<HTMLElement>;
  private intersectionObserver: IntersectionObserver | undefined;

  canScrollLeft  = false;
  canScrollRight = true;
  showNotification  = false;
  notificationMessage = '';

  constructor(
    private cdr: ChangeDetectorRef,
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    public  langService: LangService,
    private volunteerService: VolunteerService,
    private notify: NotificationService,
  ) {}

  t(key: string): string {
    return this.langService.instant(key);
  }

  ngOnInit(): void {
    this.updateClock();
    this.clockInterval = setInterval(() => this.updateClock(), 1000);
    this.loadRegisteredEvents();

    // Re-render UI kad se jezik promijeni
    this.langSub = this.langService.translations$.subscribe(() => {
      this.updateClock(); // osvježi naziv mjeseca
      this.cdr.detectChanges();
    });
  }

  ngAfterViewInit(): void {
    this.setupIntersectionObserver();
    this.updateScrollButtonState();
  }

  ngOnDestroy(): void {
    if (this.clockInterval) clearInterval(this.clockInterval);
    if (this.intersectionObserver) this.intersectionObserver.disconnect();
    this.langSub?.unsubscribe();
  }

  updateClock(): void {
    const now    = new Date();
    const pad    = (n: number) => String(n).padStart(2, '0');
    this.currentTime = `${pad(now.getHours())}:${pad(now.getMinutes())}:${pad(now.getSeconds())}`;

    const monthsStr = this.t('main.months');
    const months    = monthsStr && monthsStr !== 'main.months'
      ? monthsStr.split(',')
      : ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];

    this.currentDate = `${now.getDate()} ${months[now.getMonth()]} ${now.getFullYear()}`;
  }

  showSnackbarNotification(message: string): void {
    this.notificationMessage = message;
    this.showNotification = true;
    setTimeout(() => { this.showNotification = false; }, 3000);
  }

  private loadRegisteredEvents(): void {
    this.volunteerService.getMyRegisteredEvents().subscribe({
      next: (events) => {
        const MONTHS = ['JAN','FEB','MAR','APR','MAJ','JUN','JUL','AUG','SEP','OKT','NOV','DEC'];
        const CATEGORY_IMAGES: Record<string, string> = {
          'Ekologija':           'https://images.unsplash.com/photo-1542601906990-b4d3fb778b09?w=600',
          'Obrazovanje':         'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600',
          'Socijalna pomoć':     'https://images.unsplash.com/photo-1488521787991-ed7bbaae773c?w=600',
          'Zdravlje':            'https://images.unsplash.com/photo-1559757148-5c350d0d3c56?w=600',
          'Sport i rekreacija':  'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=600',
          'Kultura i tradicija': 'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=600',
        };
        const FALLBACK = 'https://images.unsplash.com/photo-1559027615-cd4628902d4a?w=600';

        this.myEvents = events.map(e => {
          const start = new Date(e.startDate);
          const end   = new Date(e.endDate);
          const pad   = (n: number) => String(n).padStart(2, '0');
          return {
            day:             start.getDate(),
            month:           MONTHS[start.getMonth()],
            title:           e.name,
            location:        e.location,
            timeRange:       `${pad(start.getHours())}:${pad(start.getMinutes())} – ${pad(end.getHours())}:${pad(end.getMinutes())}`,
            remainingPlaces: `${e.totalVolunteersNeeded} mjesta`,
            organizerName:    e.organizerName,
            organizerLogoUrl: `https://ui-avatars.com/api/?name=${encodeURIComponent(e.organizerName)}&background=f97828&color=fff&size=64`,
            imageUrl:         CATEGORY_IMAGES[e.categoryName] ?? FALLBACK,
            eventDto:         e,
          } as EventCard;
        });

        this.activeTasks = [
          { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Skladište',   time: '08:30', duration: '30min',    taskTitle: 'Prikupljanje sadnica', isBlurred: false },
          { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Skladište',   time: '09:00', duration: '45min',    taskTitle: 'Transport sadnica',   isBlurred: false },
          { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije', time: '09:45', duration: '45min',    taskTitle: 'Priprema terena',     isBlurred: false },
          { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije', time: '10:30', duration: '3h 30min', taskTitle: 'Sadnja stabala',      isBlurred: false },
          { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije', time: '14:00', duration: '1h',       taskTitle: 'Zalijevanje sadnica', isBlurred: false },
        ];

        this.cdr.detectChanges();
      },
      error: (err) => {
        this.notify.devError('Greška pri učitavanju prijavljenih događaja:', err);
        this.notify.error('Greška pri učitavanju događaja. Pokušajte ponovo.');
        this.myEvents = [];
        this.cdr.detectChanges();
      }
    });
  }

  scrollTasks(direction: 'left' | 'right'): void {
    if (!this.tasksContainer) return;
    const container  = this.tasksContainer.nativeElement;
    const firstCard  = container.querySelector('.task-card') as HTMLElement;
    if (firstCard) {
      const scrollAmount = firstCard.clientWidth + parseFloat(getComputedStyle(container).columnGap || '0');
      container.scrollBy({ left: direction === 'left' ? -scrollAmount : scrollAmount, behavior: 'smooth' });
    }
  }

  onTasksScroll(): void { this.updateScrollButtonState(); }

  private updateScrollButtonState(): void {
    if (!this.tasksContainer) { this.canScrollLeft = this.canScrollRight = false; return; }
    const c = this.tasksContainer.nativeElement;
    this.canScrollLeft  = c.scrollLeft > 0;
    this.canScrollRight = c.scrollLeft + c.clientWidth < c.scrollWidth - 1;
    this.cdr.detectChanges();
  }

  setupIntersectionObserver(): void {
    if (!this.tasksContainer?.nativeElement) return;
    const options = {
      root: this.tasksContainer.nativeElement,
      rootMargin: '0px',
      threshold: Array.from({ length: 101 }, (_, k) => k / 100)
    };
    this.intersectionObserver = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        const children = Array.from(this.tasksContainer.nativeElement.children);
        const index    = children.indexOf(entry.target as HTMLElement);
        if (index !== -1 && this.activeTasks[index]) {
          this.activeTasks[index].isBlurred = entry.intersectionRatio < 0.98 && entry.intersectionRatio > 0;
        }
      });
      this.cdr.detectChanges();
      this.updateScrollButtonState();
    }, options);

    this.tasksContainer.nativeElement.querySelectorAll('.task-card').forEach(card => {
      this.intersectionObserver?.observe(card);
    });
  }

  cancelEvent(event: EventCard): void {
    const index = this.myEvents.indexOf(event);
    if (index > -1) {
      this.myEvents.splice(index, 1);
      this.showSnackbarNotification(this.t('main.cancelSuccess'));
    }
  }

  openModal(event: AvailableEventDto): void {
    this.selectedEvent = event;
    document.body.style.overflow = 'hidden';
  }

  closeModal(): void {
    this.selectedEvent = null;
    document.body.style.overflow = '';
  }

  onRegistrationChanged(): void {
    this.loadRegisteredEvents();
  }
}
