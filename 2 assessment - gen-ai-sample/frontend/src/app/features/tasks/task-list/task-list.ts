import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { TaskService } from '../../../core/services/task.service';
import { TASK_STATUS_LABELS, Task, TaskStatus } from '../../../core/models/task.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog';

/** Lists the logged-in user's tasks and offers finish/delete actions. */
@Component({
  selector: 'app-task-list',
  imports: [DatePipe, RouterLink, ConfirmDialogComponent],
  templateUrl: './task-list.html',
  styleUrl: './task-list.css',
})
export class TaskListComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly auth = inject(AuthService);

  protected readonly TaskStatus = TaskStatus;
  protected readonly statusLabels = TASK_STATUS_LABELS;

  protected readonly tasks = signal<Task[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  /** The task awaiting delete confirmation, or null when no dialog is open. */
  protected readonly pendingDeletion = signal<Task | null>(null);

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    const userId = this.auth.currentUser()?.id;
    if (userId === undefined) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.taskService.list(userId).subscribe({
      next: (tasks) => {
        this.tasks.set(tasks);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load your tasks.');
        this.loading.set(false);
      },
    });
  }

  protected finish(task: Task): void {
    this.taskService.finish(task.id).subscribe({
      next: (updated) => this.tasks.update((tasks) => tasks.map((t) => (t.id === updated.id ? updated : t))),
      error: () => this.error.set('Could not finish the task.'),
    });
  }

  /** Step 1 of deletion: ask for confirmation. */
  protected requestDelete(task: Task): void {
    this.pendingDeletion.set(task);
  }

  protected cancelDelete(): void {
    this.pendingDeletion.set(null);
  }

  /** Step 2 of deletion: the user confirmed. */
  protected confirmDelete(): void {
    const task = this.pendingDeletion();
    if (!task) {
      return;
    }

    this.taskService.remove(task.id).subscribe({
      next: () => {
        this.tasks.update((tasks) => tasks.filter((t) => t.id !== task.id));
        this.pendingDeletion.set(null);
      },
      error: () => {
        this.error.set('Could not delete the task.');
        this.pendingDeletion.set(null);
      },
    });
  }
}
