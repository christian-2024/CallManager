import { FormEvent, useState } from "react";
import { Navigate, useNavigate } from "react-router-dom";
import { ShieldCheck } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { authStorage } from "@/lib/auth";
import { authService } from "@/services/authService";

const Index = () => {
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  if (authStorage.isAuthenticated()) {
    return <Navigate to="/menu" replace />;
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    if (!email.trim() || !password.trim()) {
      toast.error("Preencha e-mail e senha para continuar.");
      return;
    }
    
    setIsSubmitting(true);
    // Conexão fake para simular autenticação
    /*try {
      const name = email.split("@")[0] || "Usuário";
      authStorage.setSession({ name, email });
      toast.success("Login realizado com sucesso!");
      navigate("/menu", { replace: true });
    } finally {
      setIsSubmitting(false);
    }*/

      //Conexão via API AuthService
      try{
        const result = await authService.login({ email, password });
        authStorage.setSession({ name: result.name, email: result.email, token: result.token });
        toast.success("Login realizado com sucesso!");
        navigate("/menu", { replace: true });
      } catch (error) {
        toast.error(error instanceof Error ? error.message : "Erro ao realizar login.");
      } finally {
        setIsSubmitting(false);
      }
  };

  return (
    <div className="min-h-screen bg-muted/30 flex items-center justify-center px-4 py-10">
      <div className="w-full max-w-5xl grid gap-8 lg:grid-cols-2 items-center">
        <div className="space-y-4">
          <div className="inline-flex items-center gap-2 rounded-full bg-primary/10 px-4 py-2 text-sm font-medium text-primary">
            <ShieldCheck className="h-4 w-4" />
            Acesso seguro
          </div>

          <div className="space-y-3">
            <h1 className="text-4xl font-bold tracking-tight text-foreground">
              Sistema Corporativo de Gerenciamento de Tarefas
            </h1>
            <p className="text-muted-foreground text-lg">
              Faça login para acessar sua área principal e acompanhar suas tarefas.
            </p>
          </div>
        </div>

        <Card className="shadow-lg border-border/60">
          <CardHeader>
            <CardTitle>Entrar</CardTitle>
            <CardDescription>
              Use seu usuário e senha para acessar a aplicação.
            </CardDescription>
          </CardHeader>

          <CardContent>
            <form className="space-y-5" onSubmit={handleSubmit}>
              <div className="space-y-2">
                <Label htmlFor="email">Usuário</Label>
                <Input
                  id="email"
                  type="text"
                  placeholder="Seu usuário"
                  value={email}
                  onChange={(event) => setEmail(event.target.value)}
                  autoComplete="username"
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="password">Senha</Label>
                <Input
                  id="password"
                  type="password"
                  placeholder="••••••••"
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  autoComplete="current-password"
                />
              </div>

              <Button type="submit" className="w-full" size="lg" disabled={isSubmitting}>
                {isSubmitting ? "Entrando..." : "Acessar sistema"}
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </div>
  );
};

export default Index;
