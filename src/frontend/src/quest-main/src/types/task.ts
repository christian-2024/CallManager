export enum TaskStatus {
  Pendente = 0,
  EmProgresso = 1,
  Concluida = 2,
}

export interface Task {
  id: number;
  empresa: string;
  descricao?: string;
  titulo?: string;
  tecnico?: number;
  dataCriacao: string;
  dataConclusao?: string;
  status: TaskStatus;
}

export interface CreateTaskDto {
  empresa: string;
  descricao?: string;
  titulo?: string;
  tecnico?: number;
  status: TaskStatus;
}

export interface UpdateTaskDto {
  id: number;
  empresa: string;
  descricao?: string;
  titulo?: string;
  tecnico?: number;
  dataConclusao?: string;
  status: TaskStatus;
}
