import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Navbar } from './components/navbar/navbar';
import { ThemeService } from './services/theme';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Navbar],
  template: `
    <app-navbar />
    <main>
      <router-outlet />
    </main>
  `,
  styles: [`
    main { min-height: calc(100vh - 64px); background: var(--bg-base); }
  `]
})
/**
 * @author alex_smarandache
 */
export class App {
  // Inject ThemeService to ensure it initialises and sets data-theme on startup
  constructor(private _theme: ThemeService) {}
  title = 'ASM Store';
}
