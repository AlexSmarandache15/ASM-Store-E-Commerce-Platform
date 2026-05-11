import { TestBed } from '@angular/core/testing';
import { CartService } from './cart';
import { Product } from '../models/models';

const mockProduct: Product = {
  id: 1,
  name: 'Blue Top',
  description: 'A stylish blue top',
  price: 500,
  stock: 100,
  category: 'Women',
  imageUrl: ''
};

const mockProduct2: Product = {
  id: 2,
  name: 'Men Tshirt',
  description: 'A comfortable t-shirt',
  price: 400,
  stock: 80,
  category: 'Men',
  imageUrl: ''
};

describe('CartService', () => {
  let service: CartService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CartService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should start with an empty cart', () => {
    expect(service.items()).toEqual([]);
    expect(service.itemCount()).toBe(0);
    expect(service.total()).toBe(0);
  });

  it('should add a product to the cart', () => {
    service.addToCart(mockProduct);
    expect(service.items().length).toBe(1);
    expect(service.items()[0].quantity).toBe(1);
    expect(service.itemCount()).toBe(1);
  });

  it('should increment quantity when adding the same product twice', () => {
    service.addToCart(mockProduct);
    service.addToCart(mockProduct);
    expect(service.items().length).toBe(1);
    expect(service.items()[0].quantity).toBe(2);
    expect(service.itemCount()).toBe(2);
  });

  it('should calculate total correctly', () => {
    service.addToCart(mockProduct);   // 500 * 1
    service.addToCart(mockProduct2);  // 400 * 1
    expect(service.total()).toBe(900);
  });

  it('should remove a product from cart', () => {
    service.addToCart(mockProduct);
    service.addToCart(mockProduct2);
    service.removeFromCart(mockProduct.id);
    expect(service.items().length).toBe(1);
    expect(service.items()[0].product.id).toBe(2);
  });

  it('should update quantity', () => {
    service.addToCart(mockProduct);
    service.updateQuantity(mockProduct.id, 5);
    expect(service.items()[0].quantity).toBe(5);
    expect(service.itemCount()).toBe(5);
    expect(service.total()).toBe(2500);
  });

  it('should remove item when quantity set to 0', () => {
    service.addToCart(mockProduct);
    service.updateQuantity(mockProduct.id, 0);
    expect(service.items().length).toBe(0);
  });

  it('should clear the entire cart', () => {
    service.addToCart(mockProduct);
    service.addToCart(mockProduct2);
    service.clearCart();
    expect(service.items()).toEqual([]);
    expect(service.itemCount()).toBe(0);
    expect(service.total()).toBe(0);
  });
});
