import {
  Component, Input, Output, EventEmitter,
  OnChanges, SimpleChanges, HostListener,
  AfterViewInit, ViewChild, ElementRef, OnDestroy,
  ChangeDetectorRef
} from '@angular/core';
import { AvailableEventDto, VolunteerService } from '../../../_services/volunteer.service';
import { NotificationService } from '../../../_services/notification.service';

declare var google: any;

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
export class EventDetailModalComponent implements OnChanges, AfterViewInit, OnDestroy {

  @Input()  event: AvailableEventDto | null = null;
  @Output() closed     = new EventEmitter<void>();
  @Output() registered = new EventEmitter<void>();  // emituje kad se prijava promijeni

  @ViewChild('mapContainer') mapContainer?: ElementRef<HTMLElement>;

  imageUrl      = FALLBACK_IMAGE;
  categoryIcon  = '📌';
  fullDateRange = '';
  timeRange     = '';
  isSubmitting  = false;
  statusMessage: { text: string; isError: boolean } | null = null;

  private map: any    = null;
  private marker: any = null;
  private pollTimer: any = null;

  constructor(private notify: NotificationService, private volunteerService: VolunteerService, private cdr: ChangeDetectorRef) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['event'] && this.event) {
      this.imageUrl     = CATEGORY_IMAGES[this.event.categoryName] ?? FALLBACK_IMAGE;
      this.categoryIcon = CATEGORY_ICONS[this.event.categoryName] ?? '📌';
      this.buildDates();
    }
  }

  ngAfterViewInit(): void {
    // Čekamo da se Google Maps JS API učita (async defer u index.html)
    this.waitForGoogleThenInit();
  }

  ngOnDestroy(): void {
    if (this.pollTimer) clearTimeout(this.pollTimer);
    this.map    = null;
    this.marker = null;
  }

  // ── Čeka na google objekt, pa inicijalizuje mapu ──────────────
  private waitForGoogleThenInit(attempt = 0): void {
    if (!this.event?.eventLocation) return;  // Nema koordinata, nema mape

    if (typeof google !== 'undefined' && google?.maps) {
      this.initMap();
      return;
    }

    // Google Maps još nije učitan — probaj ponovo za 200ms (max 20 pokušaja = 4 sekunde)
    if (attempt < 20) {
      this.pollTimer = setTimeout(() => this.waitForGoogleThenInit(attempt + 1), 200);
    } else {
      this.notify.warn('Google Maps nije učitan. Mapa lokacije nije dostupna.');
    }
  }

  private initMap(): void {
    if (!this.mapContainer?.nativeElement || !this.event?.eventLocation) return;

    const loc = this.event.eventLocation;
    const center = { lat: loc.latitude, lng: loc.longitude };

    try {
      this.map = new google.maps.Map(this.mapContainer.nativeElement, {
        center,
        zoom:      15,
        mapTypeId: 'roadmap',
        styles: [
          { featureType: 'poi', elementType: 'labels', stylers: [{ visibility: 'off' }] }
        ],
        mapTypeControl:    false,
        streetViewControl: false,
        fullscreenControl: true,
      });

      this.marker = new google.maps.Marker({
        position:  center,
        map:       this.map,
        title:     loc.name,
        animation: google.maps.Animation.DROP,
        icon: {
          path:        google.maps.SymbolPath.CIRCLE,
          scale:       12,
          fillColor:   '#f97828',
          fillOpacity: 1,
          strokeColor: '#fff',
          strokeWeight: 3,
        }
      });

      // Info window
      const infoWindow = new google.maps.InfoWindow({
        content: `
          <div style="padding:6px 8px;max-width:220px;">
            <strong style="font-size:0.9rem;color:#333;">${loc.name}</strong><br/>
            <span style="font-size:0.8rem;color:#666;">${loc.address}</span>
            ${loc.description ? `<p style="font-size:0.78rem;color:#888;margin:4px 0 0;">${loc.description}</p>` : ''}
          </div>`
      });

      this.marker.addListener('click', () => infoWindow.open(this.map, this.marker));
      infoWindow.open(this.map, this.marker);

    } catch (e) {
      this.notify.error('Greška pri učitavanju mape.');
    }
  }

  private buildDates(): void {
    if (!this.event) return;
    const start = new Date(this.event.startDate);
    const end   = new Date(this.event.endDate);
    const pad   = (n: number) => String(n).padStart(2, '0');

    const startStr = `${start.getDate()}. ${MONTHS[start.getMonth()]} ${start.getFullYear()}.`;
    const endStr   = `${end.getDate()}. ${MONTHS[end.getMonth()]} ${end.getFullYear()}.`;

    this.timeRange     = `${pad(start.getHours())}:${pad(start.getMinutes())} – ${pad(end.getHours())}:${pad(end.getMinutes())}`;
    this.fullDateRange = startStr === endStr ? startStr : `${startStr} – ${endStr}`;
  }

  onRegister(): void {
    if (!this.event || this.isSubmitting) return;
    this.isSubmitting = true;
    this.statusMessage = null;

    this.volunteerService.registerForEvent(this.event.id).subscribe({
      next: () => {
        this.event!.isRegistered    = true;
        this.event!.registeredCount++;
        this.statusMessage = { text: 'Uspješno ste se prijavili!', isError: false };
        this.isSubmitting  = false;
        this.cdr.detectChanges();
        this.registered.emit();
      },
      error: (err) => {
        const msg = err?.error?.message ?? err?.error ?? 'Prijava nije uspjela. Pokušajte ponovo.';
        this.statusMessage = { text: msg, isError: true };
        this.isSubmitting  = false;
        this.cdr.detectChanges();
      }
    });
  }

  onUnregister(): void {
    if (!this.event || this.isSubmitting) return;
    this.isSubmitting = true;
    this.statusMessage = null;

    this.volunteerService.unregisterFromEvent(this.event.id).subscribe({
      next: () => {
        this.event!.isRegistered    = false;
        this.event!.registeredCount = Math.max(0, this.event!.registeredCount - 1);
        this.statusMessage = { text: 'Odjava je uspješna.', isError: false };
        this.isSubmitting  = false;
        this.cdr.detectChanges();
        this.registered.emit();
      },
      error: (err) => {
        const msg = err?.error?.message ?? err?.error ?? 'Odjava nije uspjela. Pokušajte ponovo.';
        this.statusMessage = { text: msg, isError: true };
        this.isSubmitting  = false;
        this.cdr.detectChanges();
      }
    });
  }

  encodeURIComponent(s: string): string { return encodeURIComponent(s); }

  close(): void { this.closed.emit(); }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void { if (this.event) this.close(); }
}
