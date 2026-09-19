import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Task, TaskStatus } from '../../../core/models/task.model';
import { TaskListComponent } from './task-list';

const USER = { id: 1, name: 'Demo User', email: 'demo@taskmanager.local' };

const TASKS: Task[] = [
  {
    id: 1,
    title: 'Write docs',
    description: 'Explain the layers',
    status: TaskStatus.Pending,
    dueDate: null,
    userId: 1,
  },
  {
    id: 2,
    title: 'Ship it',
    description: '',
    status: TaskStatus.Done,
    dueDate: null,
    userId: 1,
  },
];

describe('TaskListComponent', () => {
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    localStorage.setItem('taskmanager.user', JSON.stringify(USER));

    await TestBed.configureTestingModule({
      imports: [TaskListComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  async function setup(tasks: Task[] = TASKS): Promise<ComponentFixture<TaskListComponent>> {
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges();
    httpMock.expectOne('/api/tasks?userId=1').flush(tasks);
    await fixture.whenStable();
    return fixture;
  }

  function query(fixture: ComponentFixture<TaskListComponent>, selector: string) {
    return (fixture.nativeElement as HTMLElement).querySelector(selector);
  }

  function queryAll(fixture: ComponentFixture<TaskListComponent>, selector: string) {
    return Array.from((fixture.nativeElement as HTMLElement).querySelectorAll(selector));
  }

  it('renders one row per task', async () => {
    const fixture = await setup();

    const titles = queryAll(fixture, '[data-testid="task-title"]').map((el) => el.textContent?.trim());
    expect(titles).toEqual(['Write docs', 'Ship it']);
  });

  it('shows an empty state when there are no tasks', async () => {
    const fixture = await setup([]);

    expect(query(fixture, '[data-testid="empty-state"]')).not.toBeNull();
    expect(query(fixture, '[data-testid="task-list"]')).toBeNull();
  });

  it('only offers Finish on tasks that are not done yet', async () => {
    const fixture = await setup();

    expect(queryAll(fixture, '[data-testid="finish-task"]').length).toBe(1);
  });

  it('marks a task as done when Finish is clicked', async () => {
    const fixture = await setup();

    (query(fixture, '[data-testid="finish-task"]') as HTMLButtonElement).click();
    httpMock.expectOne('/api/tasks/1/finish').flush({ ...TASKS[0], status: TaskStatus.Done });
    await fixture.whenStable();

    const statuses = queryAll(fixture, '[data-testid="task-status"]').map((el) => el.textContent?.trim());
    expect(statuses).toEqual(['Done', 'Done']);
    expect(queryAll(fixture, '[data-testid="finish-task"]').length).toBe(0);
  });

  it('asks for confirmation instead of deleting straight away', async () => {
    const fixture = await setup();

    expect(query(fixture, '[data-testid="confirm-dialog"]')).toBeNull();

    (queryAll(fixture, '[data-testid="delete-task"]')[0] as HTMLButtonElement).click();
    await fixture.whenStable();

    expect(query(fixture, '[data-testid="confirm-dialog"]')).not.toBeNull();
    httpMock.expectNone('/api/tasks/1');
  });

  it('keeps the task when the confirmation is cancelled', async () => {
    const fixture = await setup();

    (queryAll(fixture, '[data-testid="delete-task"]')[0] as HTMLButtonElement).click();
    await fixture.whenStable();

    (query(fixture, '[data-testid="confirm-cancel"]') as HTMLButtonElement).click();
    await fixture.whenStable();

    expect(query(fixture, '[data-testid="confirm-dialog"]')).toBeNull();
    expect(queryAll(fixture, '[data-testid="task-title"]').length).toBe(2);
    httpMock.expectNone('/api/tasks/1');
  });

  it('deletes the task once the confirmation is accepted', async () => {
    const fixture = await setup();

    (queryAll(fixture, '[data-testid="delete-task"]')[0] as HTMLButtonElement).click();
    await fixture.whenStable();

    (query(fixture, '[data-testid="confirm-accept"]') as HTMLButtonElement).click();
    const request = httpMock.expectOne('/api/tasks/1');
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
    await fixture.whenStable();

    const titles = queryAll(fixture, '[data-testid="task-title"]').map((el) => el.textContent?.trim());
    expect(titles).toEqual(['Ship it']);
    expect(query(fixture, '[data-testid="confirm-dialog"]')).toBeNull();
  });

  it('shows an error when the list cannot be loaded', async () => {
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges();

    httpMock
      .expectOne('/api/tasks?userId=1')
      .flush(null, { status: 500, statusText: 'Server Error' });
    await fixture.whenStable();

    expect(query(fixture, '[data-testid="task-error"]')?.textContent).toContain(
      'Could not load your tasks.',
    );
  });
});
