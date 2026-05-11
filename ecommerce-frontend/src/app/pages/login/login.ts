import { Component, computed, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
/**
 * @author alex_smarandache
 */
export class LoginComponent {
  email = signal('');
  password = signal('');
  loading = signal(false);
  error = signal('');

  isFormValid = computed(() => {
    const emailValid = this.email().trim().length > 0 && this.email().includes('@') && this.email().includes('.');
    const passwordValid = this.password().length > 0;
    return emailValid && passwordValid;
  });

  constructor(private authService: AuthService, private router: Router) {}

  login(): void {
    if (!this.email() || !this.password()) {
      this.error.set('Email and password are required.');
      return;
    }
    this.loading.set(true);
    this.error.set('');

    this.authService.login(this.email(), this.password()).subscribe({
      next: (resp) => {
        this.authService.saveSession(resp);
        this.router.navigate(['/products']);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Invalid credentials.');
        this.loading.set(false);
      }
    });
  }
}
