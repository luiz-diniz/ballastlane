import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { vi } from 'vitest';
import { Task, TaskStatus } from '../../../core/models/task.model';
import { TaskFormComponent } from './task-form';

const USER = { id: 1, name: 'Demo User', email: 'demo@taskmanager.local' };

/** Stubs Router.navigate so the specs can assert on it without real routing. */
function spyOnNavigate() {
  return vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
}

describe('TaskFormComponent', () => {
  let httpMock: HttpTestingController;
  let navigate: ReturnType<typeof spyOnNavigate>;

  beforeEach(async () => {
    localStorage.setItem('taskmanager.user', JSON.stringify(USER));

    await TestBed.configureTestingModule({
      imports: [TaskFormComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    navigate = spyOnNavigate();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  async function setup(id?: string): Promise<ComponentFixture<TaskFormComponent>> {
    const fixture = TestBed.createComponent(TaskFormComponent);
    if (id !== undefined) {
      fixture.componentRef.setInput('id', id);
    }
    fixture.detectChanges();
    await fixture.whenStable();
    return fixture;
  }

  function fill(fixture: ComponentFixture<TaskFormComponent>, selector: string, value: string) {
    const input = (fixture.nativeElement as HTMLElement).querySelector(selector) as HTMLInputElement;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  it('shows the create heading when no id is bound', async () => {
    const fixture = await setup();

    expect((fixture.nativeElement as HTMLElement).querySelector('h1')?.textContent).toContain('New task');
  });

  it('posts a new task and returns to the list', async () => {
    const fixture = await setup();

    fill(fixture, '[data-testid="task-title-input"]', 'Buy milk');
    fill(fixture, '[data-testid="task-description-input"]', 'Two litres');
    await fixture.whenStable();

    (fixture.nativeElement as HTMLElement)
      .querySelector<HTMLButtonElement>('[data-testid="save-task"]')!
      .click();

    const request = httpMock.expectOne('/api/tasks?userId=1');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toMatchObject({
      title: 'Buy milk',
      description: 'Two litres',
      status: TaskStatus.Pending,
      dueDate: null,
    });
    request.flush({ id: 5 });
    await fixture.whenStable();

    expect(navigate).toHaveBeenCalledWith(['/tasks']);
  });

  it('does not submit without a title', async () => {
    const fixture = await setup();

    (fixture.nativeElement as HTMLElement)
      .querySelector<HTMLButtonElement>('[data-testid="save-task"]')!
      .click();
    await fixture.whenStable();

    httpMock.expectNone('/api/tasks?userId=1');
    expect((fixture.nativeElement as HTMLElement).querySelector('[data-testid="title-error"]')).not.toBeNull();
  });

  it('loads the existing task when editing', async () => {
    const existing: Task = {
      id: 7,
      title: 'Existing',
      description: 'Loaded from the API',
      status: TaskStatus.InProgress,
      dueDate: '2026-05-04T00:00:00',
      userId: 1,
    };

    const fixture = await setup('7');
    httpMock.expectOne('/api/tasks/7').flush(existing);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('h1')?.textContent).toContain('Edit task');
    expect(element.querySelector<HTMLInputElement>('[data-testid="task-title-input"]')!.value).toBe('Existing');
    expect(element.querySelector<HTMLInputElement>('[data-testid="task-due-input"]')!.value).toBe('2026-05-04');
  });

  it('puts the changes when editing', async () => {
    const fixture = await setup('7');
    httpMock.expectOne('/api/tasks/7').flush({
      id: 7,
      title: 'Existing',
      description: '',
      status: TaskStatus.Pending,
      dueDate: null,
      userId: 1,
    } satisfies Task);
    await fixture.whenStable();

    fill(fixture, '[data-testid="task-title-input"]', 'Renamed');
    await fixture.whenStable();

    (fixture.nativeElement as HTMLElement)
      .querySelector<HTMLButtonElement>('[data-testid="save-task"]')!
      .click();

    const request = httpMock.expectOne('/api/tasks/7');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toMatchObject({ title: 'Renamed' });
    request.flush({ id: 7 });
    await fixture.whenStable();

    expect(navigate).toHaveBeenCalledWith(['/tasks']);
  });

  it('goes back to the list on cancel without calling the API', async () => {
    const fixture = await setup();

    (fixture.nativeElement as HTMLElement)
      .querySelector<HTMLButtonElement>('[data-testid="cancel-task"]')!
      .click();

    expect(navigate).toHaveBeenCalledWith(['/tasks']);
  });
});
