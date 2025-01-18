import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { OrganizerRegistrationService } from '../../../endpoints/city-endpoints/organizer-registration.service';
import {TranslateService} from '@ngx-translate/core';

@Component({
  selector: 'app-organization-registration',
  templateUrl: './organization-registration.component.html',
  styleUrl: './organization-registration.component.css'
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
      private registrationService: OrganizerRegistrationService,private translate: TranslateService
  ) {
    this.translate.setDefaultLang('en'); // Podrazumijevani jezik
    this.firstFormGroup = this.formBuilder.group({
      username: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });

    this.secondFormGroup = this.formBuilder.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      phoneNumber: ['', Validators.required],
      city: ['', Validators.required],
      gender: ['', Validators.required]
    });

    this.thirdFormGroup = this.formBuilder.group({
      interests: ['', Validators.required],
      organizationName: ['', Validators.required]
    });
  }
  onDragOver(event: DragEvent) {
    event.preventDefault(); // Prevent default browser behavior
  }

  onDropFile(event: DragEvent) {
    event.preventDefault(); // Prevent default browser behavior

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
      alert('Only image files are allowed!');
      return false;
    }
    return true;
  }

  previewFile(file: File) {
    const reader = new FileReader();
    reader.onload = () => {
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
      this.passwordStrength = 'Weak';
    } else if (strength === 3) {
      this.passwordStrength = 'Medium';
    } else if (strength === 4) {
      this.passwordStrength = 'Strong';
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
    const request = {
      ...this.firstFormGroup.value,
      ...this.secondFormGroup.value,
      ...this.thirdFormGroup.value,
      profilePicture: this.profilePicture // Include the profile picture in the request
    };

    this.registrationService.registerOrganizer(request).subscribe({
      next: (response) => {
        alert('Registration successful! Organizer ID: ' + response.organizerId);
      },
      error: (error) => {
        alert('Registration failed. Please try again.');
        console.error(error);
      }
    });
  }
}
