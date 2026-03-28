import { Component, NgZone } from '@angular/core';
import {AbstractControl, FormBuilder, FormGroup, Validators} from '@angular/forms';
import {
  OrganizerRegistrationService,
  RegisterOrganizerRequest
} from '../../../endpoints/organizer-endpoints/organizer-registration.service';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';
import { NotificationService } from '../../../_services/notification.service';
import { validateImageFile } from '../../../helper/image-validation';

@Component({
  selector: 'app-organization-registration',
  standalone: false,
  templateUrl: './organization-registration.component.html',
  styleUrls: ['./organization-registration.component.css'],
})
export class OrganizationRegistrationComponent {
  firstFormGroup: FormGroup;
  secondFormGroup: FormGroup;
  thirdFormGroup: FormGroup;
  profilePicture: File | null = null;
  profilePicturePreview: string | null = null;
  isSubmitting = false;
  passwordStrength: string = '';

  balkanCountries = [
    { value: 'Bosnia and Herzegovina', label: 'countryBosnia' },
    { value: 'Croatia', label: 'countryCroatia' },
    { value: 'Serbia', label: 'countrySerbia' },
    { value: 'Montenegro', label: 'countryMontenegro' },
    { value: 'Slovenia', label: 'countrySlovenia' },
    { value: 'North Macedonia', label: 'countryNorthMacedonia' },
    { value: 'Kosovo', label: 'countryKosovo' },
    { value: 'Albania', label: 'countryAlbania' },
  ];

  constructor(
    private formBuilder: FormBuilder,
    private registrationService: OrganizerRegistrationService,
    private translate: TranslateService,
    private router: Router,
    private ngZone: NgZone,
    private notify: NotificationService
  ) {
    this.translate.setDefaultLang('en'); // Default language
    this.firstFormGroup = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*(),.?":{}|<>])/)
      ]],
      confirmPassword: ['', Validators.required],
    }, { validator: this.passwordsMatchValidator });

    this.secondFormGroup = this.formBuilder.group({
      phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?\d[\d\s]{7,14}\d$/)]],
      city: ['', [Validators.required, Validators.minLength(2)]],
      country: ['', Validators.required],
      organizerName: ['', [Validators.required, Validators.minLength(2)]],
      address: ['', [Validators.minLength(2)]],
    });

    this.thirdFormGroup = this.formBuilder.group({
      interests: ['', Validators.required],
    });
  }


  passwordsMatchValidator(group: AbstractControl): { [key: string]: any } | null {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;
    return password === confirmPassword ? null : { passwordsDoNotMatch: true };
  }

  onDragOver(event: DragEvent) {
    event.preventDefault();
  }

  onDropFile(event: DragEvent) {
    event.preventDefault();
    const file = event.dataTransfer?.files[0];
    if (file && this.validateFile(file)) {
      this.profilePicture = file;
      this.previewFile(file);
    }
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];
      if (this.validateFile(file)) {
        this.profilePicture = file;
        this.previewFile(file);
      }
    }
  }

  validateFile(file: File): boolean {
    const validation = validateImageFile(file);
    if (!validation.valid) {
      alert(validation.error);
      return false;
    }
    return true;
  }

  previewFile(file: File) {
    // Synchronous — no async callback, no zone issues
    this.profilePicturePreview = URL.createObjectURL(file);
  }

  removeFile() {
    if (this.profilePicturePreview) {
      URL.revokeObjectURL(this.profilePicturePreview);
    }
    this.profilePicture = null;
    this.profilePicturePreview = null;
  }

  onSubmit() {
    if (this.isSubmitting) return;       // Guard clause — dupla zaštita
    if (!this.profilePicture) return;

    this.isSubmitting = true;

    const reader = new FileReader();
    reader.addEventListener('load', () => {
      const result = reader.result as string;
      const rawBase64 = result.substring(result.indexOf(',') + 1);

      const request: RegisterOrganizerRequest = {
        email: this.firstFormGroup.value.email,
        password: this.firstFormGroup.value.password,
        phoneNumber: this.secondFormGroup.value.phoneNumber,
        organizerName: this.secondFormGroup.value.organizerName,
        address: this.secondFormGroup.value.address,
        city: this.secondFormGroup.value.city,
        country: this.secondFormGroup.value.country,
        profilePicture: rawBase64
      };

      this.registrationService.registerOrganizer(request).subscribe({
        next: () => {
          this.notify.success('Registracija uspješna!');
          this.router.navigate(['/landingpage/login']);
        },
        error: (err) => {
          this.isSubmitting = false;
          const message = typeof err.error === 'string' ? err.error : 'Registracija nije uspjela. Pokušajte ponovo.';
          this.notify.error(message);
        }
      });
    });

    reader.addEventListener('error', () => {
      this.isSubmitting = false;
      this.notify.error('Greška pri čitanju slike. Pokušajte ponovo.');
    });

    reader.readAsDataURL(this.profilePicture);
  }



  passwordRequirements = {
    minLength: false,
    hasUppercase: false,
    hasLowercase: false,
    hasNumber: false,
    hasSpecialChar: false,
  };

  checkPasswordStrength() {
    const password = this.firstFormGroup.get('password')?.value || '';
    this.passwordRequirements = {
      minLength: password.length >= 8,
      hasUppercase: /[A-Z]/.test(password),
      hasLowercase: /[a-z]/.test(password),
      hasNumber: /\d/.test(password),
      hasSpecialChar: /[!@#$%^&*(),.?":{}|<>]/.test(password),
    };
  }

  get allRequirementsMet(): boolean {
    return Object.values(this.passwordRequirements).every(Boolean);
  }


  changeLanguage(event: Event) {
    const target = event.target as HTMLSelectElement; // Explicit type assertion
    if (target) {
      const selectedLanguage = target.value;
      this.translate.use(selectedLanguage);
    }
  }



}
