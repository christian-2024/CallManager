const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
export interface LoginPayload {
  email: string;
  password: string;
}

export interface LoginResult {
  token: string;
  name: string;
  email: string;
}

const getFallbackNameFromEmail = (email: string): string => {
  const fallback = email.split("@")[0]?.trim();
  return fallback || "Usuário";
};

const extractErrorMessage = async (response: Response): Promise<string> => {
  try {
    const data = (await response.json()) as { message?: string; error?: string; title?: string };
    return data.message || data.error || data.title || "Erro ao realizar login";
  } catch {
    return "Erro ao realizar login";
  }
};

const normalizeLoginResponse = (data: unknown, fallbackEmail: string): LoginResult => {
  const parsed = data as {
    token?: string;
    accessToken?: string;
    jwt?: string;
    data?: { token?: string; accessToken?: string; jwt?: string };
    name?: string;
    user?: { name?: string; email?: string };
    email?: string;
  };

  const token =
    parsed.token ||
    parsed.accessToken ||
    parsed.jwt ||
    parsed.data?.token ||
    parsed.data?.accessToken ||
    parsed.data?.jwt;

  if (!token) {
    throw new Error("Resposta de login inválida: token não encontrado.");
  }

  const email = parsed.email || parsed.user?.email || fallbackEmail;
  const name = parsed.name || parsed.user?.name || getFallbackNameFromEmail(email);

  return { token, name, email };
};

export const authService = {
  async login(payload: LoginPayload): Promise<LoginResult> {
    const trimmedPayload: LoginPayload = {
      email: payload.email.trim(),
      password: payload.password.trim(),
    };

    if (!trimmedPayload.email || !trimmedPayload.password) {
      throw new Error("E-mail e senha são obrigatórios.");
    }

    const response = await fetch(`${API_BASE_URL}/Auth/login`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(trimmedPayload),
    });

    if (!response.ok) {
      throw new Error(await extractErrorMessage(response));
    }

    const data = (await response.json()) as unknown;
    return normalizeLoginResponse(data, trimmedPayload.email);
  },
};
