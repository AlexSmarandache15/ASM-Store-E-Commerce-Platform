import { Injectable, signal, effect } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
/**
 * @author alex_smarandache
 */
export class ThemeService {
  private _theme = signal<Theme>(
    (localStorage.getItem('shopzone-theme') as Theme) ?? 'light'
  );

  readonly theme = this._theme.asReadonly();
  readonly isDark = () => this._theme() === 'dark';

  constructor() {
    effect(() => {
      const t = this._theme();
      document.documentElement.setAttribute('data-theme', t);
      localStorage.setItem('shopzone-theme', t);
    });
    // Apply immediately on init
    document.documentElement.setAttribute('data-theme', this._theme());
  }

  toggle(): void {
    this._theme.set(this._theme() === 'light' ? 'dark' : 'light');
  }
}
