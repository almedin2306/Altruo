import { Component, ChangeDetectorRef, OnInit, OnDestroy, ViewEncapsulation } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';
import { VolunteerService, UpdateVolunteerRequest } from '../../../_services/volunteer.service';
import { AccountService } from '../../../_services/account.service';
import { ThemeService } from '../../../_services/theme.service';
import { LangService } from '../../../_services/lang.service';
import { validateImageFile } from '../../../helper/image-validation';

@Component({
  selector: 'app-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.css',
  encapsulation: ViewEncapsulation.None,
})
export class SettingsComponent implements OnInit, OnDestroy {

  isLoading = true;
  isSaving  = false;
  isEditing = false;

  // ── Profil podaci ────────────────────────────────────────
  userProfile = {
    firstName:   '',
    lastName:    '',
    email:       '',
    phoneNumber: '',
    dateOfBirth: null as Date | null,
    gender:      '',
    country:     '',
    city:        '',
  };

  private profileSnapshot = { ...this.userProfile };

  validationErrors: { [key: string]: string } = {};
  genderOptions = ['Male', 'Female', 'Other'];

  // ── Profilna slika ───────────────────────────────────────
  readonly DEFAULT_AVATAR = 'https://t4.ftcdn.net/jpg/03/64/21/11/360_F_364211147_1qgLVxv1Tcq0Ohz3FawUfrtONzz8nq3e.jpg';
  profilePictureUrl = this.DEFAULT_AVATAR;

  showCropOverlay     = false;
  imageFile: File | undefined = undefined;
  imageLoaded         = false;
  cropperReady        = false;
  croppedImageDataUrl = '';
  croppedImageBase64  = '';

  // ── Delete modal ─────────────────────────────────────────
  showDeleteModal   = false;
  deleteConfirmText = '';

  // ── Streams ──────────────────────────────────────────────
  isDark$!:   typeof this.themeService.isDark$;
  current$!:  typeof this.langService.current$;

  private langSub!: Subscription;

  constructor(
    private snackBar:         MatSnackBar,
    private volunteerService: VolunteerService,
    private accountService:   AccountService,
    private router:           Router,
    private cdr:              ChangeDetectorRef,
    public  themeService:     ThemeService,
    public  langService:      LangService,
  ) {
    this.isDark$  = this.themeService.isDark$;
    this.current$ = this.langService.current$;
  }

  ngOnInit(): void {
    // Re-render kada se prijevodi učitaju/promijene
    this.langSub = this.langService.translations$.subscribe(() => {
      this.cdr.detectChanges();
    });
    this.loadProfile();
  }

  ngOnDestroy(): void {
    this.langSub?.unsubscribe();
  }

  // ── Prijevod helper ──────────────────────────────────────
  t(key: string): string {
    return this.langService.instant(key);
  }

  // ── Učitavanje ───────────────────────────────────────────

  loadProfile(): void {
    this.isLoading = true;
    this.volunteerService.getMyProfile().subscribe({
      next: (data) => {
        this.userProfile = {
          firstName:   data.firstName,
          lastName:    data.lastName,
          email:       data.email,
          phoneNumber: data.phoneNumber,
          city:        data.city,
          country:     data.country,
          gender:      data.gender,
          dateOfBirth: data.dateOfBirth ? new Date(data.dateOfBirth) : null,
        };
        this.profileSnapshot = { ...this.userProfile };
        if (data.profilePicture) {
          this.profilePictureUrl = 'data:image/jpeg;base64,' + data.profilePicture;
        }
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.snackBar.open(this.t('settings.snackbar.loadError'), this.t('settings.snackbar.close'), { duration: 3000 });
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── Edit toggle ──────────────────────────────────────────

  toggleEdit(): void {
    this.isEditing = !this.isEditing;
    if (!this.isEditing) {
      this.userProfile         = { ...this.profileSnapshot };
      this.croppedImageBase64  = '';
      this.croppedImageDataUrl = '';
      this.validationErrors    = {};
    }
  }

  // ── Validacija ───────────────────────────────────────────

  private validateProfile(): boolean {
    this.validationErrors = {};

    if (!this.userProfile.firstName?.trim())
      this.validationErrors['firstName'] = this.t('settings.validation.firstNameRequired');

    if (!this.userProfile.lastName?.trim())
      this.validationErrors['lastName'] = this.t('settings.validation.lastNameRequired');

    if (!this.userProfile.email?.trim())
      this.validationErrors['email'] = this.t('settings.validation.emailRequired');
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.userProfile.email))
      this.validationErrors['email'] = this.t('settings.validation.emailInvalid');

    if (!this.userProfile.phoneNumber?.trim())
      this.validationErrors['phoneNumber'] = this.t('settings.validation.phoneRequired');

    if (!this.userProfile.dateOfBirth)
      this.validationErrors['dateOfBirth'] = this.t('settings.validation.dobRequired');

    if (!this.userProfile.gender)
      this.validationErrors['gender'] = this.t('settings.validation.genderRequired');

    if (!this.userProfile.country?.trim())
      this.validationErrors['country'] = this.t('settings.validation.countryRequired');

    if (!this.userProfile.city?.trim())
      this.validationErrors['city'] = this.t('settings.validation.cityRequired');

    return Object.keys(this.validationErrors).length === 0;
  }

  // ── Snimanje ─────────────────────────────────────────────

  onSaveProfile(): void {
    if (!this.validateProfile()) {
      this.snackBar.open(this.t('settings.snackbar.formErrors'), this.t('settings.snackbar.close'), { duration: 3000 });
      return;
    }

    this.isSaving = true;

    const dto: UpdateVolunteerRequest = {
      firstName:      this.userProfile.firstName.trim(),
      lastName:       this.userProfile.lastName.trim(),
      email:          this.userProfile.email.trim(),
      phoneNumber:    this.userProfile.phoneNumber.trim(),
      city:           this.userProfile.city.trim(),
      country:        this.userProfile.country.trim(),
      gender:         this.userProfile.gender,
      dateOfBirth:    this.userProfile.dateOfBirth
        ? this.userProfile.dateOfBirth.toISOString().split('T')[0]
        : undefined,
      profilePicture: this.croppedImageBase64 || undefined,
    };

    this.volunteerService.updateProfile(dto).subscribe({
      next: () => {
        if (this.croppedImageDataUrl) {
          this.profilePictureUrl = this.croppedImageDataUrl;
        }
        this.profileSnapshot     = { ...this.userProfile };
        this.croppedImageBase64  = '';
        this.croppedImageDataUrl = '';
        this.isEditing           = false;
        this.isSaving            = false;
        this.cdr.detectChanges();
        this.snackBar.open(this.t('settings.snackbar.saveSuccess'), this.t('settings.snackbar.close'), {
          duration: 3000, panelClass: ['success-snackbar']
        });
      },
      error: (err) => {
        const msg = typeof err?.error === 'string' ? err.error : this.t('settings.snackbar.saveError');
        this.snackBar.open(msg, this.t('settings.snackbar.close'), { duration: 3000, panelClass: ['error-snackbar'] });
        this.isSaving = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── Crop ─────────────────────────────────────────────────

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const file = input.files[0];
    const validation = validateImageFile(file);
    if (!validation.valid) {
      this.snackBar.open(validation.error!, this.t('settings.snackbar.close'), { duration: 4000 });
      input.value = '';
      return;
    }

    this.imageLoaded         = false;
    this.cropperReady        = false;
    this.croppedImageBase64  = '';
    this.croppedImageDataUrl = '';
    this.imageFile           = file;
    this.showCropOverlay     = true;
    this.cdr.detectChanges();
    input.value = '';
  }

  onImageLoaded(_image: LoadedImage): void {
    this.imageLoaded = true;
    this.cdr.detectChanges();
  }

  onCropperReady(): void {
    this.cropperReady = true;
    this.cdr.detectChanges();
  }

  onImageCropped(event: ImageCroppedEvent): void {
    if (event.blob) {
      const reader = new FileReader();
      reader.onload = () => {
        const result = reader.result as string;
        this.croppedImageDataUrl = result;
        this.croppedImageBase64  = result.split(',')[1] ?? '';
        this.cdr.detectChanges();
      };
      reader.readAsDataURL(event.blob);
    } else if (event.base64) {
      this.croppedImageDataUrl = event.base64;
      this.croppedImageBase64  = event.base64.split(',')[1] ?? '';
      this.cdr.detectChanges();
    }
  }

  onLoadImageFailed(): void {
    this.snackBar.open(this.t('settings.snackbar.badImage'), this.t('settings.snackbar.close'), { duration: 3000 });
    this.closeCropOverlay();
  }

  confirmCrop(): void {
    if (!this.croppedImageBase64) return;
    this.showCropOverlay = false;
  }

  closeCropOverlay(): void {
    this.showCropOverlay     = false;
    this.imageFile           = undefined;
    this.imageLoaded         = false;
    this.cropperReady        = false;
    this.croppedImageBase64  = '';
    this.croppedImageDataUrl = '';
  }

  // ── Delete ───────────────────────────────────────────────

  openDeleteModal(): void {
    this.showDeleteModal   = true;
    this.deleteConfirmText = '';
  }

  closeDeleteModal(): void {
    this.showDeleteModal   = false;
    this.deleteConfirmText = '';
  }

  get deleteConfirmWord(): string {
    return this.t('settings.deleteModal.confirmWord');
  }

  confirmDelete(): void {
    if (this.deleteConfirmText !== this.deleteConfirmWord) return;

    this.volunteerService.deleteProfile().subscribe({
      next: () => {
        this.snackBar.open(this.t('settings.snackbar.deleteSuccess'), this.t('settings.snackbar.close'), { duration: 3000 });
        this.accountService.logout();
        this.router.navigate(['/landingpage']);
      },
      error: () => {
        this.snackBar.open(this.t('settings.snackbar.deleteError'), this.t('settings.snackbar.close'), {
          duration: 3000, panelClass: ['error-snackbar']
        });
      }
    });
  }

  // ── Helpers ──────────────────────────────────────────────

  get displayName(): string {
    const f = this.userProfile.firstName;
    const l = this.userProfile.lastName;
    return (f || l) ? `${f} ${l}`.trim() : 'Volonter';
  }

  clearError(field: string): void {
    this.validationErrors[field] = '';
  }

  get currentLangFlag(): string {
    return this.langService.languages.find(l => l.code === this.langService.current)?.flag ?? '🌐';
  }
}
