/** Mirrors `TaskItemStatus` on the backend, which serialises as a number. */
export enum TaskStatus {
  Pending = 0,
  InProgress = 1,
  Done = 2,
}

export interface Task {
  id: number;
  title: string;
  description: string;
  status: TaskStatus;
  dueDate: string | null;
  userId: number;
}

/** Body of POST /api/tasks and PUT /api/tasks/:id. */
export interface TaskPayload {
  title: string;
  description: string;
  status: TaskStatus;
  dueDate: string | null;
}

export const TASK_STATUS_LABELS: Record<TaskStatus, string> = {
  [TaskStatus.Pending]: 'Pending',
  [TaskStatus.InProgress]: 'In progress',
  [TaskStatus.Done]: 'Done',
};
