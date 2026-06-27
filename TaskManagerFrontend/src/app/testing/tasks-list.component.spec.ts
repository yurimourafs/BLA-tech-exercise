import { TestBed, ComponentFixture } from '@angular/core/testing';
import { provideHttpClient, HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { importProvidersFrom } from '@angular/core';
import { TasksListComponent } from '../features/tasks/tasks-list.component';
import { TaskService } from '../core/services/task.service';
import { UserSessionStore } from '../core/stores/user-session.store';
import { of } from 'rxjs';
import { GetUserTasksResponseDto } from '../shared/models/task.models';

describe('TasksListComponent (unit)', () => {
  let fixture: ComponentFixture<TasksListComponent>;
  let component: TasksListComponent;
  let taskService: TaskService;
  let store: UserSessionStore;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TasksListComponent, HttpClientTestingModule],
      providers: [
        TaskService,
        { provide: UserSessionStore, useValue: new UserSessionStore() }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(TasksListComponent);
    component = fixture.componentInstance;
    taskService = TestBed.inject(TaskService);
    store = TestBed.inject(UserSessionStore);
  });

  it('should load tasks and populate list', () => {
    // Arrange: mock user in session and service response
    store.loginSuccess('dummy-token', { id: 'user-1', name: 'Tester' });
    const mockResponse: GetUserTasksResponseDto = { tasks: [{ id: 't1', title: 'a', description: 'b', status: 0, dueDate: null, createdAt: new Date().toISOString() }], totalCount: 1 };
    spyOn(taskService, 'list').and.returnValue(of(mockResponse));

    // Act
    component.load();

    // Assert
    expect(taskService.list).toHaveBeenCalled();
    expect(component.tasks.length).toBe(1);
    expect(component.total).toBe(1);
  });
});