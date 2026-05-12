export interface AuthSession {
  name: string;
  email: string;
  token: string;
  isAuthenticated: boolean;
}

const AUTH_STORAGE_KEY = "task-manager:auth";

const isBrowser = typeof window !== "undefined";

export const authStorage = {
  getSession(): AuthSession | null {
    if (!isBrowser) return null;

    const storedSession = window.localStorage.getItem(AUTH_STORAGE_KEY);
    if (!storedSession) return null;

    try {
      return JSON.parse(storedSession) as AuthSession;
    } catch {
      window.localStorage.removeItem(AUTH_STORAGE_KEY);
      return null;
    }
  },

  isAuthenticated(): boolean {
    return Boolean(this.getSession()?.isAuthenticated);
  },

  setSession(data: Pick<AuthSession, "name" | "email" | "token">): AuthSession {
    const session: AuthSession = {
      ...data,
      isAuthenticated: true,
    };

    if (isBrowser) {
      window.localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session));
    }

    return session;
  },

  clearSession(): void {
    if (isBrowser) {
      window.localStorage.removeItem(AUTH_STORAGE_KEY);
    }
  },
};
