import { Component, computed, inject } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Menubar } from 'primeng/menubar';
import { Button } from 'primeng/button';
import { ConfirmationService, MenuItem, MessageService } from 'primeng/api';

import { UserSessionStore } from '../core/stores/user-session.store';

@Component({
  selector: 'auth-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    Menubar,
    Button,
  ],
  template: `
    <!-- PrimeNG Navigation Navbar -->
    <p-menubar [model]="menuItems">
      <ng-template #start>
        <div style="font-weight:600; font-size:1.1rem;">Task Manager</div>
      </ng-template>
      <ng-template #end>
        <div style="display:flex; gap:12px; align-items:center;">
          @if (userName()) {
            <span>{{ userName() }}</span>
          }
          <!-- Native PrimeNG Button component with action handler binding -->
          <p-button 
            type="button" 
            label="Logout" 
            icon="pi pi-sign-out" 
            (click)="logout()"
          ></p-button>
        </div>
      </ng-template>
    </p-menubar>

    <!-- Main dynamic section route outlet wrapper -->
    <div class="container" style="padding: 20px;">
      <router-outlet></router-outlet>
    </div>
  `
})
export class AuthLayoutComponent {
  private readonly store = inject(UserSessionStore);
  private readonly router = inject(Router);
  private readonly message = inject(MessageService);
  private readonly confirm = inject(ConfirmationService);

  // Dynamic menu navigation metadata configuration
  public readonly menuItems: MenuItem[] = [
    { label: 'Home', icon: 'pi pi-home', command: () => this.router.navigate(['/app']) },
    { label: 'Tasks', icon: 'pi pi-list', command: () => this.router.navigate(['/app/tasks']) },
    { label: 'Users', icon: 'pi pi-users', command: () => this.router.navigate(['/app/users']) }
  ];

  // Reactive computed tracking username from global identity context state
  public readonly userName = computed(() => this.store.user()?.name ?? '');

  /**
   * Triggers an explicit platform security boundary confirmation dialog box
   * before terminating the active token session and redirecting.
   */
  public logout(): void {
    this.confirm.confirm({
      message: 'Are you sure you want to sign out?',
      header: 'Confirmation',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        // Clear global context storage memory
        this.store.logout();

        // Notify user via single unified global toast listener
        this.message.add({
          severity: 'info',
          summary: 'Signed out',
          detail: 'You have been successfully logged out.'
        });

        // Direct route redirect back to secure landing page boundary
        this.router.navigate(['/login']);
      }
    });
  }
}
