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

export const userService = {
  async getAllUsers(): Promise<Task[]> {
    const response = await fetch(`${API_BASE_URL}/User/get-all-users`, {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
    });
    if (!response.ok) throw new Error("Erro ao buscar usuários");

    const paginationDto: PaginationResponse = await response.json();
    return paginationDto.items || [];
  },

  async getUserById(id: number): Promise<Task> {
    const response = await fetch(`${API_BASE_URL}/User/${id}`);
    if (!response.ok) throw new Error("Erro ao buscar usuário");
    return response.json();
  },

  async createUser(user: CreateTaskDto): Promise<Task> {
    const response = await fetch(`${API_BASE_URL}/User/create-user`, {
      method: "POST",
      headers: { 
        "Content-Type": "application/json", ...getAuthHeader() },
      body: JSON.stringify(user),
    });
    if (!response.ok) throw new Error("Erro ao criar usuário");
    return response.json();
  },

  async updateUser(user: UpdateTaskDto): Promise<Task> {
    const response = await fetch(`${API_BASE_URL}/User/update-user?Id=${user.id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json", ...getAuthHeader() },
      body: JSON.stringify(user),
    });
    if (!response.ok) throw new Error("Erro ao atualizar usuário");
    return response.json();
  },

  async deleteUser(id: number): Promise<void> {
    const response = await fetch(`${API_BASE_URL}/User/delete-user?Id=${id}`, {
      method: "DELETE",
    });
    if (!response.ok) throw new Error("Erro ao deletar usuário");
  },
};
