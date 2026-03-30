import { Component, OnInit, OnDestroy, ViewChild, ElementRef, HostListener, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Chart, registerables } from 'chart.js';
import { ReportService } from '../../../_services/report.service';
import { OrganizerReport, OrganizerSummary, EventReportDetail, OrganizerMonthlyActivity } from '../../../_dto/ReportModels';
import html2canvas from 'html2canvas';
import jsPDF from 'jspdf';
import { NotificationService } from '../../../_services/notification.service';

Chart.register(...registerables);

@Component({
  selector: 'app-organizer-report',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './organizer-report.component.html',
  styleUrls: ['./organizer-report.component.css']
})
export class OrganizerReportComponent implements OnInit, OnDestroy {
  @ViewChild('activityChart') private chartRef!: ElementRef;
  @ViewChild('reportContent') private reportContent!: ElementRef;

  activityChart: Chart | undefined;
  summary: OrganizerSummary | null = null;
  eventsReport: EventReportDetail[] = [];
  monthlyActivity: OrganizerMonthlyActivity | null = null;
  isLoading = true;
  isGeneratingPdf = false;

  constructor(
    private reportService: ReportService,
    private cdr: ChangeDetectorRef,
    private notify: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadReport();
  }

  ngOnDestroy(): void {
    if (this.activityChart) {
      this.activityChart.destroy();
    }
  }

  @HostListener('document:keydown', ['$event'])
  handleKeyboardEvent(event: KeyboardEvent): void {
    if (event.ctrlKey && event.shiftKey && event.key === 'P') {
      event.preventDefault();
      event.stopPropagation();
      this.downloadPdf();
    }
  }

  loadReport(): void {
    this.reportService.getOrganizerReport().subscribe({
      next: (report: OrganizerReport) => {
        this.summary = report.summary;
        this.eventsReport = report.events;
        this.monthlyActivity = report.monthlyActivity;
        this.isLoading = false;
        this.cdr.detectChanges();
        setTimeout(() => this.createActivityChart(), 200);
      },
      error: (err) => {
        this.notify.error('Greška pri učitavanju izvještaja.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  createActivityChart(): void {
    if (!this.chartRef || !this.monthlyActivity) return;

    const ctx = this.chartRef.nativeElement.getContext('2d');
    this.activityChart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: this.monthlyActivity.labels,
        datasets: [
          {
            label: 'Događaji',
            data: this.monthlyActivity.eventCounts,
            backgroundColor: 'rgba(249, 120, 40, 0.75)',
            borderColor: '#f97828',
            borderWidth: 1,
            borderRadius: 6
          },
          {
            label: 'Volonteri',
            data: this.monthlyActivity.volunteerCounts,
            backgroundColor: 'rgba(59, 130, 246, 0.7)',
            borderColor: '#3b82f6',
            borderWidth: 1,
            borderRadius: 4
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        animation: { duration: 600 },
        plugins: { legend: { display: true, position: 'top' } },
        scales: {
          y: { beginAtZero: true, ticks: { stepSize: 1 } },
          x: { grid: { display: false } }
        }
      }
    });
  }

  async downloadPdf(): Promise<void> {
    if (this.isGeneratingPdf || !this.reportContent) return;
    this.isGeneratingPdf = true;
    this.cdr.detectChanges();

    try {
      // Swap chart canvas → img for html2canvas
      const chartCanvas = this.chartRef?.nativeElement as HTMLCanvasElement;
      let tempImg: HTMLImageElement | null = null;

      if (chartCanvas) {
        tempImg = document.createElement('img');
        tempImg.src = chartCanvas.toDataURL('image/png');
        tempImg.style.width = '100%';
        tempImg.style.height = '100%';
        tempImg.style.objectFit = 'contain';
        chartCanvas.style.display = 'none';
        chartCanvas.parentElement?.appendChild(tempImg);
      }

      await new Promise(r => setTimeout(r, 100));

      const el = this.reportContent.nativeElement;
      const canvas = await html2canvas(el, {
        scale: 1.5,
        useCORS: true,
        logging: false,
        backgroundColor: '#ffffff',
        width: el.scrollWidth,
        windowWidth: el.scrollWidth
      });

      if (chartCanvas && tempImg) {
        chartCanvas.style.display = '';
        tempImg.remove();
      }

      const imgData = canvas.toDataURL('image/jpeg', 0.7);
      const pdf = new jsPDF('p', 'mm', 'a4');
      const pdfW = pdf.internal.pageSize.getWidth();
      const pdfH = pdf.internal.pageSize.getHeight();
      const imgProps = pdf.getImageProperties(imgData);
      const scaledW = pdfW;
      const scaledH = (imgProps.height * pdfW) / imgProps.width;

      let heightLeft = scaledH;
      let pos = 0;

      pdf.addImage(imgData, 'JPEG', 0, pos, scaledW, scaledH);
      heightLeft -= pdfH;

      while (heightLeft > 0) {
        pos -= pdfH;
        pdf.addPage();
        pdf.addImage(imgData, 'JPEG', 0, pos, scaledW, scaledH);
        heightLeft -= pdfH;
      }

      pdf.save('organizacijski-izvjestaj.pdf');
    } catch (error) {
      this.notify.error('Greška pri generisanju PDF-a.');
    } finally {
      this.isGeneratingPdf = false;
      this.cdr.detectChanges();
    }
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
      case 'aktivno': return 'status-active';
      case 'completed':
      case 'završeno': return 'status-completed';
      case 'cancelled':
      case 'otkazano': return 'status-cancelled';
      case 'planirano': return 'status-planned';
      default: return '';
    }
  }
}
