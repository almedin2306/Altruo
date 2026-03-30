import { Component, OnInit, ViewChild, ChangeDetectorRef, ElementRef } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import {
  EventService,
  EventListDto,
  EventDetailDto,
  EventVolunteerDto,
  TaskDto
} from '../../../_services/event.service';
import { CreateEventDialogComponent } from '../create-event-dialog/create-event-dialog.component';
import { CreateTaskDialogComponent } from '../create-task-dialog/create-task-dialog.component';
import { DialogTemplateComponent } from '../dialog-template/dialog-template.component';
import { Chart, registerables } from 'chart.js';
import { NotificationService } from '../../../_services/notification.service';
import { EventFilter, TaskAssignmentStatus } from '../../../constants/status.constants';

Chart.register(...registerables);

@Component({
  selector: 'app-organizer-my-events',
  standalone: false,
  templateUrl: './organizer-my-events.component.html',
  styleUrls: ['./organizer-my-events.component.css']
})
export class OrganizerMyEventsComponent implements OnInit {

  // ---- List View ----
  activeEvents: EventListDto[] = [];
  upcomingEvents: EventListDto[] = [];
  pastEvents: EventListDto[] = [];

  // ---- Detail View ----
  showDetailsView = false;
  selectedEvent: EventDetailDto | null = null;
  activeTab: 'sve' | 'zadaci' | 'volonteri' | 'rasporedjivanje' = 'sve';

  // ---- Volunteers Table ----
  columns: string[] = ['name', 'hours', 'participations', 'actions', 'more'];
  dataSource = new MatTableDataSource<EventVolunteerDto>();
  searchTerm = '';
  selectedSort = '';
  selectedStatus = 'Sve';

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  // ---- Assignment ----
  unassignedVolunteers: EventVolunteerDto[] = [];
  allTasks: TaskDto[] = [];

  // ---- Notification ----
  showNotification = false;
  notificationMessage = '';

  // ---- Chart ----
  @ViewChild('activityChart') activityChart!: ElementRef<HTMLCanvasElement>;
  private chartInstance: Chart | undefined;

  // ---- Chat ----
  @ViewChild('chatMessages') chatMessages!: ElementRef<HTMLElement>;
  messages: { sender: string; content: string; timestamp: string }[] = [];
  newMessage = '';

  // ---- Clock ----
  currentTime = '';
  currentDate = '';
  private clockInterval: any;

  loading = false;

  constructor(
    private eventService: EventService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
    private notify: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadEvents();
    this.updateClock();
    this.clockInterval = setInterval(() => this.updateClock(), 1000);
  }

  ngOnDestroy(): void {
    if (this.clockInterval) clearInterval(this.clockInterval);
    if (this.chartInstance) this.chartInstance.destroy();
  }

  // ======================== CLOCK ========================
  updateClock(): void {
    const now = new Date();
    this.currentTime = now.toLocaleTimeString('bs-BA', { hour: '2-digit', minute: '2-digit', second: '2-digit' });
    this.currentDate = now.toLocaleDateString('bs-BA', { day: 'numeric', month: 'long', year: 'numeric' });
  }

  // ======================== LOAD EVENTS ========================
  loadEvents(): void {
    this.loading = true;

    this.eventService.getMyEvents(EventFilter.Active).subscribe({
      next: (events) => {
        this.activeEvents = events.filter(e => {
          const now = new Date();
          const start = new Date(e.startDate);
          const end = new Date(e.endDate);
          return start <= now && end >= now;
        });
        // upcoming = active status but start date in future
        this.upcomingEvents = events.filter(e => {
          const now = new Date();
          const start = new Date(e.startDate);
          return start > now;
        });
      },
      error: () => this.notify.error('Greška pri učitavanju aktivnih događaja.')
    });

    this.eventService.getMyEvents(EventFilter.Upcoming).subscribe({
      next: (events) => {
        // Merge with any active-status future events
        const existingIds = new Set(this.upcomingEvents.map(e => e.id));
        events.forEach(e => {
          if (!existingIds.has(e.id)) this.upcomingEvents.push(e);
        });
      },
      error: () => this.notify.error('Greška pri učitavanju nadolazećih događaja.')
    });

    this.eventService.getMyEvents(EventFilter.Past).subscribe({
      next: (events) => {
        this.pastEvents = events;
        this.loading = false;
      },
      error: () => {
        this.notify.error('Greška pri učitavanju prošlih događaja.');
        this.loading = false;
      }
    });
  }

  // ======================== EVENT DETAIL ========================
  openEventDetails(eventListItem: EventListDto): void {
    this.loading = true;
    this.eventService.getEventDetail(eventListItem.id).subscribe({
      next: (detail) => {
        this.selectedEvent = detail;
        this.showDetailsView = true;
        this.activeTab = 'sve';
        this.loading = false;

        // Setup volunteers table
        this.dataSource.data = detail.volunteers;
        this.unassignedVolunteers = detail.volunteers.filter(v => !v.assignmentId);
        this.allTasks = detail.tasks;

        this.cdr.detectChanges();

        // Setup paginator after view renders
        setTimeout(() => {
          if (this.paginator) this.dataSource.paginator = this.paginator;
          if (this.sort) this.dataSource.sort = this.sort;
          this.createActivityChart();
        });
      },
      error: () => {
        this.notify.error('Greška pri učitavanju detalja događaja.');
        this.loading = false;
      }
    });
  }

  closeDetailsView(): void {
    this.showDetailsView = false;
    this.selectedEvent = null;
    this.loadEvents(); // refresh list
    this.cdr.detectChanges();
  }

  // ======================== CREATE EVENT ========================
  openCreateEventDialog(): void {
    const dialogRef = this.dialog.open(CreateEventDialogComponent, {
      width: '700px',
      maxWidth: '700px',
      maxHeight: '800px',
      height: '800px',
      disableClose: true
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.eventService.createEvent(result).subscribe({
          next: () => {
            this.showSnackbarNotification('Događaj uspješno kreiran!');
            this.loadEvents();
          },
          error: (err) => this.showSnackbarNotification('Greška: ' + (err.error || 'Nepoznata greška'))
        });
      }
    });
  }

  // ======================== EDIT EVENT ========================
  openEditEventDialog(): void {
    if (!this.selectedEvent) return;

    const dialogRef = this.dialog.open(CreateEventDialogComponent, {
      width: '700px',
      maxWidth: '700px',
      maxHeight: '800px',
      height: '800px',
      disableClose: true,
      data: { isEditing: true, eventData: this.selectedEvent }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.selectedEvent) {
        this.eventService.updateEvent(this.selectedEvent.id, result).subscribe({
          next: () => {
            this.showSnackbarNotification('Događaj uspješno ažuriran!');
            this.openEventDetails({ id: this.selectedEvent!.id } as EventListDto);
          },
          error: (err) => this.showSnackbarNotification('Greška: ' + (err.error || 'Nepoznata greška'))
        });
      }
    });
  }

  // ======================== TASKS ========================
  getExecutingTasks(): TaskDto[] {
    return this.selectedEvent?.tasks.filter(t => t.status === TaskAssignmentStatus.InProgress) ?? [];
  }

  getPendingTasks(): TaskDto[] {
    return this.selectedEvent?.tasks.filter(t => t.status === TaskAssignmentStatus.NotAssigned) ?? [];
  }

  getCompletedTasks(): TaskDto[] {
    return this.selectedEvent?.tasks.filter(t => t.status === TaskAssignmentStatus.Completed) ?? [];
  }

  openCreateTaskDialog(): void {
    if (!this.selectedEvent) return;

    const dialogRef = this.dialog.open(CreateTaskDialogComponent, {
      width: '700px',
      maxWidth: '700px',
      maxHeight: '800px',
      height: '800px',
      disableClose: true
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.selectedEvent) {
        this.eventService.createTask(this.selectedEvent.id, {
          name: result.name,
          description: result.description,
          requiredVolunteers: result.requiredVolunteers
        }).subscribe({
          next: () => {
            this.showSnackbarNotification('Zadatak uspješno kreiran!');
            this.refreshEventDetail();
          },
          error: (err) => this.showSnackbarNotification('Greška: ' + (err.error || 'Nepoznata greška'))
        });
      }
    });
  }

  deleteTask(taskId: number): void {
    const dialogRef = this.dialog.open(DialogTemplateComponent, {
      data: {
        dialogHeader: 'Potvrdi brisanje',
        dialogContent: 'Da li ste sigurni da želite izbrisati ovaj zadatak?',
        btn1: 'Odustani',
        btn2: 'Izbriši'
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.eventService.deleteTask(taskId).subscribe({
          next: () => {
            this.showSnackbarNotification('Zadatak uspješno obrisan!');
            this.refreshEventDetail();
          },
          error: () => this.notify.error('Greška pri brisanju zadatka.')
        });
      }
    });
  }

  // ======================== VOLUNTEERS TABLE ========================
  toggleAttendance(volunteer: EventVolunteerDto): void {
    if (!this.selectedEvent) return;

    if (volunteer.isPresent) {
      const dialogRef = this.dialog.open(DialogTemplateComponent, {
        data: {
          dialogHeader: 'Upozorenje',
          dialogContent: 'Da li ste sigurni da želite poništiti prisustvo za odabranog volontera?',
          btn1: 'Odustani',
          btn2: 'Poništi prisustvo'
        }
      });
      dialogRef.afterClosed().subscribe(result => {
        if (result) {
          this.eventService.toggleAttendance(this.selectedEvent!.id, volunteer.userId, false).subscribe({
            next: () => {
              volunteer.isPresent = false;
              this.selectedEvent!.presentVolunteers--;
            },
            error: () => this.notify.error('Greška pri promjeni prisustva.')
          });
        }
      });
    } else {
      this.eventService.toggleAttendance(this.selectedEvent.id, volunteer.userId, true).subscribe({
        next: () => {
          volunteer.isPresent = true;
          this.selectedEvent!.presentVolunteers++;
        },
        error: () => this.notify.error('Greška pri promjeni prisustva.')
      });
    }
  }

  confirmDeleteVolunteer(volunteer: EventVolunteerDto): void {
    const dialogRef = this.dialog.open(DialogTemplateComponent, {
      data: {
        dialogHeader: 'Upozorenje',
        dialogContent: `Da li ste sigurni da želite ukloniti volontera ${volunteer.fullName} sa događaja?`,
        btn1: 'Odustani',
        btn2: 'Ukloni'
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.selectedEvent) {
        this.eventService.removeVolunteer(this.selectedEvent.id, volunteer.userId).subscribe({
          next: () => {
            this.showSnackbarNotification(`Volonter ${volunteer.fullName} uspješno uklonjen`);
            this.refreshEventDetail();
          },
          error: () => this.notify.error('Greška pri uklanjanju volontera.')
        });
      }
    });
  }

  applyFilter(): void {
    if (!this.selectedEvent) return;
    let filtered = [...this.selectedEvent.volunteers];

    if (this.selectedStatus === 'Prisutne') {
      filtered = filtered.filter(v => v.isPresent);
    } else if (this.selectedStatus === 'Odsutne') {
      filtered = filtered.filter(v => !v.isPresent);
    }

    if (this.searchTerm) {
      const term = this.searchTerm.toLowerCase();
      filtered = filtered.filter(v =>
        v.fullName.toLowerCase().includes(term) || v.email.toLowerCase().includes(term)
      );
    }

    this.dataSource.data = filtered;
    this.applySort();
  }

  applySearch(): void {
    this.applyFilter();
  }

  applySort(): void {
    const data = [...this.dataSource.data];
    switch (this.selectedSort) {
      case 'mostHours': data.sort((a, b) => b.totalHours - a.totalHours); break;
      case 'leastHours': data.sort((a, b) => a.totalHours - b.totalHours); break;
      case 'mostProjects': data.sort((a, b) => b.totalParticipations - a.totalParticipations); break;
      case 'leastProjects': data.sort((a, b) => a.totalParticipations - b.totalParticipations); break;
    }
    this.dataSource.data = data;
  }

  applyStatusFilter(): void {
    this.applyFilter();
  }

  // ======================== ASSIGNMENT (DRAG & DROP) ========================
  assignVolunteerToTask(volunteerId: number, taskId: number): void {
    this.eventService.assignVolunteer(volunteerId, taskId).subscribe({
      next: () => {
        this.refreshEventDetail();
        this.showSnackbarNotification('Volonter uspješno raspoređen!');
      },
      error: (err) => this.showSnackbarNotification('Greška: ' + (err.error || 'Nepoznata greška'))
    });
  }

  removeVolunteerFromTask(assignmentId: number): void {
    this.eventService.removeAssignment(assignmentId).subscribe({
      next: () => {
        this.refreshEventDetail();
      },
      error: () => this.notify.error('Greška pri uklanjanju rasporeda.')
    });
  }

  automaticallyAssignVolunteers(): void {
    if (!this.selectedEvent) return;

    const dialogRef = this.dialog.open(DialogTemplateComponent, {
      data: {
        dialogHeader: 'Upozorenje',
        dialogContent: 'Da li ste sigurni da želite izvršiti automatsko raspoređivanje volontera?',
        btn1: 'Odustani',
        btn2: 'Izvrši raspoređivanje'
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && this.selectedEvent) {
        this.eventService.autoAssignVolunteers(this.selectedEvent.id).subscribe({
          next: (res) => {
            this.showSnackbarNotification(`Uspješno raspoređeno ${res.assignmentsCreated} volontera!`);
            this.refreshEventDetail();
          },
          error: (err) => this.showSnackbarNotification('Greška pri raspoređivanju.')
        });
      }
    });
  }

  getAssignmentStatus(task: TaskDto): string {
    if (task.assignedVolunteersCount === task.requiredVolunteers) return 'full';
    if (task.assignedVolunteersCount > 0) return 'partial';
    return 'empty';
  }

  getTaskDropId(index: number): string {
    return 'task-list-' + index;
  }

  // ======================== CHAT ========================
  sendMessage(): void {
    if (!this.newMessage.trim()) return;
    this.messages.push({ sender: 'Ja', content: this.newMessage, timestamp: 'Upravo sada' });
    this.newMessage = '';
    this.cdr.detectChanges();
    if (this.chatMessages) {
      this.chatMessages.nativeElement.scrollTop = this.chatMessages.nativeElement.scrollHeight;
    }
  }

  // ======================== CHART ========================
  createActivityChart(): void {
    if (this.chartInstance) this.chartInstance.destroy();
    if (!this.activityChart?.nativeElement) return;

    const ctx = this.activityChart.nativeElement.getContext('2d');
    if (!ctx) return;

    const presentCount = this.selectedEvent?.presentVolunteers ?? 0;
    const totalCount = this.selectedEvent?.totalVolunteers ?? 0;

    this.chartInstance = new Chart(ctx, {
      type: 'line',
      data: {
        labels: ['08', '10', '12', '14', '16', '18', '20'],
        datasets: [{
          label: 'Broj aktivnih volontera po satima',
          data: [
            Math.floor(presentCount * 0.3),
            Math.floor(presentCount * 0.7),
            presentCount,
            Math.floor(presentCount * 0.8),
            Math.floor(presentCount * 0.4),
            0,
            0
          ],
          borderColor: '#ff6347',
          backgroundColor: 'rgba(255, 99, 71, 0.2)',
          borderWidth: 2,
          pointBackgroundColor: '#ff6347',
          tension: 0.4,
          fill: true
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: {
          x: { grid: { display: false }, ticks: { color: '#888' } },
          y: { beginAtZero: true, grid: { color: '#eee' }, ticks: { color: '#888', stepSize: 2 } }
        },
        plugins: { legend: { display: false } }
      }
    });
  }

  // ======================== HELPERS ========================
  refreshEventDetail(): void {
    if (!this.selectedEvent) return;
    this.eventService.getEventDetail(this.selectedEvent.id).subscribe({
      next: (detail) => {
        this.selectedEvent = detail;
        this.dataSource.data = detail.volunteers;
        this.unassignedVolunteers = detail.volunteers.filter(v => !v.assignmentId);
        this.allTasks = detail.tasks;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri osvježavanju podataka.')
    });
  }

  getEventImageUrl(event: EventListDto | EventDetailDto): string {
    if (event.image) return 'data:image/jpeg;base64,' + event.image;
    return 'https://images.unsplash.com/photo-1559027615-cd4628902d4a?w=600&q=80';
  }

  getMonthAbbr(dateStr: string): string {
    const months = ['JAN', 'FEB', 'MAR', 'APR', 'MAJ', 'JUN', 'JUL', 'AVG', 'SEP', 'OKT', 'NOV', 'DEC'];
    return months[new Date(dateStr).getMonth()];
  }

  getDay(dateStr: string): string {
    return String(new Date(dateStr).getDate()).padStart(2, '0');
  }

  formatTime(dateStr: string): string {
    return new Date(dateStr).toLocaleTimeString('bs-BA', { hour: '2-digit', minute: '2-digit' });
  }

  showSnackbarNotification(message: string): void {
    this.notificationMessage = message;
    this.showNotification = true;
    setTimeout(() => { this.showNotification = false; }, 3000);
  }
}
