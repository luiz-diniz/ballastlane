import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { TaskService } from '../../../core/services/task.service';
import { TASK_STATUS_LABELS, TaskPayload, TaskStatus } from '../../../core/models/task.model';

/**
 * Creates a task, or edits the one whose id comes from the route.
 * Both modes share the same form, so there is a single place to change.
 */
@Component({
  selector: 'app-task-form',
  imports: [ReactiveFormsModule],
  templateUrl: './task-form.html',
  styleUrl: './task-form.css',
})
export class TaskFormComponent implements OnInit {
  /** Bound from the `:id` route param; absent when creating. */
  readonly id = input<string | undefined>();

  private readonly taskService = inject(TaskService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly statuses = [TaskStatus.Pending, TaskStatus.InProgress, TaskStatus.Done];
  protected readonly statusLabels = TASK_STATUS_LABELS;

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly isEdit = computed(() => this.id() !== undefined);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(2000)]],
    status: [TaskStatus.Pending, [Validators.required]],
    dueDate: [''],
  });

  ngOnInit(): void {
    const id = this.id();
    if (id === undefined) {
      return;
    }

    this.taskService.getById(Number(id)).subscribe({
      next: (task) =>
        this.form.setValue({
          title: task.title,
          description: task.description,
          status: task.status,
          dueDate: task.dueDate ? task.dueDate.slice(0, 10) : '',
        }),
      error: () => this.error.set('Could not load the task.'),
    });
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const userId = this.auth.currentUser()?.id;
    if (userId === undefined) {
      return;
    }

    const raw = this.form.getRawValue();
    const payload: TaskPayload = {
      title: raw.title,
      description: raw.description,
      status: Number(raw.status) as TaskStatus,
      dueDate: raw.dueDate ? new Date(`${raw.dueDate}T00:00:00`).toISOString() : null,
    };

    this.submitting.set(true);
    this.error.set(null);

    const id = this.id();
    const request$ =
      id === undefined
        ? this.taskService.create(userId, payload)
        : this.taskService.update(Number(id), payload);

    request$.subscribe({
      next: () => {
        this.submitting.set(false);
        void this.router.navigate(['/tasks']);
      },
      error: () => {
        this.submitting.set(false);
        this.error.set('Could not save the task.');
      },
    });
  }

  protected cancel(): void {
    void this.router.navigate(['/tasks']);
  }
}
