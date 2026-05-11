import { Component, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-confirmation.html',
  styleUrl: './order-confirmation.scss'
})
/**
 * @author alex_smarandache
 */
export class OrderConfirmationComponent implements OnInit {
  order = signal<any>(null);

  constructor(private router: Router) {}

  ngOnInit(): void {
    const nav = this.router.getCurrentNavigation();
    const state = nav?.extras?.state as { order: any };
    if (state?.order) {
      this.order.set(state.order);
    } else {
      // Try history state (page reload)
      const histState = history.state as { order: any };
      if (histState?.order) {
        this.order.set(histState.order);
      }
    }
  }
}
