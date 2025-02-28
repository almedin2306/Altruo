import {Component, inject, OnInit,ChangeDetectionStrategy} from '@angular/core';
import {FormBuilder, FormGroup, Validators, FormsModule, ReactiveFormsModule} from '@angular/forms';
import {MatInputModule} from '@angular/material/input';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatStepperModule} from '@angular/material/stepper';
import {MatButtonModule} from '@angular/material/button';
import {TranslatePipe} from '@ngx-translate/core';
import {NgClass, NgForOf, NgIf} from '@angular/common';
import {MatDatepickerModule} from '@angular/material/datepicker';
import {MatOption, provideNativeDateAdapter} from '@angular/material/core';
import {MatSelect} from '@angular/material/select';
import {AbstractControl, ValidatorFn, ValidationErrors} from '@angular/forms';
import {Router, RouterLink} from '@angular/router';
import {AccountService, RegisterVolunteerRequest, RegisterVolunteerResponse} from '../../../_services/account.service';
import {MatSnackBar} from '@angular/material/snack-bar';


interface Gender{
  value:string;
  viewValue:string;
}

@Component({
  selector: 'app-volunteer-registration',
  templateUrl: './volunteer-registration.component.html',
  styleUrl: './volunteer-registration.component.css',
  standalone:true,
  providers:[provideNativeDateAdapter()],
  imports: [
    MatButtonModule,
    MatStepperModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    TranslatePipe,
    NgIf,
    MatDatepickerModule,
    MatSelect,
    MatOption,
    NgForOf,
    NgClass,
    RouterLink
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VolunteerRegistrationComponent {
  private _formBuilder = inject(FormBuilder);
  private accountService=inject(AccountService);
  private router=inject(Router);
  private snackBar=inject(MatSnackBar);


  isLinear = true;

  model:any={};

  genders:Gender[]=[
    {value: 'Male', viewValue:'Male'},
    {value: 'Female', viewValue:'Female'},
  ];

  passwordStrength:string='';
  passwordStrengthText:string='';

  hasLowerCase: boolean = false;
  hasUpperCase: boolean = false;
  hasNumber: boolean = false;
  hasSpecialChar: boolean = false;
  isMinLength: boolean = false;

  firstFormGroup = this._formBuilder.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    country: ['', Validators.required],
    city: ['', Validators.required],
    dateOfBirth: ['', Validators.required],
    gender: ['', Validators.required],
    phoneNumber: ['', Validators.required],

  });
  secondFormGroup = this._formBuilder.group({
    email: ['', Validators.required],
    password: ['', Validators.required],
    confirmPassword: ['', Validators.required],
  },{validators:passwordMatchValidator()});






  checkPasswordStrength(): void {
    const passwordControl = this.secondFormGroup.get('password');
    const password=passwordControl?.value || '';


    if (!password) {
      this.hasLowerCase = false;
      this.hasUpperCase = false;
      this.hasNumber = false;
      this.hasSpecialChar = false;
      this.isMinLength = false;

      // Resetuje bar i tekst
      this.passwordStrength = '';
      this.passwordStrengthText = '';
      passwordControl?.setErrors(null);
      return;
    }

    this.hasLowerCase = /[a-z]/.test(password);
    this.hasUpperCase = /[A-Z]/.test(password);
    this.hasNumber = /\d/.test(password);
    this.hasSpecialChar = /[@$!%*?&]/.test(password);
    this.isMinLength = password.length >= 8;

    // Izračunavanje jačine
    const strength = [
      this.hasLowerCase,
      this.hasUpperCase,
      this.hasNumber,
      this.hasSpecialChar,
      this.isMinLength,
    ].filter((condition) => condition).length;

    if (strength === 5) {
      this.passwordStrength = 'strong'; // Bar postaje zelen
      this.passwordStrengthText = 'Strong Password';
      passwordControl?.setErrors(null);
    } else if (strength >= 3) {
      this.passwordStrength = 'medium'; // Bar postaje narandžast
      this.passwordStrengthText = 'Medium Password';
      passwordControl?.setErrors({ notStrong: true });
    } else {
      this.passwordStrength = 'weak'; // Bar postaje crven
      this.passwordStrengthText = 'Weak Password';
      passwordControl?.setErrors({ notStrong: true });
    }

  }
  getConditionClass(condition: boolean): string {
    return condition ? 'fulfilled' : 'unfulfilled';
  }

  submit()
  {
      if(this.firstFormGroup.invalid || this.secondFormGroup.invalid)
      {
        console.log("Something wrong with data");
        return;
      }

      const registerVolunteerRequest:RegisterVolunteerRequest={
        FirstName:this.firstFormGroup.value.firstName?? '',
        LastName:this.firstFormGroup.value.lastName?? '',
        Country:this.firstFormGroup.value.country?? '',
        City:this.firstFormGroup.value.city ?? '',
        DateOfBirth:this.firstFormGroup.value.dateOfBirth?? '',
        Gender:this.firstFormGroup.value.gender?? '',
        PhoneNumber:this.firstFormGroup.value.phoneNumber?? '',
        Email:this.secondFormGroup.value.email?? '',
        Password:this.secondFormGroup.value.password?? '',
        RoleId:2


      }
      this.accountService.register(registerVolunteerRequest).subscribe({
        next: response => {
          this.openSnackBar("Account successfully registered. Now you can log in!", "OK");

          this.router.navigate(['/login']);
        },
        error: err => {
          this.openSnackBar("Error while registering volunteer", "OK");

        }

      });


  }

  openSnackBar(message:string, buttonText:string)
  {
    this.snackBar.open(message, buttonText,{
      duration: 3000,
    });
  }
}


export function passwordMatchValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    return password === confirmPassword ? null : { passwordsMismatch: true };
  };
}
