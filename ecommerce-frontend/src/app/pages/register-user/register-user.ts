import { Component, computed, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-register-user',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register-user.html',
  styleUrl: './register-user.scss'
})
/**
 * @author alex_smarandache
 */
export class RegisterUserComponent {
  name = signal('');
  email = signal('');
  password = signal('');
  loading = signal(false);
  error = signal('');

  isFormValid = computed(() => {
    const nameValid = this.name().trim().length > 0;
    const emailValid = this.email().trim().length > 0 && this.email().includes('@') && this.email().includes('.');
    const passwordValid = this.password().length >= 6;
    return nameValid && emailValid && passwordValid;
  });

  constructor(private authService: AuthService, private router: Router) {}

  register(): void {
    if (!this.name() || !this.email() || !this.password()) {
      this.error.set('All fields are required.');
      return;
    }
    if (this.password().length < 6) {
      this.error.set('Password must be at least 6 characters.');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.authService.register(this.name(), this.email(), this.password()).subscribe({
      next: (resp) => {
        this.authService.saveSession(resp);
        this.router.navigate(['/products']);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Registration failed.');
        this.loading.set(false);
      }
    });
  }
}
