import { Component } from '@angular/core';
import { HeroComponent } from '../../shared/ui/hero.component';

@Component({
  selector: 'home-page',
  standalone: true,
  imports: [HeroComponent],
  template: `<app-hero title="Task Manager" subtitle="Clean architecture demo with Angular + .NET 9"></app-hero>`
})
export class HomeComponent {}