import { Component, OnInit, inject, signal } from '@angular/core';

// Modern standalone PrimeNG components (V21+)
import { TableModule } from 'primeng/table';
import { Paginator, PaginatorState } from 'primeng/paginator';

import { UserService } from '../../core/services/user.service';
import type { GetUsersResponseDto, UserDto } from '../../shared/models/user.models';

@Component({
  selector: 'users-list',
  standalone: true,
  imports: [
    TableModule,
    Paginator,
  ],
  template: `
    <div class="data-view-container">
      
      <!-- Shared Header Configuration Section for Listings -->
      <header class="data-view-header">
        <div class="page-title-box">
          <i class="pi pi-users"></i>
          <h2>Registered Users</h2>
        </div>
      </header>

      <!-- 🚀 SYSTEM SURFACE CARD: Holds everything in place, no layout shifts! -->
      <div class="data-list-card">
        
        <!-- 🚀 THE PERFECT FIX: Integrated [loading] property mapped to your Angular Signal -->
        <p-table 
          [value]="users()" 
          [rowHover]="true"
          [loading]="isLoading()"
          loadingIcon="pi pi-spin pi-spinner"
          [tableStyleClass]="'p-datatable-striped'"
        >
          <ng-template pTemplate="header">
            <tr>
              <th style="width: 40%">Name</th>
              <th style="width: 60%">Email Address</th>
            </tr>
          </ng-template>
          
          <ng-template pTemplate="body" let-user>
            <tr>
              <td><span class="font-semibold">{{ user.name }}</span></td>
              <td><span class="text-secondary">{{ user.email }}</span></td>
            </tr>
          </ng-template>

          <ng-template pTemplate="emptymessage">
            <tr>
              <td colspan="2" class="text-center" style="padding: 2rem;">
                <p style="margin: 0; color: var(--text-color-secondary);">No registered users found.</p>
              </td>
            </tr>
          </ng-template>
        </p-table>

        <!-- 🚀 PROPER DATA-BINDING: Linked [first] to your signal, ensuring sync during state changes -->
        <p-paginator 
          [first]="first()"
          [rows]="pageSize()" 
          [totalRecords]="totalRecords()" 
          (onPageChange)="onPageChange($event)"
          [showCurrentPageReport]="true"
          currentPageReportTemplate="Showing {first} to {last} of {totalRecords} users"
        ></p-paginator>
        
      </div>
    </div>
  `
})
export class UsersListComponent implements OnInit {
  private readonly userService = inject(UserService);

  // Refactored internal state variables to modern Angular 21 Signals
  public readonly users = signal<UserDto[]>([]);
  public readonly isLoading = signal<boolean>(false);
  public readonly first = signal<number>(0);
  public readonly pageNumber = signal<number>(1);
  public readonly pageSize = signal<number>(10);
  public readonly totalRecords = signal<number>(0);

  /**
   * Component structural initialization lifecycle hook.
   */
  public ngOnInit(): void {
    this.loadUsers();
  }

  /**
   * Orchestrates the outbound asynchronous operations pipeline targeting the backend User API context.
   */
  public loadUsers(): void {
    this.isLoading.set(true);

    this.userService.list(this.pageNumber(), this.pageSize()).subscribe({
      next: (res: GetUsersResponseDto) => {
        this.users.set(res.users);
        this.totalRecords.set(res.totalCount);
      },
      error: () => {
        this.isLoading.set(false);
      },
      complete: () => {
        this.isLoading.set(false);
      }
    });
  }

  /**
   * Event handler mapping interface responding to metadata page indexing mutation events.
   * @param event The dynamic layout page alteration event context payloads.
   */
  public onPageChange(event: PaginatorState): void {
    this.first.set(event.first!);
    this.pageSize.set(event.rows!);
    this.pageNumber.set(event.page! + 1);

    this.loadUsers();
  }
}
