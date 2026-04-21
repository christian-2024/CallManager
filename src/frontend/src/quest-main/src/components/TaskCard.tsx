import { Task } from "@/types/task";
import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { StatusBadge } from "./StatusBadge";
import { Edit, Trash2, Calendar } from "lucide-react";
import { format } from "date-fns";
import { ptBR } from "date-fns/locale";

interface Props {
  task: Task;
  onEdit: (task: Task) => void;
  onDelete: (id: number) => void;
}

export const TaskCard  = ({ task, onEdit, onDelete }: Props) => {
  return (
    <Card className="shadow-card hover:shadow-elevated transition-all duration-300 hover:-translate-y-1">
      <CardHeader>
        <div className="flex justify-between items-start gap-2">
          <CardTitle className="text-xl font-bold text-foreground">{task.titulo}</CardTitle>
          <StatusBadge status={task.status} />
        </div>
        {task.descricao && (
          <CardDescription className="text-base">{task.descricao}</CardDescription>
        )}
      </CardHeader>
      <CardContent>
        <div className="flex flex-col gap-2 text-sm text-muted-foreground">
          <div className="flex items-center gap-2">
            <Calendar className="w-4 h-4" />
            <span>
              Criada em: {format(new Date(task.dataCriacao || Date.now()), "dd/MM/yyyy", { locale: ptBR })}
            </span>
          </div>
          {task.dataConclusao && (
            <div className="flex items-center gap-2">
              <Calendar className="w-4 h-4" />
              <span>
                Concluída em: {format(new Date(task.dataConclusao || Date.now()), "dd/MM/yyyy", { locale: ptBR })}
              </span>
            </div>
          )}
        </div>
      </CardContent>
      <CardFooter className="flex gap-2">
        <Button
          variant="outline"
          size="sm"
          onClick={() => onEdit(task)}
          className="flex items-center gap-2"
        >
          <Edit className="w-4 h-4" />
          Editar
        </Button>
        <Button
          variant="destructive"
          size="sm"
          onClick={() => onDelete(task.id)}
          className="flex items-center gap-2"
        >
          <Trash2 className="w-4 h-4" />
          Excluir
        </Button>
      </CardFooter>
    </Card>
  );
};
