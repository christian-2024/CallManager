export enum TaskStatus {
  Pendente = 0,
  EmProgresso = 1,
  Concluida = 2,
}

export interface Task {
  id: number;
  enterprise: string;
  description?: string;
  title?: string;
  technician?: string;
  dateCreated?: string;
  dateConclusion?: string;
  status: TaskStatus;
  projectId?: number;
}

export interface CreateTaskDto {
  enterprise: string;
  description?: string;
  title?: string;
  technician?: string;
  dateConclusion?: string;
  status: TaskStatus;
  projectId?: number;
}

export interface UpdateTaskDto {
  id: number;
  enterprise: string;
  description?: string;
  title?: string;
  technician?: string;
  dateConclusion?: string;
  status: TaskStatus;
  projectId?: number;
}
