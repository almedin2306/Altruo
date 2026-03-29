import { Component, Inject, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatStep, MatStepLabel, MatStepper, MatStepperNext, MatStepperPrevious } from '@angular/material/stepper';
import { MatIconButton, MatButtonModule } from '@angular/material/button';
import { MatFormField, MatLabel, MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIcon, MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule, MatDateRangeInput, MatStartDate, MatEndDate } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule, MatSelectChange } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { NgForOf, NgIf } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { GoogleMap, MapMarker } from '@angular/google-maps';
import { validateImageFile } from '../../../helper/image-validation';
import { Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { DialogTemplateComponent } from '../dialog-template/dialog-template.component';
import { EventService, CategoryDto, EventDetailDto } from '../../../_services/event.service';

@Component({
  selector: 'app-create-event-dialog',
  imports: [
    MatStep, ReactiveFormsModule, MatStepper, MatDialogTitle,
    MatIconButton, MatStepLabel, MatFormField, MatLabel, MatIcon,
    MatInputModule, MatFormFieldModule, MatButtonModule, MatIconModule,
    MatDatepickerModule, MatNativeDateModule, HttpClientModule,
    MatChipsModule, MatSelectModule, MatStepperPrevious, MatStepperNext,
    NgIf, NgForOf, MatDateRangeInput, MatStartDate, MatEndDate,
    GoogleMap, MapMarker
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

  private locationSubscription: Subscription | undefined;

  zoom = 12;
  center: google.maps.LatLngLiteral = { lat: 43.8576, lng: 18.4094 };
  markerPosition: google.maps.LatLngLiteral = { lat: 43.8576, lng: 18.4094 };

  // ── NEW: Track selected coordinates ──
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
    this.basicInfoFormGroup = this.fb.group({
      naziv: ['', Validators.required],
      datum: this.fb.group({
        start: ['', Validators.required],
        end: ['', Validators.required]
      }),
      pocetak: ['', Validators.required],
      kraj: ['', Validators.required],
      mjesto: ['', Validators.required]
    });

    this.detailsFormGroup = this.fb.group({
      opis: ['', Validators.required],
      categoryId: [null, Validators.required],
      profilnaSlika: [null]
    });

    if (this.data?.isEditing) {
      this.isEditing = true;
      this.eventData = this.data.eventData;
    }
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
              // ── NEW: Save coordinates from geocoding ──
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

    // ── NEW: Restore coordinates if they exist on the event ──
    if (this.eventData.latitude != null && this.eventData.longitude != null) {
      this.selectedLatitude = this.eventData.latitude;
      this.selectedLongitude = this.eventData.longitude;
      this.center = { lat: this.eventData.latitude, lng: this.eventData.longitude };
      this.markerPosition = { lat: this.eventData.latitude, lng: this.eventData.longitude };
      this.zoom = 15;
    } else {
      // Fallback: geocode the location string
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

    // ── NEW: Save coordinates from map click ──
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

    const result = {
      name: basic.naziv,
      description: details.opis,
      location: basic.mjesto,
      latitude: this.selectedLatitude,    // ── NEW ──
      longitude: this.selectedLongitude,  // ── NEW ──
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
