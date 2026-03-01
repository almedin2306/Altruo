import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AccountService, LoginRequest } from '../../../_services/account.service';
import { MyAuthService } from '../../../services/auth-services/my-auth.service';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private _formBuilder = inject(FormBuilder);
  private accountService = inject(AccountService);
  private authService = inject(MyAuthService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  loginForm = this._formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  submit() {
    if (this.loginForm.valid) {
      const loginRequest: LoginRequest = {
        Email: this.loginForm.value.email ?? '',
        Password: this.loginForm.value.password ?? ''
      };

      this.accountService.login(loginRequest).subscribe({
        next: () => {
          // AccountService.login() automatski sprema token u localStorage
          // Sada samo čitamo rolu iz JWT-a i navigiramo
          this.navigateByRole();
        },
        error: (err) => {
          const message = typeof err.error === 'string' ? err.error : 'Login failed';
          this.openSnackBar(message, 'Close');
          console.log('Login error:', err);
        }
      });
    }
  }

  private navigateByRole(): void {
    const role = this.authService.getRole();

    switch (role) {
      case 'Admin':
        this.router.navigate(['/admin']);
        break;
      case 'Organizer':
        this.router.navigate(['/organizer']);
        break;
      case 'Volunteer':
        this.router.navigate(['/volunteer']);
        break;
      default:
        this.router.navigate(['/landingpage']);
        break;
    }
  }

  openSnackBar(message: string, buttonText: string) {
    this.snackBar.open(message, buttonText, {
      duration: 3000,
    });
  }
}
