
import { Component, OnInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import {
  OrganizerGetAllEndpointService,
  OrganizerGetAllResponse,
} from '../../../endpoints/city-endpoints/organizer-get-all-endpoint.service';
import {
  OrganizerUpdateOrInsertEndpointService,
  OrganizerUpdateOrInsertRequest,
} from '../../../endpoints/city-endpoints/organizer-update-or-insert-endpoint.service';

@Component({
  selector: 'app-volunteer-registration',
  templateUrl: './volunteer-registration.component.html',
  styleUrl: './volunteer-registration.component.css'
})
export class VolunteerRegistrationComponent implements OnInit {
  displayedColumns: string[] = [
    'id',
    'username',
    'organizationName',
    'status',
    'actions',
  ];
  dataSource = new MatTableDataSource<OrganizerGetAllResponse>([]);
  editedRow: OrganizerGetAllResponse | null = null;

  constructor(
    private organizerService: OrganizerGetAllEndpointService,
    private updateService: OrganizerUpdateOrInsertEndpointService
  ) {}

  ngOnInit(): void {
    this.fetchData();
  }

  fetchData() {
    this.organizerService.handleAsync().subscribe({
      next: (data) => {
        this.dataSource.data = data;
      },
      error: (err) => {
        console.error('Failed to fetch organizers:', err);
      },
    });
  }

  editRow(row: OrganizerGetAllResponse) {
    this.editedRow = { ...row }; // Make a copy for editing
  }

  saveRow() {
    if (this.editedRow) {
      const request: OrganizerUpdateOrInsertRequest = {
        organizerId: this.editedRow.organizerId!,
        username: this.editedRow.username!,
        email: '', // Optional: Add if required
        firstName: '', // Optional: Add if required
        passwordHash: '', // Optional: Handle securely
        lastName: '', // Optional: Add if required
        phoneNumber: '', // Optional: Add if required
        organizationName: this.editedRow.organizationName!,
        status: this.editedRow.status!,
      };

      this.updateService.handleAsync(request).subscribe({
        next: (response) => {
          const index = this.dataSource.data.findIndex(
            (item) => item.organizerId === response.organizerId
          );
          if (index !== -1) {
            this.dataSource.data[index] = response;
            this.dataSource = new MatTableDataSource(this.dataSource.data); // Refresh table
          }
          this.editedRow = null; // Exit edit mode
          alert('Update successful!');
        },
        error: (err) => {
          console.error('Failed to update organizer:', err);
          alert('Update failed. Please try again.');
        },
      });
    }
  }

  cancelEdit() {
    this.editedRow = null; // Exit edit mode without saving
  }
}
