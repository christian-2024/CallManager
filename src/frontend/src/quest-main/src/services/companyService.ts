import { CompanyFormData } from "@/types/company";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
const TOKEN_BASE = import.meta.env.TOKEN;

function getAuthHeader() {
  const token = TOKEN_BASE;
  return token ? { Authorization: `Bearer ${token}` } : {};
}

export const companyService = {
  async createCompany(companyData: Partial<CompanyFormData>): Promise<any> {
    const response = await fetch(`${API_BASE_URL}/Company/create-company`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
      body: JSON.stringify(companyData),
    });

    if (!response.ok) {
      const errorData = await response.json().catch(() => ({}));
      // Captura o campo 'errors' que vem do backend
      const errorMessage = errorData.errors || errorData.message || "Erro ao cadastrar empresa";
      throw new Error(errorMessage);
    }

    return response.json();
  },

  async getAllCompanies(params: { pageNumber: number; pageSize: number }): Promise<any> {
    const response = await fetch(`${API_BASE_URL}/Company/get-all-company?pageNumber=${params.pageNumber}&pageSize=${params.pageSize}`, {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
    });

    if (!response.ok) throw new Error("Erro ao buscar empresas");
    return response.json();
  },

  async getCompanyById(id: number): Promise<any> {
    const response = await fetch(`${API_BASE_URL}/Company/${id}`, {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
    });

    if (!response.ok) throw new Error("Erro ao buscar empresa");
    return response.json();
  },

  async updateCompany(id: number, companyData: Partial<CompanyFormData>): Promise<any> {
    const response = await fetch(`${API_BASE_URL}/Company/${id}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
        ...getAuthHeader(),
      },
      body: JSON.stringify(companyData),
    });

    if (!response.ok) throw new Error("Erro ao atualizar empresa");
    return response.json();
  },

  async deleteCompany(id: number): Promise<void> {
    const response = await fetch(`${API_BASE_URL}/Company/${id}`, {
      method: "DELETE",
      headers: {
        ...getAuthHeader(),
      },
    });

    if (!response.ok) throw new Error("Erro ao deletar empresa");
  },
};
