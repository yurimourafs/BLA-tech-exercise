export enum UserTaskStatus {
  Todo = 0,
  InProgress = 1,
  Done = 2
}

export interface UserTaskDto {
  id: string;
  title: string;
  description: string;
  status: UserTaskStatus;
  dueDate?: string | null;
  createdAt: string;
  updatedAt?: string | null;
}

export interface GetUserTasksResponseDto {
  tasks: UserTaskDto[];
  totalCount: number;
}

export interface CreateUserTaskDto {
  userId: string;
  title: string;
  description: string;
  dueDate?: string | null;
}

export interface UpdateUserTaskDto {
  title: string;
  description: string;
  status: UserTaskStatus;
  dueDate?: string | null;
}