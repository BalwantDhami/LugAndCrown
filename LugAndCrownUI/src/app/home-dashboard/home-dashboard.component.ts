import { Component, OnDestroy, signal } from '@angular/core';

interface DashboardSlide {
  image: string;
  alt: string;
  eyebrow: string;
  title: string;
  description: string;
}

@Component({
  selector: 'app-home-dashboard',
  standalone: true,
  templateUrl: './home-dashboard.component.html',
  styleUrl: './home-dashboard.component.css'
})
export class HomeDashboardComponent implements OnDestroy {
  protected readonly currentDate = new Intl.DateTimeFormat('en-US', {
    weekday: 'long',
    month: 'long',
    day: 'numeric',
    year: 'numeric'
  }).format(new Date());

  protected readonly slides: DashboardSlide[] = [
    {
      image: 'gallary/lug&crown_1.jpg',
      alt: 'Luxury watch on a coral background',
      eyebrow: 'Exceptional timepieces',
      title: 'Crafted for those who value every moment',
      description: 'Discover refined watches selected for their precision, character and timeless design.'
    },
    {
      image: 'gallary/lug&crown_2.jpg',
      alt: 'Tudor luxury watch',
      eyebrow: 'The Tudor collection',
      title: 'Born to dare',
      description: 'Explore a collection where technical mastery meets unmistakable style.'
    },
    {
      image: 'gallary/lug&crown_3.jpg',
      alt: 'Collection of luxury watches',
      eyebrow: 'The signature collection',
      title: 'A watch for every story',
      description: 'Find an expression of your own style among our handpicked luxury watches.'
    },
    {
      image: 'gallary/lug&crown_4.jpeg',
      alt: 'Luxury watches on a red background',
      eyebrow: 'New arrivals',
      title: 'Modern design, enduring appeal',
      description: 'Experience contemporary watchmaking with a presence that lasts.'
    },
    {
      image: 'gallary/lug&crown_5.jpg',
      alt: 'Luxury watch with a blue dial',
      eyebrow: 'Precision in every detail',
      title: 'Time, elevated',
      description: 'Beautifully engineered watches that make every occasion memorable.'
    },
    {
      image: 'gallary/lug&crown_6.jpg',
      alt: 'Luxury watch collection',
      eyebrow: 'Curated for connoisseurs',
      title: 'Icons of watchmaking',
      description: 'Discover celebrated models with a legacy of innovation and distinction.'
    },
    {
      image: 'gallary/lug&crown_7.jpg',
      alt: 'Luxury watch in a premium setting',
      eyebrow: 'Lug & Crown',
      title: 'Wear your moment',
      description: 'Choose a timepiece that reflects your journey and your point of view.'
    }
  ];

  protected readonly currentSlide = signal(0);
  private readonly sliderInterval = setInterval(() => this.showNextSlide(), 3000);

  ngOnDestroy(): void {
    clearInterval(this.sliderInterval);
  }

  protected showNextSlide(): void {
    this.currentSlide.update((index) => (index + 1) % this.slides.length);
  }

  protected showSlide(index: number): void {
    this.currentSlide.set(index);
  }
}
