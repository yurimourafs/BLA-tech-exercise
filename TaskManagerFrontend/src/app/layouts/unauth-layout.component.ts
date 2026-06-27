import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'unauth-layout',
  standalone: true,
  imports: [RouterOutlet, ButtonModule],
  template: `
    <div class="app-shell">
      <div class="container">
        <router-outlet></router-outlet>
      </div>
    </div>
  `
})
export class UnauthLayoutComponent { }