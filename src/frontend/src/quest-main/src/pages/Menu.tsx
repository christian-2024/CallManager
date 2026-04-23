import React from "react";
import { useNavigate } from "react-router-dom";
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Building2, Users, Package, ListChecks } from "lucide-react";
import { authStorage } from "@/lib/auth";

const Menu: React.FC = () => {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-muted/30 flex items-center justify-center px-4 py-10">
      <div className="w-full max-w-3xl grid gap-8 lg:grid-cols-2 items-center">
        <div className="space-y-4">
          <div className="inline-flex items-center gap-2 rounded-full bg-primary/10 px-4 py-2 text-sm font-medium text-primary">
            <ListChecks className="h-4 w-4" />
            Menu do Sistema
          </div>
          <div className="space-y-3">
            <h1 className="text-4xl font-bold tracking-tight text-foreground">
              Bem-vindo ao Painel Principal
            </h1>
            <p className="text-muted-foreground text-lg">
              Escolha uma das opções para gerenciar o sistema.
            </p>
          </div>
        </div>
        <Card className="shadow-lg border-border/60">
          <CardHeader>
            <CardTitle>Opções do Menu</CardTitle>
            <CardDescription>
              Acesse as funcionalidades administrativas do sistema.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="flex flex-col gap-4">
              <Button variant="outline" className="justify-start gap-2" onClick={() => navigate("/usuarios")}> <Users className="h-5 w-5" /> Incluir Usuários </Button>
              <Button variant="outline" className="justify-start gap-2" onClick={() => navigate("/companies")}> <Building2 className="h-5 w-5" /> Incluir Empresas </Button>
              <Button variant="outline" className="justify-start gap-2" onClick={() => navigate("/produtos")}> <Package className="h-5 w-5" /> Incluir Produtos de TI </Button>
              <Button variant="outline" className="justify-start gap-2" onClick={() => navigate("/main")}> <ListChecks className="h-5 w-5" /> Abrir Gerenciador de Tarefas </Button>
              <Button variant="destructive" className="justify-start gap-2" onClick={() => { authStorage.clearSession(); navigate("/", { replace: true });}}> Sair </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
};

export default Menu;