import { provideRouter } from "@angular/router";
import { provideHttpClient } from "@angular/common/http";
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { By } from '@angular/platform-browser';
import { vi } from 'vitest';

import { ProductListComponent } from './product-list';
import { ProductService } from '../../services/product';
import { Product } from '../../models/models';

describe('ProductListComponent', () => {
  let component: ProductListComponent;
  let fixture: ComponentFixture<ProductListComponent>;
  let mockProductService: any;

  const MOCK_PRODUCTS: Product[] = [
    { id: 1, name: 'Expensive Shirt', description: 'Desc 1', price: 500, stock: 10, category: 'Shirts', imageUrl: '' },
    { id: 2, name: 'Cheap Socks', description: 'Desc 2', price: 50, stock: 5, category: 'Accessories', imageUrl: '' }
  ];

  beforeEach(async () => {
    mockProductService = {
      getAll: vi.fn().mockReturnValue(of(MOCK_PRODUCTS))
    };

    await TestBed.configureTestingModule({
      imports: [ProductListComponent],
      providers: [
        provideRouter([]), 
        provideHttpClient(),
        { provide: ProductService, useValue: mockProductService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges(); // triggers ngOnInit
  });

  it('should create and load products', () => {
    expect(component).toBeTruthy();
    expect(mockProductService.getAll).toHaveBeenCalled();
    expect(component.products().length).toBe(2);
    expect(component.loading()).toBe(false);
  });

  it('should filter products by category', () => {
    component.setCategory('Shirts');
    const filtered = component.filteredProducts;
    expect(filtered.length).toBe(1);
    expect(filtered[0].name).toBe('Expensive Shirt');
  });

  it('should sort products by price ascending', () => {
    component.sortDirection.set('asc');
    const filtered = component.filteredProducts;
    expect(filtered[0].name).toBe('Cheap Socks');
    expect(filtered[1].name).toBe('Expensive Shirt');
  });

  it('should add product to cart when button is clicked', () => {
    vi.spyOn(component.cartService, 'addToCart');
    const buttons = fixture.debugElement.queryAll(By.css('.add-btn'));
    buttons[0].nativeElement.click();
    
    expect(component.cartService.addToCart).toHaveBeenCalledWith(MOCK_PRODUCTS[0]);
    expect(component.addedId()).toBe(MOCK_PRODUCTS[0].id);
  });
});
