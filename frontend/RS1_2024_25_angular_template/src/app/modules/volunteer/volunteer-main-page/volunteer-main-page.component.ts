import {
  Component, OnInit, OnDestroy, AfterViewInit,
  ViewChild, ElementRef, ChangeDetectorRef
} from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';

// NOVO: Importujemo tipove iz shared komponenti
import { EventCard } from '../../shared/event-card/event-card.component';
import { TaskCard } from '../../shared/task-card/task-card.component';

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

  // Koristimo importovane tipove umjesto lokalnih
  activeTasks: TaskCard[] = [];
  myEvents: EventCard[] = [];

  @ViewChild('tasksContainer') tasksContainer!: ElementRef<HTMLElement>;
  private intersectionObserver: IntersectionObserver | undefined;

  canScrollLeft: boolean = false;
  canScrollRight: boolean = true;

  showNotification: boolean = false;
  notificationMessage: string = '';

  constructor(
    private cdr: ChangeDetectorRef,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.updateClock();
    this.clockInterval = setInterval(() => this.updateClock(), 1000);
    this.loadMockData();
  }

  ngAfterViewInit(): void {
    this.setupIntersectionObserver();
    this.updateScrollButtonState();
  }

  ngOnDestroy(): void {
    if (this.clockInterval) clearInterval(this.clockInterval);
    if (this.intersectionObserver) this.intersectionObserver.disconnect();
  }

  updateClock(): void {
    const now = new Date();
    const pad = (n: number) => String(n).padStart(2, '0');
    this.currentTime = `${pad(now.getHours())}:${pad(now.getMinutes())}:${pad(now.getSeconds())}`;

    const months = [
      'Januar', 'Februar', 'Mart', 'April', 'Maj', 'Juni',
      'Juli', 'Avgust', 'Septembar', 'Oktobar', 'Novembar', 'Decembar'
    ];
    this.currentDate = `${now.getDate()} ${months[now.getMonth()]} ${now.getFullYear()}`;
  }

  showSnackbarNotification(message: string): void {
    this.notificationMessage = message;
    this.showNotification = true;
    setTimeout(() => { this.showNotification = false; }, 3000);
  }

  loadMockData(): void {
    this.activeTasks = [
      { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Skladište',      time: '08:30', duration: '30min',    taskTitle: 'Prikupljanje sadnica', isBlurred: false },
      { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Skladište',      time: '09:00', duration: '45min',    taskTitle: 'Transport sadnica',   isBlurred: false },
      { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije',    time: '09:45', duration: '45min',    taskTitle: 'Priprema terena',     isBlurred: false },
      { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije',    time: '10:30', duration: '3h 30min', taskTitle: 'Sadnja stabala',      isBlurred: false },
      { eventName: 'Akcija pošumljavanja', organizationName: 'Lovačko društvo Sarajevo', location: 'Lok. Akcije',    time: '14:00', duration: '1h',       taskTitle: 'Zalijevanje sadnica', isBlurred: false },
    ];

    this.myEvents = [
      {
        day: 16, month: 'SEP',
        title: 'Pomoć starijim osobama', location: 'Sarajevo',
        timeRange: '10:00 - 12:00', remainingPlaces: '50 mjesta preostalo',
        organizerName: 'Pomozi.ba',
        organizerLogoUrl: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTDcMbHHJ_KgUrfjFob1lNjPR4-_yI0SSoqAw&s',
        imageUrl: 'https://www.gcs.ba/images/post-images/zgrada7.png'
      },
      {
        day: 20, month: 'SEP',
        title: 'Renoviranje igrališta', location: 'Sarajevo',
        timeRange: '14:00 - 17:00', remainingPlaces: '20 mjesta preostalo',
        organizerName: 'Rastimo zajedno',
        organizerLogoUrl: 'https://yt3.googleusercontent.com/ytc/AIdro_kPsD9ZZp5jy72i_i9sw0ZEuDJOq_E8ioHyjEkDcPbHF6U=s900-c-k-c0x00ffffff-no-rj',
        imageUrl: 'https://storage.radiosarajevo.ba/image/467670/1180x732/demolirani_park_betanija1.jpg'
      },
      {
        day: 25, month: 'SEP',
        title: 'Čišćenje obale rijeke', location: 'Mostar',
        timeRange: '09:00 - 13:00', remainingPlaces: '30 mjesta preostalo',
        organizerName: 'Mostar Zeleni',
        organizerLogoUrl: 'https://cdn-icons-png.flaticon.com/512/2809/2809930.png',
        imageUrl: 'https://www.vecernji.hr/media/img/76/0b/1b2c91b5ecd80322ebf4.jpeg'
      }
    ];
  }

  scrollTasks(direction: 'left' | 'right'): void {
    if (!this.tasksContainer) return;
    const container = this.tasksContainer.nativeElement;
    const firstCard = container.querySelector('.task-card') as HTMLElement;
    if (firstCard) {
      const scrollAmount = firstCard.clientWidth + parseFloat(getComputedStyle(container).columnGap || '0');
      container.scrollBy({ left: direction === 'left' ? -scrollAmount : scrollAmount, behavior: 'smooth' });
    }
  }

  onTasksScroll(): void {
    this.updateScrollButtonState();
  }

  private updateScrollButtonState(): void {
    if (!this.tasksContainer) { this.canScrollLeft = this.canScrollRight = false; return; }
    const c = this.tasksContainer.nativeElement;
    this.canScrollLeft = c.scrollLeft > 0;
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
        const index = children.indexOf(entry.target as HTMLElement);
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
      this.showSnackbarNotification('Uspješno ste otkazali prijavu.');
    }
  }
}
