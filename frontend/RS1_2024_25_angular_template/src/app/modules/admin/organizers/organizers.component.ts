import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { OrganizerList, OrganizerPagedResult, OrganizersService } from '../../../endpoints/organizer/organizers.service';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog/confirm-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { NotificationService } from '../../../_services/notification.service';
import { OrganizerStatus, ALL_ORGANIZER_STATUSES, OrganizerStatusType, getAllowedStatusOptions} from '../../../constants/status.constants';

@Component({
  selector: 'app-all-organizers',
  standalone: false,
  templateUrl: './organizers.component.html',
  styleUrl: './organizers.component.css'
})
export class OrganizersComponent implements OnInit {

  readonly OrganizerStatus = OrganizerStatus;
  readonly allOrganizerStatuses = ALL_ORGANIZER_STATUSES;
  displayedColumns: string[] = [
    'id',
    'organizerName',
    'city',
    'phoneNumber',
    'status',
    'actions',
    'delete'
  ];
  dataSource: MatTableDataSource<OrganizerList> = new MatTableDataSource<OrganizerList>([]);

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  // Pagination
  totalCount: number = 0;
  pageSize: number = 5;
  currentPage: number = 1;
  pageSizeOptions: number[] = [5, 10, 25];

  // Filters
  statusFilter: string = '';
  cityFilter: string = '';
  searchTerm: string = '';

  constructor(
    private organizersService: OrganizersService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
    private notify: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadOrganizers();
  }

  loadOrganizers() {
    this.organizersService.getAllOrganizers(
      this.currentPage,
      this.pageSize,
      this.statusFilter,
      this.cityFilter,
      this.searchTerm
    ).subscribe({
      next: (result) => {
        result.data.forEach(item => (item as any).editing = false);
        this.dataSource.data = result.data;
        this.totalCount = result.totalCount;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju organizatora.')
    });
  }

  onPageChange(event: PageEvent) {
    this.pageSize = event.pageSize;
    this.currentPage = event.pageIndex + 1;
    this.loadOrganizers();
  }

  onFilterChange() {
    this.currentPage = 1;
    this.loadOrganizers();
  }

  onSearchChange() {
    this.currentPage = 1;
    this.loadOrganizers();
  }

  startEdit(element: any) {
    element._originalStatus = element.status; // remember status before editing
    element.editing = true;
  }

  /**
   * Returns only the statuses this organizer is allowed to transition to.
   * Uses the original status (before any dropdown changes) as the source of truth.
   */
  getAvailableStatuses(element: any): OrganizerStatusType[] {
    return getAllowedStatusOptions(element._originalStatus ?? element.status);
  }

  cancelEdit(element: any) {
    this.loadOrganizers();
  }

  save(element: any) {
    const updateData = {
      organizerName: element.organizerName,
      city: element.city,
      phoneNumber: element.phoneNumber,
      status: element.status
    };

    this.organizersService.updateOrganizer(element.id, updateData).subscribe({
      next: () => {
        element.editing = false;
        this.notify.success('Organizator uspješno ažuriran.');
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri ažuriranju organizatora.')
    });
  }

  deleteOrganizer(element: any) {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        message: `Are you sure you want to delete organizer "${element.organizerName}"?`
      }
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.organizersService.deleteOrganizer(element.id).subscribe({
          next: () => {
            this.notify.success('Organizator uspješno obrisan.');
            this.loadOrganizers();
          },
          error: () => this.notify.error('Greška pri brisanju organizatora.')
        });
      }
    });
  }
}
