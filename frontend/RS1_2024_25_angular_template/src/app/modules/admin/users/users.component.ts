import { Component } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { UserGetAllEndpointService, UserGetAllResponse} from '../../../endpoints/user-endpoints/user-get-all-endpoint.service';
import { UserDeleteEndpointService } from '../../../endpoints/user-endpoints/user-delete-endpoint.service';
import { NotificationService } from '../../../_services/notification.service';


@Component({
  selector: 'app-users',
  standalone: false,
  templateUrl: './users.component.html',
  styleUrl: './users.component.css'
})
export class UsersComponent {
  users: UserGetAllResponse[]=[];

  constructor(
    private router: Router,
    private userGetService: UserGetAllEndpointService,
    private userDeleteService: UserDeleteEndpointService,
    private notify: NotificationService
  ) {}

  ngOnInit(): void {
    this.fetchUsers();
  }

  fetchUsers():void{
    this.userGetService.handleAsync().subscribe({
      next: (data) => (this.users = data),
      error: () => this.notify.error('Greška pri učitavanju korisnika.')
    });
  }

  editUser(id: number): void {
    this.router.navigate(['/admin/users/edit', id]);
  }

  deleteUser(id: number): void {
    if(confirm('Are you sure you want to delete this user?')) {
      this.userDeleteService.handleAsync(id).subscribe({
        next: () => {
          this.users=this.users.filter(user => user.id !== id);
          this.notify.success('Korisnik uspješno obrisan.');
        },
        error: () => this.notify.error('Greška pri brisanju korisnika.')
      });
    }
  }

}
