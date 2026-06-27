import { Task, CreateTaskDto, UpdateTaskDto } from "@/types/task";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
const TOKEN_BASE = import.meta.env.TOKEN;

interface PaginationResponse {
  currentPage: number;
  itemsPerPage: number;
  totalItems: number;
  totalPages: number;
  items: Task[];
}

function getAuthHeader(){
  const token = TOKEN_BASE;
  return token ? {Authorization:`Bearer ${token}` } : {};
}

export const taskService = {
  async getAllTasks(): Promise<Task[]> {
    const response = await fetch(`${API_BASE_URL}/Ticket/get-all-ticket`, {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
    });
    if (!response.ok) throw new Error("Erro ao buscar tarefas");

    const paginationDto: PaginationResponse = await response.json();
    return paginationDto.items || [];
  },

  async getTaskById(id: number): Promise<Task> {
    const response = await fetch(`${API_BASE_URL}/Ticket/${id}`);
    if (!response.ok) throw new Error("Erro ao buscar tarefa");
    return response.json();
  },

  async createTask(task: CreateTaskDto): Promise<Task> {
    console.log('🟣 taskService.createTask chamado com:', task);
    console.log('🟣 URL:', `${API_BASE_URL}/Ticket/create-ticket`);
    
    const response = await fetch(`${API_BASE_URL}/Ticket/create-ticket`, {
      method: "POST",
      headers: { 
        "Content-Type": "application/json", ...getAuthHeader() },
      body: JSON.stringify(task),
    });
    
    console.log('🟣 Response status:', response.status);
    console.log('🟣 Response ok:', response.ok);
    
    if (!response.ok) {
      const errorText = await response.text();
      console.error('🔴 Erro na resposta:', errorText);
      throw new Error("Erro ao criar tarefa");
    }
    
    const result = await response.json();
    console.log('🟣 Resposta do backend:', result);
    return result;
  },

  async updateTask(task: UpdateTaskDto): Promise<Task> {
    const response = await fetch(`${API_BASE_URL}/Ticket/update-user?Id=${task.id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json", ...getAuthHeader() },
      body: JSON.stringify(task),
    });
    if (!response.ok) throw new Error("Erro ao atualizar tarefa");
    return response.json();
  },

  async deleteTask(id: number): Promise<void> {
    const response = await fetch(`${API_BASE_URL}/Ticket/delete-user?Id=${id}`, {
      method: "DELETE",
    });
    if (!response.ok) throw new Error("Erro ao deletar tarefa");
  },
};
