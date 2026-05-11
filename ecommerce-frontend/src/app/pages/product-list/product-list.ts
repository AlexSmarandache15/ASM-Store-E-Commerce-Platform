import { Component, OnInit, signal } from '@angular/core';
import { ProductService } from '../../services/product';
import { CartService } from '../../services/cart';
import { Product } from '../../models/models';
import { CommonModule } from '@angular/common';

/**
 * ProductListComponent handles the display and filtering of the product catalog.
 * @author alex_smarandache
 */
@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss'
})
/**
 * @author alex_smarandache
 */
export class ProductListComponent implements OnInit {
  products = signal<Product[]>([]);
  loading = signal(true);
  error = signal('');
  addedId = signal<number | null>(null);
  selectedCategory = signal('All');
  sortDirection = signal<'asc' | 'desc' | null>(null);

  categories = signal<string[]>(['All']);

  constructor(
    private productService: ProductService,
    public cartService: CartService
  ) {}

  ngOnInit(): void {
    this.productService.getAll().subscribe({
      next: (products) => {
        this.products.set(products);
        const cats = ['All', ...new Set(products.map(p => p.category))];
        this.categories.set(cats);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load products. Make sure the API is running.');
        this.loading.set(false);
      }
    });
  }

  get filteredProducts(): Product[] {
    const cat = this.selectedCategory();
    let filtered = cat === 'All'
      ? this.products()
      : this.products().filter(p => p.category === cat);

    const sortDir = this.sortDirection();
    if (sortDir === 'asc') {
      filtered = [...filtered].sort((a, b) => a.price - b.price);
    } else if (sortDir === 'desc') {
      filtered = [...filtered].sort((a, b) => b.price - a.price);
    }

    return filtered;
  }

  onSortChange(event: Event): void {
    const val = (event.target as HTMLSelectElement).value;
    if (val === 'asc' || val === 'desc') {
      this.sortDirection.set(val);
    } else {
      this.sortDirection.set(null);
    }
  }

  addToCart(product: Product): void {
    this.cartService.addToCart(product);
    this.addedId.set(product.id);
    setTimeout(() => this.addedId.set(null), 1200);
  }

  setCategory(cat: string): void {
    this.selectedCategory.set(cat);
  }

  trackById(index: number, product: Product): number {
    return product.id;
  }
}
