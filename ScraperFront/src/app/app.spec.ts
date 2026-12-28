import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
    fixture.detectChanges();
    TestBed.inject(HttpTestingController).expectOne('/api/games?page=1&pageSize=100').flush({ total: 0, items: [] });
  });

  it('should render title', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    TestBed.inject(HttpTestingController).expectOne('/api/games?page=1&pageSize=100').flush({ total: 0, items: [] });
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Game listings');
  });

  it('should populate totals and genre count after a successful response', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/games?page=1&pageSize=100')
      .flush({
        total: 3,
        items: [
          { sourceId: 1, title: 'One', genres: ['Action', 'Racing'], description: 'A', price: 10, sourceUrl: '/1', scrapedAt: '2026-01-01T00:00:00Z' },
          { sourceId: 2, title: 'Two', genres: ['Action'], description: 'B', price: 20, sourceUrl: '/2', scrapedAt: '2026-01-02T00:00:00Z' },
          { sourceId: 3, title: 'Three', genres: ['Puzzle'], description: 'C', price: 30, sourceUrl: '/3', scrapedAt: '2026-01-03T00:00:00Z' }
        ]
      });
    await fixture.whenStable();

    const component = fixture.componentInstance as unknown as {
      listings: () => unknown[];
      totalListings: () => number;
      genreCount: () => number;
    };
    expect(component.totalListings()).toBe(3);
    expect(component.listings().length).toBe(3);
    expect(component.genreCount()).toBe(3);
    expect(fixture.nativeElement.querySelector('.grid-frame')).toBeTruthy();
  });

  it('should show an accessible error state and allow retry', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/games?page=1&pageSize=100')
      .flush('API unavailable', { status: 503, statusText: 'Unavailable' });

    fixture.detectChanges();
    const alert = fixture.nativeElement.querySelector('[role="alert"]') as HTMLElement;
    expect(alert.textContent).toContain('Could not reach ScraperApi');

    alert.querySelector('button')?.click();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/games?page=1&pageSize=100')
      .flush({ total: 0, items: [] });
  });

  it('should refresh listings when the refresh button is clicked', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/games?page=1&pageSize=100')
      .flush({ total: 0, items: [] });
    fixture.detectChanges();

    fixture.nativeElement.querySelector('.refresh-button')?.click();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/games?page=1&pageSize=100')
      .flush({ total: 1, items: [{
        sourceId: 1,
        title: 'One',
        genres: ['Action'],
        description: 'A',
        price: 10,
        sourceUrl: '/1',
        scrapedAt: '2026-01-01T00:00:00Z'
      }] });
  });
});
