import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { HomeDashboardComponent } from './home-dashboard.component';

describe('HomeDashboardComponent', () => {
  beforeEach(async () => {
    vi.useFakeTimers();
    await TestBed.configureTestingModule({
      imports: [HomeDashboardComponent]
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('creates the dashboard', () => {
    const fixture = TestBed.createComponent(HomeDashboardComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('changes the featured slide every three seconds', () => {
    const fixture = TestBed.createComponent(HomeDashboardComponent);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.hero__slide--active img').src).toContain('lug&crown_1.jpg');

    vi.advanceTimersByTime(3000);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.hero__slide--active img').src).toContain('lug&crown_2.jpg');
  });

  it('allows a slide to be selected by its dot', () => {
    const fixture = TestBed.createComponent(HomeDashboardComponent);
    fixture.detectChanges();

    const dots = fixture.nativeElement.querySelectorAll('.hero__dots button') as NodeListOf<HTMLButtonElement>;
    dots[3].click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.hero__slide--active img').src).toContain('lug&crown_4.jpeg');
  });

  it('renders the supplied logo, phone numbers, date, and action icons', () => {
    const fixture = TestBed.createComponent(HomeDashboardComponent);
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;

    expect(decodeURIComponent(element.querySelector('.brand__logo')?.getAttribute('src') ?? '')).toContain(
      'Lug&Crown Luxury Watch Logo.png'
    );
    expect(element.querySelectorAll('.phone-list a')).toHaveLength(3);
    expect(element.querySelector('.topbar__date')?.textContent).toBeTruthy();
    expect(element.querySelectorAll('.topbar__actions svg')).toHaveLength(3);
  });

  it('renders only the four requested navigation links', () => {
    const fixture = TestBed.createComponent(HomeDashboardComponent);
    fixture.detectChanges();
    const links = Array.from(
      fixture.nativeElement.querySelectorAll('.navigation__inner a') as NodeListOf<HTMLAnchorElement>
    );

    expect(links.map((link) => link.textContent?.trim())).toEqual([
      'Shop by Brand',
      "Men's Watch",
      "Women's Watch",
      'Gifting'
    ]);
  });
});
