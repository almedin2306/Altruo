import { Component, Inject, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';
import { MatStep, MatStepLabel, MatStepper, MatStepperNext, MatStepperPrevious } from '@angular/material/stepper';
import { MatIconButton, MatButtonModule } from '@angular/material/button';
import { MatFormField, MatLabel, MatFormFieldModule, MatError } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIcon, MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { DateAdapter, MAT_DATE_FORMATS } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { NgForOf, NgIf } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { GoogleMap, MapMarker } from '@angular/google-maps';
import { validateImageFile } from '../../../helper/image-validation';
import { Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { DialogTemplateComponent } from '../dialog-template/dialog-template.component';
import { EventService, CategoryDto, EventDetailDto } from '../../../_services/event.service';
import { EuropeanDateAdapter, EUROPEAN_DATE_FORMATS } from './european-date-adapter';

/**
 * Cross-field validator for the basicInfoFormGroup.
 *
 * Why a GROUP-level validator instead of per-control?
 *   We need to compare values across multiple controls simultaneously:
 *   - datum.start vs datum.end (date ordering)
 *   - pocetak vs kraj (time ordering when same day)
 *   Per-control validators only see their own value.
 *
 * Why a factory function with `isEditing` parameter?
 *   When editing an existing event, the start date may already be in the past
 *   (e.g., an ongoing event). We skip the "no past dates" check for edits.
 *
 * Returns null when valid, or an object with error keys when invalid.
 * The stepper's [stepControl] automatically disables "Dalje" when errors exist.
 */
function dateRangeValidator(isEditing: boolean) {
  return (group: AbstractControl): ValidationErrors | null => {
    const datumGroup = group.get('datum');
    const startDate: Date | null = datumGroup?.get('start')?.value;
    const endDate: Date | null = datumGroup?.get('end')?.value;
    const startTime: string = group.get('pocetak')?.value || '';
    const endTime: string = group.get('kraj')?.value || '';

    const errors: ValidationErrors = {};

    // If dates are not filled in yet, skip — Validators.required handles that
    if (!startDate || !endDate) {
      return null;
    }

    // Check 1: Start date not in the past (new events only)
    if (!isEditing) {
      const today = new Date();
      today.setHours(0, 0, 0, 0);
      const startCopy = new Date(startDate);
      startCopy.setHours(0, 0, 0, 0);

      if (startCopy < today) {
        errors['startDateInPast'] = true;
      }
    }

    // Check 2: End date must be on or after start date
    const startOnly = new Date(startDate);
    startOnly.setHours(0, 0, 0, 0);
    const endOnly = new Date(endDate);
    endOnly.setHours(0, 0, 0, 0);

    if (endOnly < startOnly) {
      errors['endBeforeStart'] = true;
    }

    // Check 3: If same calendar day, end time must be AFTER start time
    if (startTime && endTime && startOnly.getTime() === endOnly.getTime()) {
      const [sh, sm] = startTime.split(':').map(Number);
      const [eh, em] = endTime.split(':').map(Number);
      const startMinutes = sh * 60 + sm;
      const endMinutes = eh * 60 + em;

      if (endMinutes <= startMinutes) {
        errors['endTimeBeforeStartTime'] = true;
      }
    }

    return Object.keys(errors).length > 0 ? errors : null;
  };
}

@Component({
  selector: 'app-create-event-dialog',
  imports: [
    MatStep, ReactiveFormsModule, MatStepper, MatDialogTitle,
    MatIconButton, MatStepLabel, MatFormField, MatLabel, MatIcon, MatError,
    MatInputModule, MatFormFieldModule, MatButtonModule, MatIconModule,
    MatDatepickerModule, HttpClientModule,
    MatChipsModule, MatSelectModule, MatStepperPrevious, MatStepperNext,
    NgIf, NgForOf,
    GoogleMap, MapMarker
  ],
  /**
   * KEY FIX: Provide DateAdapter and MAT_DATE_FORMATS at the COMPONENT level.
   *
   * The old code imported MatNativeDateModule in the imports array, but for
   * standalone components this does NOT register the DateAdapter provider
   * in the injector → the calendar popup silently fails to open.
   *
   * By providing our custom EuropeanDateAdapter here, we fix:
   *   1. Calendar opens (DateAdapter is now available)
   *   2. Dates parse correctly as dd.MM.yyyy (not US month-first)
   *   3. Calendar displays Bosnian month/day names + Monday-first weeks
   */
  providers: [
    { provide: DateAdapter, useClass: EuropeanDateAdapter },
    { provide: MAT_DATE_FORMATS, useValue: EUROPEAN_DATE_FORMATS },
  ],
  templateUrl: './create-event-dialog.component.html',
  standalone: true,
  styleUrls: ['./create-event-dialog.component.css']
})
export class CreateEventDialogComponent implements OnInit, OnDestroy {
  @ViewChild('stepper') stepper!: MatStepper;
  @ViewChild('fileInput') fileInput!: ElementRef;

  basicInfoFormGroup: FormGroup;
  detailsFormGroup: FormGroup;

  categories: CategoryDto[] = [];
  selectedCategoryId: number | null = null;
  imagePreviewUrl: string | ArrayBuffer | null = null;
  selectedFileName = 'Nijedna datoteka nije odabrana';
  imageBase64: string | null = null;

  isEditing = false;
  eventData: EventDetailDto | null = null;

  /**
   * Minimum selectable date in the calendar popup.
   * Set to today — past dates are greyed out so the user can't click them.
   * This is a UX guard; the cross-field validator catches it too.
   * For editing, we set minDate to null so existing past dates are allowed.
   */
  minDate: Date | null;

  private locationSubscription: Subscription | undefined;

  zoom = 12;
  center: google.maps.LatLngLiteral = { lat: 43.8576, lng: 18.4094 };
  markerPosition: google.maps.LatLngLiteral = { lat: 43.8576, lng: 18.4094 };

  selectedLatitude: number | null = null;
  selectedLongitude: number | null = null;

  constructor(
    public dialogRef: MatDialogRef<CreateEventDialogComponent>,
    public dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private fb: FormBuilder,
    private http: HttpClient,
    private eventService: EventService
  ) {
    // Determine editing mode BEFORE building the form,
    // because the validator factory needs isEditing
    if (this.data?.isEditing) {
      this.isEditing = true;
      this.eventData = this.data.eventData;
    }

    // Set minDate: today for new events, null for editing
    this.minDate = this.isEditing ? null : new Date();

    this.basicInfoFormGroup = this.fb.group({
      naziv: ['', Validators.required],
      datum: this.fb.group({
        start: [null, Validators.required],
        end: [null, Validators.required]
      }),
      pocetak: ['', Validators.required],
      kraj: ['', Validators.required],
      mjesto: ['', Validators.required]
    }, {
      validators: dateRangeValidator(this.isEditing)
    });

    this.detailsFormGroup = this.fb.group({
      opis: ['', Validators.required],
      categoryId: [null, Validators.required],
      profilnaSlika: [null]
    });
  }

  ngOnInit(): void {
    // Load categories
    this.eventService.getCategories().subscribe({
      next: (cats) => this.categories = cats
    });

    // Geocoding subscription
    this.locationSubscription = this.basicInfoFormGroup.get('mjesto')?.valueChanges
      .pipe(debounceTime(500), distinctUntilChanged())
      .subscribe(address => {
        if (address) {
          this.geocodeAddress(address).subscribe((res: any) => {
            if (res.results?.length > 0) {
              const loc = res.results[0].geometry.location;
              this.center = { lat: loc.lat, lng: loc.lng };
              this.markerPosition = { lat: loc.lat, lng: loc.lng };
              this.zoom = 15;
              this.selectedLatitude = loc.lat;
              this.selectedLongitude = loc.lng;
            }
          });
        }
      });

    if (this.isEditing && this.eventData) {
      this.populateFormWithData();
    }
  }

  ngOnDestroy(): void {
    this.locationSubscription?.unsubscribe();
  }

  populateFormWithData(): void {
    if (!this.eventData) return;

    this.basicInfoFormGroup.patchValue({
      naziv: this.eventData.name,
      datum: {
        start: new Date(this.eventData.startDate),
        end: new Date(this.eventData.endDate)
      },
      pocetak: this.formatTimeOnly(this.eventData.startDate),
      kraj: this.formatTimeOnly(this.eventData.endDate),
      mjesto: this.eventData.location
    });

    this.detailsFormGroup.patchValue({
      opis: this.eventData.description,
      categoryId: this.eventData.categoryId
    });

    this.selectedCategoryId = this.eventData.categoryId;

    if (this.eventData.image) {
      this.imagePreviewUrl = 'data:image/jpeg;base64,' + this.eventData.image;
      this.imageBase64 = this.eventData.image;
      this.selectedFileName = 'Slika je već odabrana';
    }

    if (this.eventData.latitude != null && this.eventData.longitude != null) {
      this.selectedLatitude = this.eventData.latitude;
      this.selectedLongitude = this.eventData.longitude;
      this.center = { lat: this.eventData.latitude, lng: this.eventData.longitude };
      this.markerPosition = { lat: this.eventData.latitude, lng: this.eventData.longitude };
      this.zoom = 15;
    } else {
      this.geocodeAddress(this.eventData.location).subscribe((res: any) => {
        if (res.results?.length > 0) {
          const loc = res.results[0].geometry.location;
          this.center = { lat: loc.lat, lng: loc.lng };
          this.markerPosition = { lat: loc.lat, lng: loc.lng };
          this.selectedLatitude = loc.lat;
          this.selectedLongitude = loc.lng;
          this.zoom = 15;
        }
      });
    }
  }

  private formatTimeOnly(dateStr: string): string {
    const d = new Date(dateStr);
    return d.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
  }

  // ---- Map ----
  geocodeAddress(address: string) {
    const apiKey = 'YOUR_GOOGLE_API_KEY';
    return this.http.get(`https://maps.googleapis.com/maps/api/geocode/json?address=${encodeURIComponent(address)}&key=${apiKey}`);
  }

  reverseGeocode(lat: number, lng: number) {
    const apiKey = 'YOUR_GOOGLE_API_KEY';
    return this.http.get(`https://maps.googleapis.com/maps/api/geocode/json?latlng=${lat},${lng}&key=${apiKey}`);
  }

  onMapClicked(event: any): void {
    const latLng = event.latLng;
    const lat = latLng.lat();
    const lng = latLng.lng();
    this.markerPosition = { lat, lng };
    this.center = { lat, lng };
    this.zoom = 15;

    this.selectedLatitude = lat;
    this.selectedLongitude = lng;

    this.reverseGeocode(lat, lng).subscribe((res: any) => {
      if (res.results?.length > 0) {
        const components = res.results[0].address_components;
        let street = '', streetNumber = '', city = '';
        for (const c of components) {
          if (c.types.includes('route')) street = c.long_name;
          if (c.types.includes('street_number')) streetNumber = c.long_name;
          if (c.types.includes('locality')) city = c.long_name;
        }
        this.basicInfoFormGroup.get('mjesto')?.setValue(`${street} ${streetNumber}, ${city}`, { emitEvent: false });
      }
    });
  }

  // ---- Image ----
  onFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;

    const validation = validateImageFile(file);
    if (!validation.valid) {
      alert(validation.error);
      event.target.value = '';
      return;
    }

    this.selectedFileName = file.name;
    const reader = new FileReader();
    reader.onload = (e) => {
      this.imagePreviewUrl = e.target?.result || null;
      const result = e.target?.result as string;
      this.imageBase64 = result?.split(',')[1] || null;
    };
    reader.readAsDataURL(file);
    this.detailsFormGroup.get('profilnaSlika')?.setValue(file);
  }

  // ---- Submit ----
  submitFunction(): void {
    if (this.basicInfoFormGroup.invalid || this.detailsFormGroup.invalid) return;

    const basic = this.basicInfoFormGroup.value;
    const details = this.detailsFormGroup.value;

    const startDate = new Date(basic.datum.start);
    const endDate = new Date(basic.datum.end);

    const [sh, sm] = basic.pocetak.split(':').map(Number);
    const [eh, em] = basic.kraj.split(':').map(Number);
    startDate.setHours(sh, sm, 0, 0);
    endDate.setHours(eh, em, 0, 0);

    /**
     * toISOString() produces UTC ISO 8601 format: "2026-04-01T10:00:00.000Z"
     * The C# backend receives this as DateTime and ASP.NET Core's JSON
     * deserializer handles ISO 8601 natively — no format adjustment needed.
     */
    const result = {
      name: basic.naziv,
      description: details.opis,
      location: basic.mjesto,
      latitude: this.selectedLatitude,
      longitude: this.selectedLongitude,
      startDate: startDate.toISOString(),
      endDate: endDate.toISOString(),
      categoryId: details.categoryId,
      image: this.imageBase64,
      status: this.isEditing ? this.eventData?.status : undefined
    };

    this.dialogRef.close(result);
  }

  onNoClick(): void {
    const dialogRef = this.dialog.open(DialogTemplateComponent, {
      width: '400px',
      data: {
        dialogHeader: 'Potvrdi izlaz',
        dialogContent: `Da li ste sigurni da želite napustiti ${this.isEditing ? 'uređivanje' : 'kreiranje'} događaja?`,
        btn1: 'Odustani',
        btn2: 'Izađi'
      },
      disableClose: true
    });
    dialogRef.afterClosed().subscribe(result => { if (result) this.dialogRef.close(); });
  }

  protected readonly google = google;
}
