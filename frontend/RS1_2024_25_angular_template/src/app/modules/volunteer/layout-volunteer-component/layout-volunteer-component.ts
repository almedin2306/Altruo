import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { BehaviorSubject } from 'rxjs';

import { AccountService } from '../../../_services/account.service';
import { MyAuthService } from '../../../services/auth-services/my-auth.service';

const DEFAULT_AVATAR = 'https://t4.ftcdn.net/jpg/03/64/21/11/360_F_364211147_1qgLVxv1Tcq0Ohz3FawUfrtONzz8nq3e.jpg';

@Component({
  selector: 'app-layout-volunteer-component',
  standalone: false,
  templateUrl: './layout-volunteer-component.html',
  styleUrl: './layout-volunteer-component.css',
})
export class LayoutVolunteerComponent implements OnInit {

  showProfileMenu = false;
  showReportProblemModal = false;

  /**
   * BehaviorSubject drži trenutnu vrijednost profilne slike.
   * U HTML-u koristimo async pipe: (profilePicUrl$ | async)
   *
   * Zašto ovo rješava problem:
   * Sa direktnim property bindingom ([src]="profilePicUrl"), OnPush
   * change detection ne vidi promjenu SafeUrl objekta jer je referenca
   * ista nakon sanitizacije. BehaviorSubject + async pipe garantuje da
   * Angular detektuje svaku novu emitovanu vrijednost i odmah re-renderuje.
   */
  profilePicUrl$ = new BehaviorSubject<string | SafeUrl>(DEFAULT_AVATAR);

  reportTypes = [
    'Impersonacija', 'Kršenje pravila', 'Tehnički problem',
    'Greška u podacima', 'Sigurnosni problem', 'Pitanje',
    'Prijedlog', 'Bug u aplikaciji', 'Problem s prijavom', 'Drugo'
  ];

  selectedReportType = '';
  reportTitle = '';
  reportDescription = '';
  showNotification = false;
  notificationMessage = '';

  constructor(
    public router: Router,
    private snackBar: MatSnackBar,
    private accountService: AccountService,
    private sanitizer: DomSanitizer,
    private authService: MyAuthService,
  ) {}

  ngOnInit(): void {
    this.loadProfilePicture();
  }

  private loadProfilePicture(): void {
    if (!this.authService.isLoggedIn()) return;

    this.accountService.getMe().subscribe({
      next: (me) => {
        if (me.profilePicture) {
          const dataUri = `data:image/jpeg;base64,${me.profilePicture}`;
          // Emitujemo novu vrijednost — async pipe u HTML-u to odmah prikazuje
          this.profilePicUrl$.next(
            this.sanitizer.bypassSecurityTrustUrl(dataUri)
          );
        }
        // Ako nema slike — BehaviorSubject zadržava DEFAULT_AVATAR
      },
      error: () => {
        console.warn('Nije moguće učitati profilnu sliku.');
        // Eksplicitno emitujemo default da budemo sigurni
        this.profilePicUrl$.next(DEFAULT_AVATAR);
      }
    });
  }

  isLinkActive(url: string): boolean {
    return this.router.url === url || (url === '/volunteer/home' && this.router.url === '/volunteer');
  }

  toggleProfileMenu(): void {
    this.showProfileMenu = !this.showProfileMenu;
  }

  showReportModal(): void {
    this.showProfileMenu = false;
    this.showReportProblemModal = true;
  }

  closeReportModal(): void {
    this.showReportProblemModal = false;
    this.selectedReportType = '';
    this.reportTitle = '';
    this.reportDescription = '';
  }

  showSnackbarNotification(message: string): void {
    this.notificationMessage = message;
    this.showNotification = true;
    setTimeout(() => { this.showNotification = false; }, 3000);
  }

  protected playSound(soundName: string): void {
    const audio = new Audio();
    audio.src = `${soundName}.mp3`;
    audio.load();
    audio.play().catch(error => console.error('Greška pri reprodukciji zvuka:', error));
  }

  submitReport(): void {
    if (this.selectedReportType && this.reportTitle && this.reportDescription) {
      this.closeReportModal();
      this.showSnackbarNotification('Uspješno ste prijavili problem.');
      this.playSound('success');
    } else {
      console.log('Please fill out all fields.');
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/landingpage/login']);
  }
}
