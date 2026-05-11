import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { CartService } from '../../services/cart';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.scss'
})
/**
 * @author alex_smarandache
 */
export class CartComponent {
  constructor(public cartService: CartService) {}

  updateQuantity(productId: number, event: Event): void {
    const val = +(event.target as HTMLInputElement).value;
    this.cartService.updateQuantity(productId, val);
  }
}
