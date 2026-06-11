import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css'
})
export class CartComponent {
  private readonly cartService = inject(CartService);

  readonly cart = this.cartService.items;
  readonly total = this.cartService.total;
  readonly successMessage = signal('');

  updateQuantity(productId: string, quantity: string): void {
    this.cartService.updateQuantity(productId, Number(quantity));
  }

  remove(productId: string): void {
    this.cartService.remove(productId);
  }

  checkout(): void {
    if (!this.cart().length) {
      return;
    }

    this.cartService.clear();
    this.successMessage.set('Thank you for your order!');
  }
}