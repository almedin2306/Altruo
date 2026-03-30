import {
  Component, inject, OnInit,
  ChangeDetectionStrategy, ChangeDetectorRef
} from '@angular/core';
import {
  FormBuilder, FormGroup, Validators, FormsModule,
  ReactiveFormsModule, AbstractControl, ValidatorFn, ValidationErrors
} from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatStepperModule } from '@angular/material/stepper';
import { MatButtonModule } from '@angular/material/button';
import { TranslatePipe } from '@ngx-translate/core';
import { NgClass, NgForOf, NgIf, DatePipe } from '@angular/common';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatOption, provideNativeDateAdapter } from '@angular/material/core';
import { MatSelect } from '@angular/material/select';
import { Router, RouterLink } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';

// ngx-image-cropper — instaliraj sa: npm install ngx-image-cropper
import { ImageCropperComponent, ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';

import { AccountService, RegisterVolunteerRequest } from '../../../_services/account.service';
import { validateImageFile } from '../../../helper/image-validation';


interface Gender {
  value: string;
  viewValue: string;
}

@Component({
  selector: 'app-volunteer-registration',
  templateUrl: './volunteer-registration.component.html',
  styleUrl: './volunteer-registration.component.css',
  standalone: true,
  providers: [provideNativeDateAdapter(), DatePipe],
  imports: [
    MatButtonModule,
    MatStepperModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    TranslatePipe,
    NgIf,
    NgForOf,
    NgClass,
    DatePipe,
    MatDatepickerModule,
    MatSelect,
    MatOption,
    RouterLink,
    MatIconModule,
    ImageCropperComponent,   // ngx-image-cropper standalone komponenta
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VolunteerRegistrationComponent {
  private _formBuilder = inject(FormBuilder);
  private accountService = inject(AccountService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);
  private cdr = inject(ChangeDetectorRef);
  private datePipe = inject(DatePipe);

  isLinear = true;
  isSubmitting = false;

  genders: Gender[] = [
    { value: 'Male', viewValue: 'Male' },
    { value: 'Female', viewValue: 'Female' },
  ];

  // ─── Password strength ────────────────────────────────────────
  passwordStrength: string = '';
  passwordStrengthText: string = '';
  hasLowerCase = false;
  hasUpperCase = false;
  hasNumber = false;
  hasSpecialChar = false;
  isMinLength = false;

  // ─── Step 1: Lični podaci ─────────────────────────────────────
  firstFormGroup = this._formBuilder.group({
    firstName:   ['', [Validators.required, Validators.minLength(2)]],
    lastName:    ['', [Validators.required, Validators.minLength(2)]],
    country:     ['', Validators.required],
    city:        ['', Validators.required],
    dateOfBirth: ['', Validators.required],
    gender:      ['', Validators.required],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?\d[\d\s]{7,14}\d$/)]],
  });

  // ─── Step 2: Account podaci ───────────────────────────────────
  secondFormGroup = this._formBuilder.group({
    email:           ['', [Validators.required, Validators.email]],
    password:        ['', Validators.required],
    confirmPassword: ['', Validators.required],
  }, { validators: passwordMatchValidator() });

  // ─── Step 3: Profilna slika ───────────────────────────────────

  /** Event koji ngx-image-cropper koristi za učitavanje slike */
  imageChangedEvent: Event | null = null;

  /** Base64 string kroppane slike (čisti, bez "data:..." prefiksa) */
  croppedImageBase64: string = '';

  /** Puna data URI — koristi se za <img src> prikaz previewa */
  croppedImageDataUrl: string = '';

  /** Da li je slika učitana u cropper */
  imageLoaded = false;

  /** Da li je cropper spreman za interakciju */
  cropperReady = false;

  /** Da li je korisnik odabrao sliku */
  imageSelected = false;

  /** Da li je korisnik potvrdio crop (klikom na "Potvrdi crop") */
  cropConfirmed = false;

  // ─── Metode za Step 3 ─────────────────────────────────────────

  /**
   * Poziva se kada korisnik odabere fajl.
   * Event se prosljeđuje direktno ngx-image-cropper-u koji učitava sliku.
   */
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const file = input.files[0];
    const validation = validateImageFile(file);
    if (!validation.valid) {
      this.snackBar.open(validation.error!, 'Close', { duration: 4000 });
      input.value = '';
      return;
    }

    this.imageChangedEvent = event;
    this.imageSelected = true;
    this.cropConfirmed = false;
    this.croppedImageDataUrl = '';
    this.croppedImageBase64 = '';
    this.cdr.markForCheck();
  }

  /**
   * Poziva se svaki put kada korisnik pomjeri/resajzuje crop selection.
   * ngx-image-cropper automatski generira novi crop i emituje ovaj event.
   *
   * event.base64 sadrži: "data:image/jpeg;base64,/9j/4AAQ..."
   * Mi odvajamo samo dio iza zareza za slanje na backend.
   */
  onImageCropped(event: ImageCroppedEvent): void {
    // Provjeri blob — to je ono što novije verzije cropperа šalju
    if (event.blob) {
      const reader = new FileReader();

      reader.onload = () => {
        const result = reader.result as string;
        // result izgleda ovako: "data:image/jpeg;base64,/9j/4AAQ..."
        this.croppedImageDataUrl  = result;
        this.croppedImageBase64   = result.split(',')[1] ?? '';
        this.cdr.markForCheck(); // potrebno jer koristimo OnPush
      };

      // readAsDataURL konvertuje blob → base64 data URI
      reader.readAsDataURL(event.blob);
    }
    // Fallback za starije verzije koje još uvijek popunjavaju base64
    else if (event.base64) {
      this.croppedImageDataUrl = event.base64;
      this.croppedImageBase64  = event.base64.split(',')[1] ?? '';
      this.cdr.markForCheck();
    }
  }

  /** Slika je učitana u cropper, možemo je prikazati */
  onImageLoaded(image: LoadedImage): void {
    this.imageLoaded = true;
    this.cdr.markForCheck();
  }

  /** Cropper je inicijaliziran i spreman */
  onCropperReady(): void {
    this.cropperReady = true;
    this.cdr.markForCheck();
  }

  /** Greška pri učitavanju slike */
  onLoadImageFailed(): void {
    this.snackBar.open('Odabrana datoteka nije ispravna slika.', 'OK', { duration: 3000 });
    this.imageSelected = false;
    this.imageLoaded = false;
    this.cdr.markForCheck();
  }

  /** Korisnik potvrđuje crop i prelazi na overview */
  confirmCrop(): void {
    if (!this.croppedImageBase64) return;
    this.cropConfirmed = true;
    this.cdr.markForCheck();
  }

  /** Resetuje odabir slike — korisnik može odabrati drugu */
  resetImage(): void {
    this.imageChangedEvent = null;
    this.imageSelected = false;
    this.imageLoaded = false;
    this.cropperReady = false;
    this.cropConfirmed = false;
    this.croppedImageDataUrl = '';
    this.croppedImageBase64 = '';
    this.cdr.markForCheck();
  }

  // ─── Helpers za Step 4 overview ──────────────────────────────

  /** Formatira datum za prikaz u overviewu */
  get formattedDateOfBirth(): string {
    const val = this.firstFormGroup.value.dateOfBirth;
    if (!val) return '—';
    return this.datePipe.transform(val, 'dd.MM.yyyy') ?? String(val);
  }

  // ─── Password strength ────────────────────────────────────────

  checkPasswordStrength(): void {
    const passwordControl = this.secondFormGroup.get('password');
    const password = passwordControl?.value || '';

    if (!password) {
      this.hasLowerCase = this.hasUpperCase = this.hasNumber = this.hasSpecialChar = this.isMinLength = false;
      this.passwordStrength = '';
      this.passwordStrengthText = '';
      passwordControl?.setErrors(null);
      return;
    }

    this.hasLowerCase  = /[a-z]/.test(password);
    this.hasUpperCase  = /[A-Z]/.test(password);
    this.hasNumber     = /\d/.test(password);
    this.hasSpecialChar = /[@$!%*?&]/.test(password);
    this.isMinLength   = password.length >= 8;

    const strength = [this.hasLowerCase, this.hasUpperCase, this.hasNumber, this.hasSpecialChar, this.isMinLength]
      .filter(Boolean).length;

    if (strength === 5) {
      this.passwordStrength = 'strong';
      this.passwordStrengthText = 'Strong Password';
      passwordControl?.setErrors(null);
    } else if (strength >= 3) {
      this.passwordStrength = 'medium';
      this.passwordStrengthText = 'Medium Password';
      passwordControl?.setErrors({ notStrong: true });
    } else {
      this.passwordStrength = 'weak';
      this.passwordStrengthText = 'Weak Password';
      passwordControl?.setErrors({ notStrong: true });
    }
  }

  getConditionClass(condition: boolean): string {
    return condition ? 'fulfilled' : 'unfulfilled';
  }

  // ─── Finalna registracija ─────────────────────────────────────

  submit(): void {
    if (this.firstFormGroup.invalid || this.secondFormGroup.invalid) {
      this.snackBar.open('Molimo ispunite sva obavezna polja.', 'OK', { duration: 3000 });
      return;
    }

    this.isSubmitting = true;
    this.cdr.markForCheck();

    const request: RegisterVolunteerRequest = {
      FirstName:   this.firstFormGroup.value.firstName   ?? '',
      LastName:    this.firstFormGroup.value.lastName    ?? '',
      Country:     this.firstFormGroup.value.country     ?? '',
      City:        this.firstFormGroup.value.city        ?? '',
      DateOfBirth: this.firstFormGroup.value.dateOfBirth ?? '',
      Gender:      this.firstFormGroup.value.gender      ?? '',
      PhoneNumber: this.firstFormGroup.value.phoneNumber ?? '',
      Email:       this.secondFormGroup.value.email      ?? '',
      Password:    this.secondFormGroup.value.password   ?? '',
      // Profilna slika je opcionalna — šalje se samo ako je korisnik odabrao i potvrdio crop
      ...(this.croppedImageBase64 && { ProfilePicture: this.croppedImageBase64 }),
    };

    this.accountService.registerVolunteer(request).subscribe({
      next: () => {
        this.snackBar.open('Račun uspješno kreiran! Možete se prijaviti.', 'OK', { duration: 4000 });
        this.router.navigate(['/landingpage/login']);
      },
      error: err => {
        const message = typeof err.error === 'string' ? err.error : 'Greška pri registraciji.';
        this.snackBar.open(message, 'OK', { duration: 4000 });
        this.isSubmitting = false;
        this.cdr.markForCheck();
      }
    });
  }
}


// ─── Validator: lozinke se moraju poklapati ──────────────────────────────────
export function passwordMatchValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;
    return password === confirmPassword ? null : { passwordsMismatch: true };
  };
}
