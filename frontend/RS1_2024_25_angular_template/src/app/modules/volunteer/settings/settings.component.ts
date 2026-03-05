import { Component, ChangeDetectorRef, OnInit } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';
import { VolunteerService, UpdateVolunteerRequest } from '../../../_services/volunteer.service';
import { AccountService } from '../../../_services/account.service';

@Component({
  selector: 'app-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.css',
})
export class SettingsComponent implements OnInit {

  selectedTabIndex = 0;
  isLoading = false;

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

  validationErrors: { [key: string]: string } = {};

  genderOptions = ['Male', 'Female', 'Other'];

  // ── Profilna slika ───────────────────────────────────────
  readonly DEFAULT_AVATAR = 'https://t4.ftcdn.net/jpg/03/64/21/11/360_F_364211147_1qgLVxv1Tcq0Ohz3FawUfrtONzz8nq3e.jpg';
  profilePictureUrl = this.DEFAULT_AVATAR;

  // Crop state
  showCropOverlay     = false;
  imageFile: File | undefined = undefined;
  imageLoaded         = false;
  cropperReady        = false;
  croppedImageDataUrl = '';
  croppedImageBase64  = '';

  constructor(
    private snackBar:         MatSnackBar,
    private volunteerService: VolunteerService,
    private accountService:   AccountService,
    private router:           Router,
    private cdr:              ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadProfile();
  }

  // ── Učitavanje profila ───────────────────────────────────

  loadProfile(): void {
    this.isLoading = true;
    this.volunteerService.getMyProfile().subscribe({
      next: (data) => {
        this.userProfile.firstName   = data.firstName;
        this.userProfile.lastName    = data.lastName;
        this.userProfile.email       = data.email;
        this.userProfile.phoneNumber = data.phoneNumber;
        this.userProfile.city        = data.city;
        this.userProfile.country     = data.country;
        this.userProfile.gender      = data.gender;
        this.userProfile.dateOfBirth = data.dateOfBirth ? new Date(data.dateOfBirth) : null;
        if (data.profilePicture) {
          this.profilePictureUrl = 'data:image/jpeg;base64,' + data.profilePicture;
        }
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.snackBar.open('Greška pri učitavanju profila', 'Zatvori', { duration: 3000 });
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── Validacija ───────────────────────────────────────────

  private validateProfile(): boolean {
    this.validationErrors = {};

    if (!this.userProfile.firstName?.trim())
      this.validationErrors['firstName'] = 'Ime je obavezno';

    if (!this.userProfile.lastName?.trim())
      this.validationErrors['lastName'] = 'Prezime je obavezno';

    if (!this.userProfile.email?.trim())
      this.validationErrors['email'] = 'Email je obavezan';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.userProfile.email))
      this.validationErrors['email'] = 'Email adresa nije ispravna';

    if (!this.userProfile.phoneNumber?.trim())
      this.validationErrors['phoneNumber'] = 'Broj telefona je obavezan';

    if (!this.userProfile.dateOfBirth)
      this.validationErrors['dateOfBirth'] = 'Datum rođenja je obavezan';

    if (!this.userProfile.gender)
      this.validationErrors['gender'] = 'Spol je obavezan';

    if (!this.userProfile.country?.trim())
      this.validationErrors['country'] = 'Država je obavezna';

    if (!this.userProfile.city?.trim())
      this.validationErrors['city'] = 'Grad je obavezan';

    return Object.keys(this.validationErrors).length === 0;
  }

  // ── Snimanje profila ─────────────────────────────────────

  onSaveProfile(): void {
    if (!this.validateProfile()) {
      this.snackBar.open('Molimo ispravite greške u formi', 'Zatvori', { duration: 3000 });
      return;
    }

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
        this.croppedImageBase64  = '';
        this.croppedImageDataUrl = '';
        this.snackBar.open('Profil uspješno ažuriran!', 'Zatvori', {
          duration: 3000,
          panelClass: ['success-snackbar']
        });
      },
      error: (err) => {
        const msg = typeof err?.error === 'string' ? err.error : 'Greška pri ažuriranju profila';
        this.snackBar.open(msg, 'Zatvori', { duration: 3000, panelClass: ['error-snackbar'] });
      }
    });
  }

  // ── Crop profilne slike ──────────────────────────────────

  openFilePicker(fileInput: HTMLInputElement): void {
    fileInput.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const file = input.files[0];
    if (!file.type.startsWith('image/')) {
      this.snackBar.open('Molimo odaberite sliku', 'Zatvori', { duration: 3000 });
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
    this.snackBar.open('Odabrana datoteka nije ispravna slika.', 'Zatvori', { duration: 3000 });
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

  // ── Brisanje profila ─────────────────────────────────────

  onDeleteProfile(): void {
    if (!confirm('Da li ste sigurni da želite obrisati profil? Ova akcija je nepovratna.')) return;

    this.volunteerService.deleteProfile().subscribe({
      next: () => {
        this.accountService.logout();
        this.router.navigate(['/login']);
        this.snackBar.open('Profil uspješno obrisan', 'Zatvori', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Greška pri brisanju profila', 'Zatvori', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }
}
