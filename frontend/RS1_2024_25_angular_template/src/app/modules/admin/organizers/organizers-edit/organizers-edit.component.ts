import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import {
  OrganizerUpdateOrInsertEndpointService,
  OrganizerUpdateOrInsertRequest
} from '../../../../endpoints/city-endpoints/organizer-update-or-insert-endpoint.service';
import {
  OrganizerGetByIdEndpointService,
  OrganizerGetByIdResponse
} from '../../../../endpoints/city-endpoints/organizer-get-by-id-endpoint.service';

@Component({
  selector: 'app-organizers-edit',
  templateUrl: './organizers-edit.component.html',
  styleUrls: ['./organizers-edit.component.css']
})
export class OrganizersEditComponent implements OnInit {
  organizerId: number;
  organizer: OrganizerGetByIdResponse = {
    organizerId: 0,
    username: '',
    firstName: '',
    lastName: '',
    passwordHash: '',
    email: '',
    phoneNumber: '',
    organizationName: '',
    status: 'pending'
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private organizerGetByIdService: OrganizerGetByIdEndpointService,
    private organizerUpdateService: OrganizerUpdateOrInsertEndpointService
  ) {
    this.organizerId = 0;
  }

  ngOnInit(): void {
    this.organizerId = Number(this.route.snapshot.paramMap.get('id')) || 0;
    if (this.organizerId) {
      this.loadOrganizerData();
    }
  }

  loadOrganizerData(): void {
    this.organizerGetByIdService.handleAsync(this.organizerId).subscribe({
      next: (organizer) => (this.organizer = organizer),
      error: (error) => console.error('Error loading organizer data', error)
    });
  }

  updateOrganizer(): void {
    const request: OrganizerUpdateOrInsertRequest = {
      organizerId: this.organizerId,
      username: this.organizer.username,
      firstName: this.organizer.firstName,
      lastName: this.organizer.lastName,
      passwordHash: this.organizer.passwordHash,
      email: this.organizer.email,
      phoneNumber: this.organizer.phoneNumber,
      organizationName: this.organizer.organizationName,
      status: this.organizer.status
    };
    console.log('Update Request:', request);  // Add this to check the data

    this.organizerUpdateService.handleAsync(request).subscribe({
      next: () => this.router.navigate(['/admin/organizers']),
      error: (error) => console.error('Error updating organizer', error)
    });
  }
}
