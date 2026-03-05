import { Component, OnInit, HostListener, ElementRef } from '@angular/core';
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
   * async pipe u HTML-u garantuje da Angular detektuje svaku novu
   * emitovanu vrijednost i odmah re-renderuje.
   */
  profilePicUrl$ = new BehaviorSubject<string | SafeUrl>(DEFAULT_AVATAR);

  reportTypes = [
    'Impersonacija', 'Kršenje pravila', 'Tehnički problem',
    'Greška u podacima', 'Sigurnosni problem', 'Pitanje',
    'Prijedlog', 'Bug u aplikaciji', 'Problem s prijavom', 'Drugo'
  ];

  selectedReportType  = '';
  reportTitle         = '';
  reportDescription   = '';
  showNotification    = false;
  notificationMessage = '';

  constructor(
      public router: Router,
      private snackBar: MatSnackBar,
      private accountService: AccountService,
      private sanitizer: DomSanitizer,
      private authService: MyAuthService,
      private elementRef: ElementRef,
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
          this.profilePicUrl$.next(
              this.sanitizer.bypassSecurityTrustUrl(dataUri)
          );
        }
      },
      error: () => {
        console.warn('Nije moguće učitati profilnu sliku.');
        this.profilePicUrl$.next(DEFAULT_AVATAR);
      }
    });
  }

  isLinkActive(url: string): boolean {
    return this.router.url === url ||
        (url === '/volunteer/home' && this.router.url === '/volunteer');
  }

  toggleProfileMenu(event: Event): void {
    event.stopPropagation(); // spriječi da document:click odmah zatvori meni
    this.showProfileMenu = !this.showProfileMenu;
  }

  /**
   * Zatvori profil meni kada korisnik klikne bilo gdje izvan njega.
   * Ovo rješava problem "dvostrukog klika" — bez ovog handlera,
   * nekad je meni ostajao otvoren i trebalo je eksplicitno kliknuti
   * ponovo da bi se zatvorio/otovorio ispravno.
   */
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    if (this.showProfileMenu) {
      const menuContainer = this.elementRef.nativeElement.querySelector('.profile-menu-container');
      const profilePic    = this.elementRef.nativeElement.querySelector('.profile-pic');
      const target = event.target as Node;

      if (menuContainer && !menuContainer.contains(target) &&
          profilePic   && !profilePic.contains(target)) {
        this.showProfileMenu = false;
      }
    }
  }

  showReportModal(): void {
    this.showProfileMenu = false;
    this.showReportProblemModal = true;
  }

  closeReportModal(): void {
    this.showReportProblemModal = false;
    this.selectedReportType = '';
    this.reportTitle        = '';
    this.reportDescription  = '';
  }

  goToSettings(): void {
    this.showProfileMenu = false;
    this.router.navigate(['/volunteer/settings']);
  }

  showSnackbarNotification(message: string): void {
    this.notificationMessage = message;
    this.showNotification    = true;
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
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/landingpage/login']);
  }
}
