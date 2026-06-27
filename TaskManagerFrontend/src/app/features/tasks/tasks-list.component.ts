import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';

import { TableModule } from 'primeng/table';
import { Paginator, PaginatorState } from 'primeng/paginator';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { DatePicker } from 'primeng/datepicker';
import { ConfirmationService, MessageService } from 'primeng/api';

import { TaskService } from '../../core/services/task.service';
import { UserSessionStore } from '../../core/stores/user-session.store';
import type { UserTaskDto, GetUserTasksResponseDto, CreateUserTaskDto, UpdateUserTaskDto } from '../../shared/models/task.models';
import { TaskDialogComponent } from './task-dialog.component';

@Component({
  selector: 'app-tasks-list',
  standalone: true,
  imports: [
    FormsModule,
    DatePipe,
    TableModule,
    Paginator,
    Button,
    InputText,
    DatePicker,
    TaskDialogComponent
  ],
  template: `
    <div class="data-view-container">
      
      <!-- Shared Header Layout Configured for Action Commands -->
      <header class="data-view-header" style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 1rem;">
        <div class="page-title-box">
          <i class="pi pi-list"></i>
          <h2>Task Management</h2>
        </div>
        
        <!-- Action Control Group encompassing Filter Triggers and Dialog Modals -->
        <div class="action-controls-box" style="display: flex; align-items: center; gap: 0.5rem; flex-wrap: wrap;">
          <input 
            pInputText 
            placeholder="Search title..." 
            [(ngModel)]="titleFilter" 
            style="width: 200px;"
          />
          
          <p-datePicker 
            [(ngModel)]="fromDate" 
            placeholder="From Date" 
            dateFormat="yy-mm-dd"
            [showIcon]="true"
          ></p-datePicker>
          
          <p-datePicker 
            [(ngModel)]="toDate" 
            placeholder="To Date" 
            dateFormat="yy-mm-dd"
            [showIcon]="true"
          ></p-datePicker>
          
          <p-button 
            label="Filter" 
            icon="pi pi-filter" 
            severity="secondary" 
            (click)="applyFilters()"
          ></p-button>
          
          <p-button 
            label="New Task" 
            icon="pi pi-plus" 
            severity="success" 
            (click)="openNew()"
          ></p-button>
        </div>
      </header>

      <!-- Centralized Data Card Layout inheriting styles.scss specifications -->
      <div class="data-list-card">
        
        <!-- Native responsive table mapping explicit loading masks and overlays -->
        <p-table 
          [value]="tasks()" 
          [rowHover]="true"
          [loading]="isLoading()"
          loadingIcon="pi pi-spin pi-spinner"
          class="p-datatable-striped"
        >
          <ng-template pTemplate="header">
            <tr>
              <th style="width: 25%">Title</th>
              <th style="width: 35%">Description</th>
              <th style="width: 15%">Due Date</th>
              <th style="width: 13%">Status</th>
              <th style="width: 12%" class="text-center">Actions</th>
            </tr>
          </ng-template>
          
          <ng-template pTemplate="body" let-task>
            <tr>
              <td><span class="font-semibold">{{ task.title }}</span></td>
              <td><span class="text-secondary">{{ task.description }}</span></td>
              <td>{{ task.dueDate | date: 'yyyy-MM-dd' }}</td>
              <td>
                <span class="status-text">{{ formatStatus(task.status) }}</span>
              </td>
              <td>
                <div style="display: flex; justify-content: center; gap: 0.5rem;">
                  <p-button 
                    icon="pi pi-pencil" 
                    severity="warn" 
                    [outlined]="true" 
                    (click)="edit(task)"
                  ></p-button>
                  <p-button 
                    icon="pi pi-trash" 
                    severity="danger" 
                    [outlined]="true" 
                    (click)="confirmDelete(task)"
                  ></p-button>
                </div>
              </td>
            </tr>
          </ng-template>

          <!-- Fallback interface layout applied dynamically when rows array length drops to zero -->
          <ng-template pTemplate="emptymessage">
            <tr>
              <td colspan="5" class="text-center" style="padding: 3rem;">
                <p style="margin: 0; color: var(--text-color-secondary);">No tasks matching the criteria were found.</p>
              </td>
            </tr>
          </ng-template>
        </p-table>

        <!-- Robust unified pagination engine referencing local state signals -->
        <p-paginator 
          [first]="firstRecordIndex()"
          [rows]="pageSize()" 
          [totalRecords]="totalRecords()" 
          (onPageChange)="onPageChange($event)"
          [showCurrentPageReport]="true"
          currentPageReportTemplate="Showing {first} to {last} of {totalRecords} tasks"
        ></p-paginator>
        
      </div>
    </div>

    <task-dialog
      [visible]="dialogVisible()"
      [editing]="isEditing()"
      [initial]="selectedTask()"
      [isSubmitting]="isLoading()"
      (saveEvent)="onSave($event)"
      (closeEvent)="closeDialog()"
    ></task-dialog>
  `
})
export class TasksListComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly confirmService = inject(ConfirmationService);
  private readonly messageService = inject(MessageService);
  private readonly currentUser = inject(UserSessionStore);

  public readonly tasks = signal<UserTaskDto[]>([]);
  public readonly isLoading = signal<boolean>(false);
  public readonly firstRecordIndex = signal<number>(0);
  public readonly pageNumber = signal<number>(1);
  public readonly pageSize = signal<number>(10);
  public readonly totalRecords = signal<number>(0);

  public titleFilter: string = '';
  public fromDate: Date | null = null;
  public toDate: Date | null = null;

  public readonly dialogVisible = signal<boolean>(false);
  public readonly isEditing = signal<boolean>(false);
  public readonly selectedTask = signal<any>(null);

  public ngOnInit(): void {
    this.loadTasks();
  }

  public loadTasks(): void {
    this.isLoading.set(true);

    // Convert Date objects to ISO string dates required by the .NET API contract
    const fromIso = this.fromDate ? this.fromDate.toISOString().slice(0, 10) : undefined;
    const toIso = this.toDate ? this.toDate.toISOString().slice(0, 10) : undefined;

    this.taskService.list(
      this.pageNumber(),
      this.pageSize(),
      this.titleFilter,
      fromIso,
      toIso
    ).subscribe({
      next: (res: GetUserTasksResponseDto) => {
        this.tasks.set(res.tasks);
        this.totalRecords.set(res.totalCount);
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Unable to load tasks',
          detail: err?.message
        });
        this.isLoading.set(false);
      },
      complete: () => {
        this.isLoading.set(false);
      }
    });
  }

  public applyFilters(): void {
    this.firstRecordIndex.set(0);
    this.pageNumber.set(1);
    this.loadTasks();
  }

  public onPageChange(event: PaginatorState): void {
    this.firstRecordIndex.set(event.first!);
    this.pageSize.set(event.rows!);
    this.pageNumber.set(event.page! + 1);

    this.loadTasks();
  }

  public openNew(): void {
    this.selectedTask.set(null);
    this.isEditing.set(false);
    this.dialogVisible.set(true);
  }

  public edit(task: UserTaskDto): void {
    this.isEditing.set(true);

    this.selectedTask.set({
      ...task,
      dueDate: task.dueDate ? new Date(task.dueDate).toISOString().slice(0, 10) : null,
      assignedUser: this.currentUser.user()
    });

    this.dialogVisible.set(true);
  }

  public closeDialog(): void {
    this.dialogVisible.set(false);
  }

  public onSave(payload: any): void {
    this.isLoading.set(true);

    if (this.isEditing() && this.selectedTask()) {
      const updateDto: UpdateUserTaskDto = { title: payload.title, description: payload.description, status: payload.status, dueDate: payload.dueDate ?? null };
      this.taskService.update(this.selectedTask().id, updateDto).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Task updated successfully.' });
          this.dialogVisible.set(false);
          this.loadTasks();
        },
        error: (err) => {
          this.isLoading.set(false);
        }
      });
    } else {
      const createDto: CreateUserTaskDto = { userId: payload.userId, title: payload.title, description: payload.description, dueDate: payload.dueDate ?? null };
      this.taskService.create(createDto).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Task created successfully.' });
          this.dialogVisible.set(false);
          this.loadTasks();
        },
        error: (err) => {
          this.isLoading.set(false);
        }
      });
    }
  }

  public confirmDelete(task: UserTaskDto): void {
    this.confirmService.confirm({
      message: `Are you sure you want to delete the task "${task.title}"?`,
      header: 'Delete Confirmation',
      icon: 'pi pi-trash',
      accept: () => {
        this.isLoading.set(true);
        this.taskService.delete(task.id).subscribe({
          next: () => {
            this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Task removed successfully.' });
            this.loadTasks();
          },
          error: (err) => {
            this.messageService.add({ severity: 'error', summary: 'Deletion failed', detail: err?.message });
            this.isLoading.set(false);
          }
        });
      }
    });
  }

  public formatStatus(status: number): string {
    const mappings: { [key: number]: string } = { 0: 'Todo', 1: 'In Progress', 2: 'Completed' };
    return mappings[status] ?? 'Unknown';
  }
}