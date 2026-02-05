import {Component, inject} from '@angular/core';
import {FormBuilder, FormGroup, Validators}from '@angular/forms';
import {AccountService, LoginVolunteerRequest} from '../../../_services/account.service';
import {jwtDecode} from 'jwt-decode'
import {Router} from '@angular/router';
import {MatSnackBar} from '@angular/material/snack-bar';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private _formBuilder=inject(FormBuilder);
  private AccountService=inject(AccountService);
  private router=inject(Router);
  private snackBar=inject(MatSnackBar);

  loginForm=this._formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  })

  submit()
  {
    if(this.loginForm.valid) {
      const volunteer:LoginVolunteerRequest={
        Email:this.loginForm.value.email ?? '',
        Password:this.loginForm.value.password ?? ''
      }

      this.AccountService.login(volunteer).subscribe({
        next: (data) =>{
          console.log("Successfully logged in",data);
          localStorage.setItem('user', JSON.stringify(data));

          // @ts-ignore
          let role=this.getRoleFromToken(data.token);
          if (role === 'Admin') {
            this.router.navigate(['/admin']);
          } else if (role === 'Organizer') {
            this.router.navigate(['/organizer']);
          } else if (role === 'Volunteer') {
            this.router.navigate(['/volunteer']);
          } else {
            this.router.navigate(['/default']);
          }
        },
        error: (err) =>{
          if (err.error ) {
            this.openSnackBar(err.error, "Close");
            console.log("Error while logging in:", err.error);
          } else {
            console.log("Error while logging in:", err);
          }
        }

      })

      }
  }

  getRoleFromToken(token:string){
    try{
      const decodedToken: any=jwtDecode(token);
      return decodedToken.role;
    }catch(err){
      console.log("Error while decoding jwt:", err);
      return '';
    }
  }

  openSnackBar(message:string, buttonText:string)
  {
    this.snackBar.open(message, buttonText,{
      duration: 3000,
    });
  }




}
