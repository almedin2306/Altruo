import { Component, HostListener, OnInit, OnDestroy } from '@angular/core';

@Component({
  selector: 'app-main-landing-page',
  standalone: false,
  templateUrl: './main-landing-page.component.html',
  styleUrls: ['./main-landing-page.component.css']
})
export class MainLandingPageComponent implements OnInit, OnDestroy {
  isScrolled = false;
  currentSlide = 0;
  carouselOffset = 0;
  slideWidth = 360; // width + gap
  autoPlayInterval: any;

  carouselSlides = [
    {
      title: 'Beach Cleanup Day',
      description: '200 volunteers cleaned 3 km of coastline',
      tag: 'Environment',
      icon: '🏖️',
      gradient: 'linear-gradient(135deg, #0ea5e9, #06b6d4)'
    },
    {
      title: 'Food Drive 2024',
      description: 'Collected 5,000 meals for families in need',
      tag: 'Community',
      icon: '🍲',
      gradient: 'linear-gradient(135deg, #f97828, #fb923c)'
    },
    {
      title: 'Tree Planting Initiative',
      description: 'Planted 1,000 trees across the city parks',
      tag: 'Environment',
      icon: '🌳',
      gradient: 'linear-gradient(135deg, #16a34a, #4ade80)'
    },
    {
      title: 'Youth Mentorship Program',
      description: '50 mentors matched with students',
      tag: 'Education',
      icon: '📚',
      gradient: 'linear-gradient(135deg, #8b5cf6, #a78bfa)'
    },
    {
      title: 'Senior Care Weekend',
      description: 'Brought joy to 300 elderly residents',
      tag: 'Healthcare',
      icon: '❤️',
      gradient: 'linear-gradient(135deg, #ec4899, #f472b6)'
    },
    {
      title: 'Community Run 5K',
      description: 'Raised $15,000 for local shelters',
      tag: 'Fundraising',
      icon: '🏃',
      gradient: 'linear-gradient(135deg, #eab308, #facc15)'
    }
  ];

  steps = [
    {
      icon: '📝',
      title: 'Create Account',
      description: 'Sign up in under 2 minutes as a volunteer or organization.'
    },
    {
      icon: '🔍',
      title: 'Find Events',
      description: 'Browse events by location, category, or date.'
    },
    {
      icon: '🤝',
      title: 'Participate',
      description: 'Join events, contribute your time, and make an impact.'
    },
    {
      icon: '📊',
      title: 'Track Impact',
      description: 'Monitor your hours, achievements, and community contributions.'
    }
  ];

  @HostListener('window:scroll')
  onWindowScroll() {
    this.isScrolled = window.scrollY > 50;
  }

  @HostListener('window:resize')
  onResize() {
    this.calculateSlideWidth();
    this.updateOffset();
  }

  ngOnInit(): void {
    this.calculateSlideWidth();
    this.startAutoPlay();
  }

  ngOnDestroy(): void {
    this.stopAutoPlay();
  }

  calculateSlideWidth(): void {
    if (window.innerWidth < 640) {
      this.slideWidth = window.innerWidth - 48; // account for padding
    } else {
      this.slideWidth = 360;
    }
  }

  startAutoPlay(): void {
    this.autoPlayInterval = setInterval(() => {
      this.nextSlide();
    }, 4000);
  }

  stopAutoPlay(): void {
    if (this.autoPlayInterval) {
      clearInterval(this.autoPlayInterval);
    }
  }

  nextSlide(): void {
    this.currentSlide = (this.currentSlide + 1) % this.carouselSlides.length;
    this.updateOffset();
  }

  prevSlide(): void {
    this.currentSlide = (this.currentSlide - 1 + this.carouselSlides.length) % this.carouselSlides.length;
    this.updateOffset();
  }

  goToSlide(index: number): void {
    this.currentSlide = index;
    this.updateOffset();
    this.stopAutoPlay();
    this.startAutoPlay();
  }

  private updateOffset(): void {
    this.carouselOffset = -(this.currentSlide * (this.slideWidth + 20)); // 20 = gap
  }

  scrollTo(id: string): void {
    const element = document.getElementById(id);
    if (element) {
      element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }
}
