import { Component, EventEmitter, Input, Output, OnChanges, SimpleChanges, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Dialog } from 'primeng/dialog';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { Textarea } from 'primeng/textarea';
import { Select } from 'primeng/select';
import { DatePicker } from 'primeng/datepicker';
import { AutoComplete } from 'primeng/autocomplete';
import { UserService } from '../../core/services/user.service';
import { UserSessionStore } from '../../core/stores/user-session.store';
import type { UserDto } from '../../shared/models/user.models';

@Component({
  selector: 'task-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    Dialog,
    Button,
    InputText,
    Textarea,
    Select,
    DatePicker,
    AutoComplete
  ],
  template: `
    <p-dialog 
      [header]="editing ? 'Edit Task' : 'New Task'" 
      [(visible)]="visible" 
      [modal]="true" 
      (onHide)="close()"
      [style]="{ width: '460px', 'border-radius': '12px' }"
    >
      <form [formGroup]="form" (ngSubmit)="save()" class="dialog-form-container">
        
        <div class="form-field-group">
          <label for="assignedUser">Assigned User <span class="required-marker">*</span></label>
          
          @if (!editing) {
            <p-autoComplete
              id="assignedUser"
              formControlName="assignedUser"
              [suggestions]="filteredUsers()"
              (completeMethod)="searchUsers($event)"
              optionLabel="name"
              dataKey="id"
              placeholder="Type to search users..."
              [dropdown]="true"
              class="w-full"
            ></p-autoComplete>
          } @else {
            <input 
              pInputText 
              [value]="initial?.assignedUser?.name || 'Assigned User'" 
              [disabled]="true" 
            />
          }
        </div>

        <div class="form-field-group">
          <label for="title">Title <span class="required-marker">*</span></label>
          <input id="title" pInputText formControlName="title" placeholder="Enter task title" />
        </div>

        <div class="form-field-group">
          <label for="description">Description</label>
          <textarea id="description" pTextarea formControlName="description" rows="3" placeholder="Enter task details"></textarea>
        </div>

        @if (editing) {
          <div class="form-field-group">
            <label for="status">Status</label>
            <p-select id="status" formControlName="status" [options]="statusOptions" optionLabel="label" optionValue="value" [class]="'w-full'"></p-select>
          </div>
        }

        <div class="form-field-group">
          <label for="dueDate">Due Date</label>
          <p-datePicker id="dueDate" formControlName="dueDate" placeholder="Select deadline date" dateFormat="yy-mm-dd" [showIcon]="true" [class]="'w-full'"></p-datePicker>
        </div>

        <div class="dialog-actions-footer">
          <p-button type="button" label="Cancel" severity="secondary" [text]="true" (click)="close()"></p-button>
          <p-button type="submit" label="Save Task" icon="pi pi-check" severity="success" [disabled]="form.invalid" [loading]="isSubmitting"></p-button>
        </div>

      </form>
    </p-dialog>
  `,
  styles: [`
    .dialog-form-container { display: flex; flex-direction: column; gap: 1.25rem; padding-top: 0.5rem; }
    .form-field-group { display: flex; flex-direction: column; gap: 0.5rem; }
    .form-field-group label { font-weight: 600; font-size: 0.9rem; color: var(--text-color); }
    .required-marker { color: var(--red-500, #ef4444); }
    ::ng-deep .w-full, ::ng-deep .w-full .p-component, ::ng-deep .w-full .p-autocomplete, ::ng-deep .w-full .p-select { width: 100% !important; }
    .dialog-actions-footer { display: flex; justify-content: flex-end; align-items: center; gap: 0.75rem; margin-top: 1rem; padding-top: 1rem; border-top: 1px solid var(--surface-border); }
  `]
})
export class TaskDialogComponent implements OnChanges {
  private readonly fb = inject(FormBuilder);
  private readonly userService = inject(UserService);
  private readonly sessionStore = inject(UserSessionStore);

  @Input() visible = false;
  @Input() editing = false;
  @Input() initial: any = null;
  @Input() isSubmitting = false;
  @Output() saveEvent = new EventEmitter<any>();
  @Output() closeEvent = new EventEmitter<void>();

  public readonly filteredUsers = signal<UserDto[]>([]);

  public readonly statusOptions = [
    { label: 'Todo', value: 0 },
    { label: 'In Progress', value: 1 },
    { label: 'Completed', value: 2 }
  ];

  public readonly form = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(3)]],
    description: [''],
    status: [0],
    dueDate: [null as Date | null],
    assignedUser: [null as UserDto | null, Validators.required]
  });

  public ngOnChanges(changes: SimpleChanges): void {
    if (changes['initial'] && this.initial) {
      const parsedInitial = {
        ...this.initial,
        dueDate: this.initial.dueDate ? new Date(this.initial.dueDate) : null
      };

      this.form.patchValue(parsedInitial);
    }
    else if (changes['visible'] && this.visible && !this.editing) {

      this.form.reset({
        title: '',
        description: '',
        status: 0,
        dueDate: null,
        assignedUser: this.sessionStore.user()
      });
    }
  }

  public searchUsers(event: any): void {
    const queryTerm = event.query;

    this.userService.list(1, 10, queryTerm).subscribe({
      next: (res) => {
        this.filteredUsers.set(res.users);
      }
    });
  }

  public save(): void {
    if (this.form.invalid) return;

    const formValues = this.form.value;

    const emitPayload = {
      title: formValues.title,
      description: formValues.description,
      status: formValues.status,
      dueDate: formValues.dueDate,
      userId: formValues.assignedUser?.id
    };

    this.saveEvent.emit(emitPayload);
  }

  public close(): void {
    this.closeEvent.emit();
  }
}
