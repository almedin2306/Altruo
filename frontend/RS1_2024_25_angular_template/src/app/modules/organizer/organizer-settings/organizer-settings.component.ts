import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import {
  OrganizerSettingsService,
  OrganizerProfile,
  OrganizerProfileUpdate
} from '../../../_services/organizer-settings.service';
import { MyAuthService } from '../../../services/auth-services/my-auth.service';
import { ChangeDetectorRef } from '@angular/core';
import { validateImageFile } from '../../../helper/image-validation';
import { OrganizerStatus, OrganizerStatusType } from '../../../constants/status.constants';

@Component({
  selector: 'app-organizer-settings',
  standalone: false,
  templateUrl: './organizer-settings.component.html',
  styleUrls: ['./organizer-settings.component.css']
})
export class OrganizerSettingsComponent implements OnInit {
  profileForm!: FormGroup;
  profile: OrganizerProfile | null = null;
  profilePicturePreview: string | null = null;
  newProfilePictureBase64: string | null = null;
  isLoading = true;
  isSaving = false;
  isEditing = false;
  showDeleteConfirm = false;
  deleteConfirmText = '';

  constructor(
    private fb: FormBuilder,
    private settingsService: OrganizerSettingsService,
    private authService: MyAuthService,
    private router: Router,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadProfile();
  }

  private initForm(): void {
    this.profileForm = this.fb.group({
      organizerName: ['', Validators.required],
      phoneNumber: ['', Validators.required],
      address: [''],
      city: ['', Validators.required],
      country: ['', Validators.required]
    });
    this.profileForm.disable();
  }

  private loadProfile(): void {
    this.isLoading = true;
    this.settingsService.getProfile().subscribe({
      next: (profile) => {
        this.profile = profile;
        this.profileForm.patchValue({
          organizerName: profile.organizerName,
          phoneNumber: profile.phoneNumber,
          address: profile.address || '',
          city: profile.city,
          country: profile.country
        });
        this.profilePicturePreview = profile.profilePictureBase64;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.snackBar.open('Failed to load profile data.', 'Close', { duration: 4000 });
        this.isLoading = false;
      }
    });
  }

  toggleEdit(): void {
    this.isEditing = !this.isEditing;
    if (this.isEditing) {
      this.profileForm.enable();
    } else {
      // Reset form to original values
      if (this.profile) {
        this.profileForm.patchValue({
          organizerName: this.profile.organizerName,
          phoneNumber: this.profile.phoneNumber,
          address: this.profile.address || '',
          city: this.profile.city,
          country: this.profile.country
        });
        this.profilePicturePreview = this.profile.profilePictureBase64;
        this.newProfilePictureBase64 = null;
      }
      this.profileForm.disable();
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];

      const validation = validateImageFile(file);
      if (!validation.valid) {
        this.snackBar.open(validation.error!, 'Close', { duration: 4000 });
        input.value = '';
        return;
      }

      const reader = new FileReader();
      reader.onload = () => {
        const dataUri = reader.result as string;
        this.profilePicturePreview = dataUri;
        // Extract raw base64 (remove "data:image/...;base64," prefix)
        const commaIndex = dataUri.indexOf(',') + 1;
        this.newProfilePictureBase64 = dataUri.substring(commaIndex);
      };
      reader.readAsDataURL(file);
    }
  }

  removePhoto(): void {
    this.profilePicturePreview = null;
    this.newProfilePictureBase64 = null;
  }

  saveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    const formVal = this.profileForm.value;

    const updateData: OrganizerProfileUpdate = {
      organizerName: formVal.organizerName,
      phoneNumber: formVal.phoneNumber,
      address: formVal.address || null,
      city: formVal.city,
      country: formVal.country,
      profilePicture: this.newProfilePictureBase64
    };

    this.settingsService.updateProfile(updateData).subscribe({
      next: () => {
        this.snackBar.open('Profile updated successfully!', 'Close', {
          duration: 3000,
          panelClass: ['success-snackbar']
        });
        this.isEditing = false;
        this.profileForm.disable();
        this.newProfilePictureBase64 = null;
        this.loadProfile(); // Reload to get fresh data
      },
      error: (err) => {
        this.snackBar.open('Failed to update profile. Please try again.', 'Close', { duration: 4000 });
        this.isSaving = false;
      },
      complete: () => {
        this.isSaving = false;
      }
    });
  }

  openDeleteConfirm(): void {
    this.showDeleteConfirm = true;
    this.deleteConfirmText = '';
  }

  closeDeleteConfirm(): void {
    this.showDeleteConfirm = false;
    this.deleteConfirmText = '';
  }

  confirmDelete(): void {
    if (this.deleteConfirmText !== 'DELETE') return;

    this.settingsService.deleteAccount().subscribe({
      next: () => {
        this.snackBar.open('Account deleted successfully.', 'Close', { duration: 3000 });
        this.authService.logout();
        this.router.navigate(['/landingpage']);
      },
      error: (err) => {
        this.snackBar.open('Failed to delete account. Please try again.', 'Close', { duration: 4000 });
      }
    });
  }

  getStatusColor(status: OrganizerStatusType): string {
    switch (status?.toLowerCase()) {
      case OrganizerStatus.Approved: return '#16a34a';
      case OrganizerStatus.Pending: return '#d97706';
      case OrganizerStatus.Rejected: return '#dc2626';
      default: return '#6b7280';
    }
  }

  getStatusIcon(status: OrganizerStatusType): string {
    switch (status?.toLowerCase()) {
      case OrganizerStatus.Approved: return 'check_circle';
      case OrganizerStatus.Pending: return 'schedule';
      case OrganizerStatus.Rejected: return 'cancel';
      default: return 'help';
    }
  }
}
