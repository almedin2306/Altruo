import { Component, OnInit, AfterViewInit, ViewChild, ElementRef, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { FormsModule } from '@angular/forms';

import { Chart, registerables } from 'chart.js';
import { DashboardService } from '../../../_services/dashboard.service';
import { ActiveOrganizer, DashboardCounts } from '../../../_dto/DashboardModels';
import { NotificationService } from '../../../_services/notification.service';

Chart.register(...registerables);

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatSelectModule,
    FormsModule
    // NOTE: HttpClientModule was REMOVED — it was creating a separate HttpClient
    // that bypassed the JWT auth interceptor, causing 401 errors on load.
    // The root-level provideHttpClient() in AppModule handles it.
  ],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit, AfterViewInit {
  @ViewChild('activityChart') private chartRef!: ElementRef;
  public activityChart: Chart | undefined;

  dashboardData: DashboardCounts = {
    organizations: 0,
    volunteers: 0,
    events: 0
  };

  chartTypeOptions = [
    { value: 'volunteers', viewValue: 'Volunteers' },
    { value: 'organizations', viewValue: 'Organizations' },
    { value: 'events', viewValue: 'Events' }
  ];
  selectedChartType: 'volunteers' | 'organizations' | 'events' = 'volunteers';

  activeOrganizations: ActiveOrganizer[] = [];

  constructor(
    private dashboardService: DashboardService,
    private cdr: ChangeDetectorRef,
    private notify: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  ngAfterViewInit(): void {
    this.createActivityChart();
  }

  loadDashboardData(): void {
    this.dashboardService.getDashboardCounts().subscribe({
      next: (data) => {
        this.dashboardData = data;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju statistika.')
    });

    this.dashboardService.getActiveOrganizations().subscribe({
      next: (data) => {
        this.activeOrganizations = data;
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju aktivnih organizacija.')
    });

    this.fetchChartData();
  }

  fetchChartData(): void {
    this.dashboardService.getChartData(this.selectedChartType).subscribe({
      next: (chartData) => {
        if (this.activityChart) {
          this.activityChart.data.labels = chartData.labels;
          this.activityChart.data.datasets[0].data = chartData.data;
          this.activityChart.data.datasets[0].label = `Number of (${this.selectedChartType})`;
          this.activityChart.update();
        }
        this.cdr.detectChanges();
      },
      error: () => this.notify.error('Greška pri učitavanju podataka za grafikon.')
    });
  }

  onChartTypeChange(): void {
    this.fetchChartData();
  }

  createActivityChart(): void {
    const ctx = this.chartRef.nativeElement.getContext('2d');
    this.activityChart = new Chart(ctx, {
      type: 'line',
      data: {
        labels: [],
        datasets: [{
          label: 'Loading...',
          data: [],
          borderColor: '#f97828',
          backgroundColor: 'rgba(249, 120, 40, 0.2)',
          tension: 0.4,
          fill: true,
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: { y: { beginAtZero: true } },
        plugins: { legend: { display: true, position: 'top' } }
      }
    });
  }
}
