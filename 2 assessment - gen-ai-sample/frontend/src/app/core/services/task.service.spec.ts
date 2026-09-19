import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Task, TaskStatus } from '../models/task.model';
import { TaskService } from './task.service';

describe('TaskService', () => {
  let service: TaskService;
  let httpMock: HttpTestingController;

  const task: Task = {
    id: 1,
    title: 'Write tests',
    description: 'For every layer',
    status: TaskStatus.Pending,
    dueDate: null,
    userId: 1,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(TaskService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('lists the tasks of a user', () => {
    let received: Task[] | undefined;
    service.list(1).subscribe((tasks) => (received = tasks));

    const request = httpMock.expectOne('/api/tasks?userId=1');
    expect(request.request.method).toBe('GET');
    request.flush([task]);

    expect(received).toEqual([task]);
  });

  it('fetches a single task', () => {
    service.getById(1).subscribe();

    const request = httpMock.expectOne('/api/tasks/1');
    expect(request.request.method).toBe('GET');
    request.flush(task);
  });

  it('posts a new task with the owner in the query string', () => {
    const payload = {
      title: 'New',
      description: '',
      status: TaskStatus.Pending,
      dueDate: null,
    };

    service.create(2, payload).subscribe();

    const request = httpMock.expectOne('/api/tasks?userId=2');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(payload);
    request.flush({ ...task, id: 9, userId: 2 });
  });

  it('puts an updated task', () => {
    service
      .update(1, { title: 'Edited', description: '', status: TaskStatus.InProgress, dueDate: null })
      .subscribe();

    const request = httpMock.expectOne('/api/tasks/1');
    expect(request.request.method).toBe('PUT');
    request.flush({ ...task, title: 'Edited', status: TaskStatus.InProgress });
  });

  it('patches the finish endpoint', () => {
    service.finish(1).subscribe();

    const request = httpMock.expectOne('/api/tasks/1/finish');
    expect(request.request.method).toBe('PATCH');
    request.flush({ ...task, status: TaskStatus.Done });
  });

  it('deletes a task', () => {
    service.remove(1).subscribe();

    const request = httpMock.expectOne('/api/tasks/1');
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
