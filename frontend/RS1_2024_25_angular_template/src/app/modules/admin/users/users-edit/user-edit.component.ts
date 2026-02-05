import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { UserUpdateOrInsertEndpointService, UserUpdateOrInsertRequest} from '../../../../endpoints/user-endpoints/user-update-or-insert-endpoint.service';
import { UserGetByIdEndpointService, UserGetByIdResponse} from '../../../../endpoints/user-endpoints/user-get-by-id-endpoint.service';




@Component({
  selector: 'app-users-edit',
  standalone: false,
  templateUrl: './user-edit.component.html',
  styleUrl: './user-edit.component.css'
})
export class UserEditComponent implements OnInit{
  userId: number;
  user: UserGetByIdResponse={
    id: 0,
    username:'',
    passwordHash:'',
    email:'',
    firstName:'',
    lastName:'',
    phoneNumber:'',
    role:''
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userGetByIdService: UserGetByIdEndpointService,
    private userUpdateService: UserUpdateOrInsertEndpointService) {
    this.userId=0;
  }

  ngOnInit(): void {
    this.userId = Number(this.route.snapshot.paramMap.get('id')) || 0;
    if(this.userId)
    {
      this.loadUserData();
    }
  }

  loadUserData(): void {
    this.userGetByIdService.handleAsync(this.userId).subscribe({
      next:(user: UserGetByIdResponse)=>(this.user = user),
      error:(error)=>console.error('Error loading user data', error)
    });
  }

  updateUser(): void {
    const request: UserUpdateOrInsertRequest = {
      id:this.userId,
      username:this.user.username,
      passwordHash:this.user.passwordHash,
      phoneNumber:this.user.phoneNumber,
      email:this.user.email,
      firstName:this.user.firstName,
      lastName:this.user.lastName,
      role:this.user.role,
    };
    console.log('Update request', request);

    this.userUpdateService.handleAsync(request).subscribe({
      next:()=>this.router.navigate(['/admin/users']),
      error:(error)=>console.error('Error updating user data', error)
    });
  }




}
