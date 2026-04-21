import { ReactNode } from "react";
import { Navigate } from "react-router-dom";
import { authStorage } from "@/lib/auth";

interface ProtectedRouteProps {
  children: ReactNode;
}

export function ProtectedRoute({ children }: ProtectedRouteProps) {
  if (!authStorage.isAuthenticated()) {
    return <Navigate to="/" replace />;
  }

  return <>{children}</>;
}
