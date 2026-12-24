import { bootstrapApplication } from '@angular/platform-browser';
import { Component, OnInit, inject } from '@angular/core';
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';

interface Category {
  id: string;
  name: string;
  slug: string;
  description: string;
  icon: string;
}
interface Offer {
  id: string;
  title: string;
  description: string;
  merchantName: string;
  categoryName: string;
  price: number;
  originalPrice: number;
  discountPercent: number;
  imageUrl: string;
  isFeatured: boolean;
}
declare global {
  var DEALORA_API_URL: string | undefined;
}

const demoCategories: Category[] = [
  { id: '1', name: 'Food & Dining', slug: 'food-dining', description: 'Restaurants, cafes and delicious experiences', icon: 'utensils' },
  { id: '2', name: 'Beauty & Wellness', slug: 'beauty-wellness', description: 'Recharge, relax and feel your best', icon: 'sparkles' },
  { id: '3', name: 'Shopping', slug: 'shopping', description: 'Everyday finds and special savings', icon: 'shopping-bag' },
  { id: '4', name: 'Experiences', slug: 'experiences', description: 'Make memories with something new', icon: 'ticket' }
];
const demoOffers: Offer[] = [
  { id: '1', title: 'A delicious meal for two', description: 'Enjoy a curated dining experience with a special menu for two.', merchantName: 'The Urban Table', categoryName: 'Food & Dining', price: 799, originalPrice: 1200, discountPercent: 33, imageUrl: 'https://images.unsplash.com/photo-1414235077428-338989a2e8c0?w=900', isFeatured: true },
  { id: '2', title: 'Coffee & dessert combo', description: 'Your favourite coffee paired with a freshly prepared dessert.', merchantName: 'Brew & Bean', categoryName: 'Food & Dining', price: 249, originalPrice: 399, discountPercent: 38, imageUrl: 'https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=900', isFeatured: false },
  { id: '3', title: 'Relaxing spa escape', description: 'Unwind with a rejuvenating wellness session.', merchantName: 'Serenity Studio', categoryName: 'Beauty & Wellness', price: 999, originalPrice: 1600, discountPercent: 38, imageUrl: 'https://images.unsplash.com/photo-1540555700478-4be289fbecef?w=900', isFeatured: true },
  { id: '4', title: 'A little something special', description: 'Discover a new-season collection with an exclusive saving.', merchantName: 'The Edit Store', categoryName: 'Shopping', price: 599, originalPrice: 899, discountPercent: 33, imageUrl: 'https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=900', isFeatured: false },
  { id: '5', title: 'A weekend to remember', description: 'Try a new local experience and make the weekend count.', merchantName: 'Weekend Collective', categoryName: 'Experiences', price: 499, originalPrice: 750, discountPercent: 33, imageUrl: 'https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?w=900', isFeatured: false }
];

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  template: `
<header class="topbar"><a class="brand" href="#"><span class="brand-mark">D</span> dealora</a><nav><a href="#categories">Categories</a><a href="#offers">Explore deals</a></nav><a class="signin" href="#signin">Sign in</a></header>
<main><section class="hero"><div class="hero-copy"><span class="eyebrow">GOOD DEALS. GREAT DAYS.</span><h1>Little moments.<br><em>Better deals.</em></h1><p>Discover handpicked offers from places you'll love. More experiences, less spending.</p><a class="primary" href="#offers">Explore offers <span>→</span></a><div class="trust">✦ Curated local experiences <span>·</span> Fresh deals, every day</div></div><div class="hero-art"><div class="sun"></div><div class="hero-card"><span>DEAL OF THE DAY</span><strong>Make today<br>more delicious.</strong><small>Save up to 40%</small><b>✦</b></div><div class="floating f1">✦ Great finds</div><div class="floating f2">Up to 40% off</div></div></section>
<section id="categories" class="section"><div class="section-head"><div><span class="eyebrow">BROWSE YOUR WAY</span><h2>What are you in the mood for?</h2></div></div><div class="categories"><a *ngFor="let c of categories" href="#offers" class="category"><span class="cat-icon">{{icon(c.icon)}}</span><strong>{{c.name}}</strong><small>{{c.description}}</small></a></div></section>
<section id="offers" class="section offers-section"><div class="section-head"><div><span class="eyebrow">HANDPICKED FOR YOU</span><h2>Today's irresistible offers</h2></div><span class="muted">Fresh finds. Lovely prices.</span></div><div class="offer-grid"><article *ngFor="let o of offers" class="offer"><div class="offer-image" [style.backgroundImage]="'url('+o.imageUrl+')'"><span class="discount">{{o.discountPercent}}% OFF</span><span *ngIf="o.isFeatured" class="featured">✦ FEATURED</span></div><div class="offer-body"><small>{{o.merchantName}} · {{o.categoryName}}</small><h3>{{o.title}}</h3><p>{{o.description}}</p><div class="price"><strong>₹{{o.price}}</strong><del>₹{{o.originalPrice}}</del><span>Save ₹{{o.originalPrice-o.price}}</span></div></div></article></div><p *ngIf="loading" class="muted">Finding lovely deals for you…</p><p *ngIf="!loading && offers.length===0" class="muted">New offers are on their way. Please check back soon.</p></section></main>
<footer><a class="brand" href="#">✦ dealora</a><span>Discover Deals. Unlock Experiences.</span><small>© 2026 Dealora</small></footer>`
})
class AppComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = globalThis.DEALORA_API_URL?.trim();
  categories: Category[] = [];
  offers: Offer[] = [];
  loading = true;

  ngOnInit(): void {
    if (!this.apiUrl) {
      this.useDemoData();
      return;
    }
    this.http.get<Category[]>(`${this.apiUrl}/api/v1/categories`).subscribe({
      next: data => this.categories = data,
      error: () => this.categories = demoCategories
    });
    this.http.get<Offer[]>(`${this.apiUrl}/api/v1/offers`).subscribe({
      next: data => { this.offers = data; this.loading = false; },
      error: () => { this.offers = demoOffers; this.loading = false; }
    });
  }

  icon(value: string): string {
    return ({ utensils: '🍽️', sparkles: '✨', 'shopping-bag': '🛍️', ticket: '🎟️' } as Record<string, string>)[value] || '✦';
  }

  private useDemoData(): void {
    this.categories = demoCategories;
    this.offers = demoOffers;
    this.loading = false;
  }
}

bootstrapApplication(AppComponent, { providers: [provideHttpClient()] }).catch(console.error);
