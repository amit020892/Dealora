import { bootstrapApplication } from '@angular/platform-browser';
import { Component, OnInit, inject } from '@angular/core';
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
interface Category { id:string; name:string; slug:string; description:string; icon:string; }
interface Offer { id:string; title:string; description:string; merchantName:string; categoryName:string; price:number; originalPrice:number; discountPercent:number; imageUrl:string; isFeatured:boolean; }
declare global { var DEALORA_API_URL: string | undefined; }
@Component({selector:'app-root',standalone:true,imports:[CommonModule],template:`
<header class="topbar"><a class="brand" href="#"><span class="brand-mark">D</span> dealora</a><nav><a href="#categories">Categories</a><a href="#offers">Explore deals</a></nav><a class="signin" href="#signin">Sign in</a></header>
<main><section class="hero"><div class="hero-copy"><span class="eyebrow">GOOD DEALS. GREAT DAYS.</span><h1>Little moments.<br><em>Better deals.</em></h1><p>Discover handpicked offers from places you'll love. More experiences, less spending.</p><a class="primary" href="#offers">Explore offers <span>→</span></a><div class="trust">✦ Curated local experiences <span>·</span> Fresh deals, every day</div></div><div class="hero-art"><div class="sun"></div><div class="hero-card"><span>DEAL OF THE DAY</span><strong>Make today<br>more delicious.</strong><small>Save up to 40%</small><b>✦</b></div><div class="floating f1">✦ Great finds</div><div class="floating f2">Up to 40% off</div></div></section>
<section id="categories" class="section"><div class="section-head"><div><span class="eyebrow">BROWSE YOUR WAY</span><h2>What are you in the mood for?</h2></div></div><div class="categories"><a *ngFor="let c of categories" href="#offers" class="category"><span class="cat-icon">{{icon(c.icon)}}</span><strong>{{c.name}}</strong><small>{{c.description}}</small></a></div></section>
<section id="offers" class="section offers-section"><div class="section-head"><div><span class="eyebrow">HANDPICKED FOR YOU</span><h2>Today's irresistible offers</h2></div><span class="muted">Fresh finds. Lovely prices.</span></div><div class="offer-grid"><article *ngFor="let o of offers" class="offer"><div class="offer-image" [style.backgroundImage]="'url('+o.imageUrl+')'"><span class="discount">{{o.discountPercent}}% OFF</span><span *ngIf="o.isFeatured" class="featured">✦ FEATURED</span></div><div class="offer-body"><small>{{o.merchantName}} · {{o.categoryName}}</small><h3>{{o.title}}</h3><p>{{o.description}}</p><div class="price"><strong>₹{{o.price}}</strong><del>₹{{o.originalPrice}}</del><span>Save ₹{{o.originalPrice-o.price}}</span></div></div></article></div><p *ngIf="loading" class="muted">Finding lovely deals for you…</p><p *ngIf="!loading && offers.length===0" class="muted">New offers are on their way. Please check back soon.</p></section></main>
<footer><a class="brand" href="#">✦ dealora</a><span>Discover Deals. Unlock Experiences.</span><small>© 2026 Dealora</small></footer>`})
class AppComponent implements OnInit {
 private http=inject(HttpClient); categories:Category[]=[]; offers:Offer[]=[]; loading=true;
 private api=globalThis.DEALORA_API_URL||'http://localhost:5000';
 ngOnInit(){this.http.get<Category[]>(this.api+'/api/v1/categories').subscribe({next:x=>this.categories=x,error:()=>this.categories=[]});this.http.get<Offer[]>(this.api+'/api/v1/offers').subscribe({next:x=>{this.offers=x;this.loading=false;},error:()=>this.loading=false});}
 icon(v:string){return ({utensils:'🍽️',sparkles:'✨','shopping-bag':'🛍️',ticket:'🎟️'} as Record<string,string>)[v]||'✦';}
}
bootstrapApplication(AppComponent,{providers:[provideHttpClient()]}).catch(console.error);
