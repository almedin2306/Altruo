import { Component } from '@angular/core';
import {AbstractControl, FormBuilder, FormGroup, Validators} from '@angular/forms';
import {
  OrganizerRegistrationService,
  RegisterOrganizerRequest
} from '../../../endpoints/organizer-endpoints/organizer-registration.service';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';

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
  passwordStrength: string = '';

  constructor(
    private formBuilder: FormBuilder,
    private registrationService: OrganizerRegistrationService,
    private translate: TranslateService,
    private router: Router
  ) {
    this.translate.setDefaultLang('en'); // Default language
    this.firstFormGroup = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', Validators.required],
    },
      { validator: this.passwordsMatchValidator });

    this.secondFormGroup = this.formBuilder.group({
      phoneNumber: ['', Validators.required],
      city: ['', Validators.required],
      country: ['', Validators.required],
      organizerName: ['', Validators.required],
      address: [''], // Optional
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
    const validTypes = ['image/png', 'image/jpeg', 'image/jpg'];
    if (!validTypes.includes(file.type)) {
      alert(this.translate.instant('onlyImageFilesAllowed'));
      return false;
    }
    return true;
  }

  previewFile(file: File) {
    const reader = new FileReader();
    reader.onload = () => {
      // For the preview <img>, keep the entire data URI
      // e.g. "data:image/png;base64,iVBORw0KGgoAAA..."
      this.profilePicturePreview = reader.result as string;
    };
    reader.readAsDataURL(file);
  }



  removeFile() {
    this.profilePicture = null;
    this.profilePicturePreview = null;
  }

  checkPasswordStrength() {
    const password = this.firstFormGroup.get('password')?.value || '';
    const lengthCriteria = password.length >= 8;
    const hasNumbers = /\d/.test(password);
    const hasSpecialChars = /[!@#$%^&*(),.?":{}|<>]/.test(password);
    const hasMixedCase = /[a-z]/.test(password) && /[A-Z]/.test(password);

    const strength = [lengthCriteria, hasNumbers, hasSpecialChars, hasMixedCase].filter(Boolean).length;

    if (strength === 0) {
      this.passwordStrength = '';
    } else if (strength <= 2) {
      this.passwordStrength = 'weak'; // Use i18n key
    } else if (strength === 3) {
      this.passwordStrength = 'medium'; // Use i18n key
    } else if (strength === 4) {
      this.passwordStrength = 'strong'; // Use i18n key
    }
  }


  changeLanguage(event: Event) {
    const target = event.target as HTMLSelectElement; // Explicit type assertion
    if (target) {
      const selectedLanguage = target.value;
      this.translate.use(selectedLanguage);
    }
  }

  onSubmit() {

    let rawBase64 = '';
    if (this.profilePicturePreview?.startsWith('data:image')) {
      const commaIndex = this.profilePicturePreview.indexOf(',') + 1;
      rawBase64 = this.profilePicturePreview.substring(commaIndex);
    }

    const request: RegisterOrganizerRequest = {
      email: this.firstFormGroup.value.email,
      password: this.firstFormGroup.value.password,
      phoneNumber: this.secondFormGroup.value.phoneNumber,
      organizerName: this.secondFormGroup.value.organizerName,
      address: this.secondFormGroup.value.address,
      city: this.secondFormGroup.value.city,
      country: this.secondFormGroup.value.country,

      // It's *already* raw base64 (e.g., iVBOR...)
      profilePicture: rawBase64
    };

    this.registrationService.registerOrganizer(request).subscribe({
      next: response => {
        // The API call was successful, now redirect.
        console.log('Registration successful:', response);
        this.router.navigate(['/landingpage/login']);
      },
      error: err => {
        // The API call failed. Handle the error.
        console.error('Registration failed:', err);
      }
    });

  }


}
