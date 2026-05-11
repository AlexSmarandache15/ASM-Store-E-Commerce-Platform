import { Component, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss'
})
/**
 * @author alex_smarandache
 */
export class CheckoutComponent {
  address = signal('');
  city = signal('');
  country = signal('');
  zipCode = signal('');
  loading = signal(false);
  error = signal('');

  constructor(
    public cartService: CartService,
    private orderService: OrderService,
    private authService: AuthService,
    private router: Router
  ) {}

  get isLoggedIn(): boolean { return this.authService.isLoggedIn; }

  placeOrder(): void {
    if (!this.address() || !this.city() || !this.country() || !this.zipCode()) {
      this.error.set('All fields are required.');
      return;
    }
    if (!this.authService.userId) {
      this.error.set('You must be logged in to place an order.');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    const request = {
      userId: this.authService.userId!,
      shippingAddress: this.address(),
      city: this.city(),
      country: this.country(),
      zipCode: this.zipCode(),
      items: this.cartService.items().map(i => ({
        productId: i.product.id,
        quantity: i.quantity
      }))
    };

    this.orderService.checkout(request).subscribe({
      next: (order) => {
        this.cartService.clearCart();
        this.router.navigate(['/order-confirmation'], {
          state: { order }
        });
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Failed to place order. Please try again.');
        this.loading.set(false);
      }
    });
  }
}
