import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-hero',
  standalone: true,
  template: `
    <div style="text-align:center; padding:28px 12px;">
      <h1 style="margin:0; font-size:2.4rem;">{{ title }}</h1>
      <p style="color:var(--muted); margin-top:8px;">{{ subtitle }}</p>
    </div>
  `
})
export class HeroComponent {
  @Input() title = 'Task Manager';
  @Input() subtitle = 'Organize your tasks, stay focused.';
}