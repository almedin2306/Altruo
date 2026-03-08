import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';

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

  constructor(
    private volunteerService: VolunteerGetAllAdminService,
    private dialog: MatDialog,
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

  loadVolunteers(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.volunteerService.getAll().subscribe({
      next: (data) => {
        this.allVolunteers = data;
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

  applyFilters(): void {
    const term = this.searchTerm.toLowerCase().trim();
    this.filteredVolunteers = this.allVolunteers.filter(v => {
      const matchesSearch = !term
        || `${v.firstName} ${v.lastName}`.toLowerCase().includes(term)
        || v.email.toLowerCase().includes(term)
        || (v.city ?? '').toLowerCase().includes(term)
        || (v.phoneNumber ?? '').toLowerCase().includes(term);
      const matchesGender = !this.genderFilter || v.gender === this.genderFilter;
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
    const d = new Date(dateStr);
    return d.toLocaleDateString('bs-BA', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  getAvatarColor(v: VolunteerAdminItem): string {
    const colors = [
      '#6366f1', '#8b5cf6', '#ec4899', '#14b8a6',
      '#f59e0b', '#10b981', '#3b82f6', '#ef4444'
    ];
    const index = (v.firstName?.charCodeAt(0) ?? 0) % colors.length;
    return colors[index];
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.genderFilter = '';
    this.countryFilter = '';
    this.applyFilters();
  }

  deleteVolunteer(v: VolunteerAdminItem): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '420px',
      data: {
        message: `Da li ste sigurni da želite obrisati volontera "${v.firstName} ${v.lastName}"?`
      }
    });
    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.volunteerService.delete(v.id).subscribe({
          next: () => this.loadVolunteers(),
          error: err => console.error(err)
        });
      }
    });
  }
}
