import { Component, OnInit, AfterViewInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http'; // Import HttpClientModule

import { Chart, registerables } from 'chart.js';
import { DashboardService } from '../../../_services/dashboard.service';
import { ActiveOrganizer, DashboardCounts } from '../../../_dto/DashboardModels'; // Import models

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
    FormsModule,
    HttpClientModule // Add HttpClientModule
  ],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit, AfterViewInit {
  @ViewChild('activityChart') private chartRef!: ElementRef;
  public activityChart: Chart | undefined;

  // Data for cards, initialized with defaults
  dashboardData: DashboardCounts = {
    organizations: 0,
    volunteers: 0,
    events: 0
  };

  // Data for activity graph
  chartTypeOptions = [
    { value: 'volunteers', viewValue: 'Volunteers' },
    { value: 'organizations', viewValue: 'Organizations' },
    { value: 'events', viewValue: 'Events' }
  ];
  selectedChartType: 'volunteers' | 'organizations' | 'events' = 'volunteers';

  // Data for most active organizations
  activeOrganizations: ActiveOrganizer[] = [];

  constructor(private dashboardService: DashboardService) { }

  ngOnInit(): void {
    this.loadDashboardData();
  }

  ngAfterViewInit(): void {
    this.createActivityChart();
  }

  loadDashboardData(): void {
    this.dashboardService.getDashboardCounts().subscribe(data => {
      this.dashboardData = data;
    });

    this.dashboardService.getActiveOrganizations().subscribe(data => {
      this.activeOrganizations = data;
    });

    // Initial chart load
    this.fetchChartData();
  }

  fetchChartData(): void {
    this.dashboardService.getChartData(this.selectedChartType).subscribe(chartData => {
      if (this.activityChart) {
        this.activityChart.data.labels = chartData.labels;
        this.activityChart.data.datasets[0].data = chartData.data;
        this.activityChart.data.datasets[0].label = `Number of (${this.selectedChartType})`;
        this.activityChart.update();
      }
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
        labels: [], // Initially empty, will be filled by fetchChartData
        datasets: [{
          label: 'Loading...',
          data: [], // Initially empty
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
