import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';

import {
  VolunteerGetAllAdminService,
  VolunteerAdminItem
} from '../../../../endpoints/volunteer-endpoints/volunteer-get-all-admin-service.service';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-admin-volunteers',
  standalone: false,
  templateUrl: './admin-volunteers.component.html',
  styleUrl: './admin-volunteers.component.css'
})
export class AdminVolunteersComponent implements OnInit {

  allVolunteers: VolunteerAdminItem[] = [];
  filteredVolunteers: VolunteerAdminItem[] = [];
  pagedVolunteers: VolunteerAdminItem[] = [];

  searchTerm: string = '';
  genderFilter: string = '';
  countryFilter: string = '';

  currentPage: number = 1;
  pageSize: number = 8;
  totalPages: number = 1;

  isLoading: boolean = true;
  errorMessage: string = '';
  uniqueCountries: string[] = [];

  genderOptions = ['Muški', 'Ženski', 'Ostalo'];

  constructor(
    private volunteerService: VolunteerGetAllAdminService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadVolunteers();
  }

  get maleCount(): number {
    return this.allVolunteers.filter(v => v.gender === 'Muški').length;
  }

  get femaleCount(): number {
    return this.allVolunteers.filter(v => v.gender === 'Ženski').length;
  }

  // ── UČITAVANJE ────────────────────────────────────────────────

  loadVolunteers(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.volunteerService.getAll().subscribe({
      next: (data) => {
        this.allVolunteers = data.map(v => ({ ...v, editing: false, saving: false }));
        this.uniqueCountries = [...new Set(data.map(v => v.country).filter(c => !!c))].sort();
        this.applyFilters();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'Greška pri učitavanju volontera.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── INLINE EDIT ───────────────────────────────────────────────

  startEdit(v: VolunteerAdminItem): void {
    // Otkaži edit na svim ostalim redovima
    this.pagedVolunteers.forEach(row => {
      if (row !== v && row.editing) this.cancelEdit(row);
    });
    // Snimi snapshot za cancel
    v.editSnapshot = {
      email: v.email, firstName: v.firstName, lastName: v.lastName,
      phoneNumber: v.phoneNumber, city: v.city, country: v.country,
      gender: v.gender, dateOfBirth: v.dateOfBirth
    };
    v.editing = true;
    this.cdr.detectChanges();
  }

  cancelEdit(v: VolunteerAdminItem): void {
    if (v.editSnapshot) {
      Object.assign(v, v.editSnapshot);
      v.editSnapshot = undefined;
    }
    v.editing = false;
    this.cdr.detectChanges();
  }

  saveEdit(v: VolunteerAdminItem): void {
    // Validacija
    if (!v.firstName?.trim() || !v.lastName?.trim()) {
      this.notify('Ime i prezime su obavezna polja!', 'error');
      return;
    }
    if (!v.email?.trim() || !v.email.includes('@')) {
      this.notify('Unesite ispravnu email adresu!', 'error');
      return;
    }

    v.saving = true;
    const dto = {
      email: v.email.trim(),
      firstName: v.firstName.trim(),
      lastName: v.lastName.trim(),
      phoneNumber: v.phoneNumber?.trim(),
      city: v.city?.trim(),
      country: v.country?.trim(),
      gender: v.gender,
      dateOfBirth: v.dateOfBirth
    };

    this.volunteerService.adminUpdate(v.id, dto).subscribe({
      next: () => {
        v.editing = false;
        v.saving = false;
        v.editSnapshot = undefined;
        this.uniqueCountries = [...new Set(this.allVolunteers.map(x => x.country).filter(c => !!c))].sort();
        this.notify(`Volonter ${v.firstName} ${v.lastName} uspješno ažuriran.`, 'success');
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        v.saving = false;
        const msg = err?.error ?? 'Greška pri snimanju. Pokušajte ponovo.';
        this.notify(msg, 'error');
        this.cdr.detectChanges();
      }
    });
  }

  // ── BRISANJE ─────────────────────────────────────────────────

  deleteVolunteer(v: VolunteerAdminItem): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '420px',
      data: { message: `Da li ste sigurni da želite obrisati volontera "${v.firstName} ${v.lastName}"?` }
    });
    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.volunteerService.adminDelete(v.id).subscribe({
          next: () => {
            this.notify(`Volonter ${v.firstName} ${v.lastName} obrisan.`, 'success');
            this.loadVolunteers();
          },
          error: (err) => {
            console.error(err);
            this.notify('Greška pri brisanju volontera.', 'error');
          }
        });
      }
    });
  }

  // ── NOTIFIKACIJE ──────────────────────────────────────────────

  private notify(message: string, type: 'success' | 'error'): void {
    this.snackBar.open(message, '✕', {
      duration: 3500,
      horizontalPosition: 'end',
      verticalPosition: 'bottom',
      panelClass: type === 'success' ? ['snack-success'] : ['snack-error']
    });
  }

  // ── FILTRIRANJE & PAGINACIJA ──────────────────────────────────

  applyFilters(): void {
    const term = this.searchTerm.toLowerCase().trim();
    this.filteredVolunteers = this.allVolunteers.filter(v => {
      const matchesSearch = !term
        || `${v.firstName} ${v.lastName}`.toLowerCase().includes(term)
        || v.email.toLowerCase().includes(term)
        || (v.city ?? '').toLowerCase().includes(term)
        || (v.phoneNumber ?? '').toLowerCase().includes(term);
      const matchesGender  = !this.genderFilter  || v.gender  === this.genderFilter;
      const matchesCountry = !this.countryFilter || v.country === this.countryFilter;
      return matchesSearch && matchesGender && matchesCountry;
    });
    this.currentPage = 1;
    this.updatePagination();
  }

  updatePagination(): void {
    this.totalPages = Math.max(1, Math.ceil(this.filteredVolunteers.length / this.pageSize));
    const start = (this.currentPage - 1) * this.pageSize;
    this.pagedVolunteers = this.filteredVolunteers.slice(start, start + this.pageSize);
  }

  onPageChange(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.currentPage = page;
    this.updatePagination();
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.genderFilter = '';
    this.countryFilter = '';
    this.applyFilters();
  }

  // ── HELPER METODE ─────────────────────────────────────────────

  getInitials(v: VolunteerAdminItem): string {
    return `${v.firstName?.charAt(0) ?? ''}${v.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  getAge(dob: string): number {
    if (!dob) return 0;
    const birth = new Date(dob);
    const today = new Date();
    let age = today.getFullYear() - birth.getFullYear();
    const m = today.getMonth() - birth.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--;
    return age;
  }

  formatDate(dateStr: string): string {
    if (!dateStr) return '—';
    return new Date(dateStr).toLocaleDateString('bs-BA', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  toInputDate(dateStr: string): string {
    if (!dateStr) return '';
    return new Date(dateStr).toISOString().substring(0, 10);
  }

  getAvatarColor(v: VolunteerAdminItem): string {
    const colors = ['#6366f1','#8b5cf6','#ec4899','#14b8a6','#f59e0b','#10b981','#3b82f6','#ef4444'];
    return colors[(v.firstName?.charCodeAt(0) ?? 0) % colors.length];
  }
}
