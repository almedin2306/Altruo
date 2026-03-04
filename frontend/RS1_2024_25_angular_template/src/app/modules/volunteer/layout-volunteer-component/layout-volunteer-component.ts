import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatIcon, MatIconModule } from '@angular/material/icon';
import { MatButtonModule, MatIconButton } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { MatMenuModule } from '@angular/material/menu';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { FormsModule } from '@angular/forms'; // Za ngModel
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import {MyAuthService} from '../../../services/auth-services/my-auth.service';


@Component({
  selector: 'app-layout-volunteer-component',
  standalone: false,
  templateUrl: './layout-volunteer-component.html',
  styleUrl: './layout-volunteer-component.css',
})
export class LayoutVolunteerComponent {
  showProfileMenu = false;
  showReportProblemModal = false;

  reportTypes = [
    'Impersonacija',
    'Kršenje pravila',
    'Tehnički problem',
    'Greška u podacima',
    'Sigurnosni problem',
    'Pitanje',
    'Prijedlog',
    'Bug u aplikaciji',
    'Problem s prijavom',
    'Drugo'
  ];

  selectedReportType = '';
  reportTitle = '';
  reportDescription = '';

  showNotification: boolean = false;
  notificationMessage: string = '';

  constructor(public router: Router,private snackBar: MatSnackBar, private authService: MyAuthService) {}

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

    setTimeout(() => {
      this.showNotification = false;
    }, 3000); // hide after 3 seconds
  }

  protected playSound(soundName: string): void {
    const audio = new Audio();
    audio.src = `${soundName}.mp3`;
    audio.load();
    audio.play()
      .catch(error => console.error("Greška pri reprodukciji zvuka:", error));
  }

  submitReport(): void {
    if (this.selectedReportType && this.reportTitle && this.reportDescription) {
      console.log('Problem Reported:', {
        type: this.selectedReportType,
        title: this.reportTitle,
        description: this.reportDescription
      });
      // Ovdje biste implementirali logiku za slanje podataka na server
      this.closeReportModal();
      this.showSnackbarNotification('Uspješno ste prijavili problem.');
      this.playSound('success');
    } else {
      console.log('Please fill out all fields.');
    }
  }

  logout():void{
    this.authService.logout();
  }
}
