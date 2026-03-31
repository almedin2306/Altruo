import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { MyAuthService } from '../../../services/auth-services/my-auth.service';
import { NotificationService } from '../../../_services/notification.service';

// Interface za obavijesti
interface Notification {
  message: string;
  timestamp: Date;
  read: boolean;
}

@Component({
  selector: 'app-layout',
  standalone: false,
  templateUrl: './admin-layout.component.html',
  styleUrls: ['./admin-layout.component.css']
})
export class AdminLayoutComponent implements OnInit, OnDestroy {

  isDarkMode = false;
  private themeSubscription: Subscription | undefined;

  showNotifications = false;
  notifications: Notification[] = [
    { message: 'Nova organizacija "Zelena Pomoć" se registrirala.', timestamp: new Date(), read: false },
    { message: 'Volonter "Aldin Kolić" se registrirao.', timestamp: new Date(Date.now() - 60000), read: false },
    { message: 'Volonter "Nadir Kajtaz" je prijavio problem.', timestamp: new Date(Date.now() - 3600000), read: true },
    { message: 'Događaj "Čišćenje parka" je kreiran.', timestamp: new Date(Date.now() - 7200000), read: true },
  ];

  get unreadNotificationCount(): number {
    return this.notifications.filter(n => !n.read).length;
  }

  constructor(
    public router: Router,
    private authService: MyAuthService,
    private notify: NotificationService,
  ) {}

  ngOnInit(): void {
  }

  ngOnDestroy(): void {
    if (this.themeSubscription) {
      this.themeSubscription.unsubscribe();
    }
  }

  toggleNotifications(): void {
    this.showNotifications = !this.showNotifications;
    if (this.showNotifications) {
      this.markAllAsRead();
    }
  }

  closeNotifications(): void {
    this.showNotifications = false;
  }

  markAllAsRead(): void {
    this.notifications.forEach(n => n.read = true);
  }

  isLinkActive(url: string): boolean {
    return this.router.url === url || (url === '/home' && this.router.url === '/');
  }

  /** Prikazuje info notifikaciju za neimplementirane stavke menija */
  notImplemented(): void {
    this.notify.info('Nije implementirano u trenutnoj verziji.');
  }

  /** Odjava korisnika i preusmjeravanje na login */
  logout(): void {
    this.authService.logout();
    this.router.navigate(['/landingpage/login']);
  }
}
