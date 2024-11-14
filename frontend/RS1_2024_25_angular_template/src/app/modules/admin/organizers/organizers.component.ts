import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { OrganizerGetAllEndpointService, OrganizerGetAllResponse } from '../../../endpoints/city-endpoints/organizer-get-all-endpoint.service';
import { OrganizerDeleteEndpointService } from '../../../endpoints/city-endpoints/organizer-delete-endpoint.service';

@Component({
  selector: 'app-organizers',
  templateUrl: './organizers.component.html',
  styleUrls: ['./organizers.component.css']
})
export class OrganizersComponent implements OnInit {
  organizers: OrganizerGetAllResponse[] = [];

  constructor(
    private organizerGetService: OrganizerGetAllEndpointService,
    private organizerDeleteService: OrganizerDeleteEndpointService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetchOrganizers();
  }

  fetchOrganizers(): void {
    this.organizerGetService.handleAsync().subscribe({
      next: (data) => (this.organizers = data),
      error: (err) => console.error('Error fetching organizers:', err)
    });
  }

  editOrganizer(id: number): void {
    this.router.navigate(['/admin/organizers/edit', id]); //here
  }

  deleteOrganizer(id: number): void {
    if (confirm('Are you sure you want to delete this organizer?')) {
      this.organizerDeleteService.handleAsync(id).subscribe({
        next: () => {
          console.log(`Organizer with ID ${id} deleted successfully`);
          this.organizers = this.organizers.filter(organizer => organizer.organizerId !== id); // Remove from local list
        },
        error: (err) => console.error('Error deleting organizer:', err)
      });
    }
  }
}
