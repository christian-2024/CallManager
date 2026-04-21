import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { taskService } from "@/services/taskService";
import { Task, TaskStatus, CreateTaskDto, UpdateTaskDto } from "@/types/task";
import { TaskCard } from "@/components/TaskCard";
import { TaskForm } from "@/components/TaskForm";
import { StatusFilter } from "@/components/StatusFilter";
import { Button } from "@/components/ui/button";
import { authStorage } from "@/lib/auth";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { LogOut, Plus, ListTodo } from "lucide-react";
import { toast } from "sonner";

const Main = () => {
  const [selectedStatus, setSelectedStatus] = useState<TaskStatus | "all">("all");
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | undefined>();
  const [deletingTaskId, setDeletingTaskId] = useState<number | null>(null);

  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const session = authStorage.getSession();

  const { data: tasks = [], isLoading } = useQuery({
    queryKey: ["tasks"],
    queryFn: taskService.getAllTasks,
  });

  const createMutation = useMutation({
    mutationFn: taskService.createTask,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["tasks"] });
      setIsDialogOpen(false);
      toast.success("Tarefa criada com sucesso!");
    },
    onError: () => {
      toast.error("Erro ao criar tarefa. Verifique sua conexão com a API.");
    },
  });

  const updateMutation = useMutation({
    mutationFn: taskService.updateTask,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["tasks"] });
      setIsDialogOpen(false);
      setEditingTask(undefined);
      toast.success("Tarefa atualizada com sucesso!");
    },
    onError: () => {
      toast.error("Erro ao atualizar tarefa. Verifique sua conexão com a API.");
    },
  });

  const deleteMutation = useMutation({
    mutationFn: taskService.deleteTask,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["tasks"] });
      setDeletingTaskId(null);
      toast.success("Tarefa excluída com sucesso!");
    },
    onError: () => {
      toast.error("Erro ao excluir tarefa. Verifique sua conexão com a API.");
    },
  });

  const filteredTasks =
    selectedStatus === "all"
      ? tasks
      : tasks.filter((task) => task.status === selectedStatus);

  const handleCreateTask = (data: CreateTaskDto) => {
    createMutation.mutate(data);
  };

  const handleUpdateTask = (data: UpdateTaskDto) => {
    updateMutation.mutate(data);
  };

  const handleEditTask = (task: Task) => {
    setEditingTask(task);
    setIsDialogOpen(true);
  };

  const handleDeleteTask = (id: number) => {
    setDeletingTaskId(id);
  };

  const confirmDelete = () => {
    if (deletingTaskId) {
      deleteMutation.mutate(deletingTaskId);
    }
  };

  const handleDialogClose = () => {
    setIsDialogOpen(false);
    setEditingTask(undefined);
  };

  const handleLogout = () => {
    authStorage.clearSession();
    toast.success("Sessão encerrada com sucesso!");
    navigate("/", { replace: true });
  };

  return (
    <div className="min-h-screen bg-background">
      <div className="container mx-auto px-4 py-8 max-w-7xl">
        <div className="mb-8 flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <div className="flex items-center gap-3 mb-2">
              <ListTodo className="w-10 h-10 text-primary" />
              <h1 className="text-4xl font-bold bg-gradient-primary bg-clip-text text-transparent">
                Gerenciador de Tarefas
              </h1>
            </div>
            <p className="text-muted-foreground text-lg">
              Organize e acompanhe suas tarefas de forma eficiente
            </p>
            {session?.name && (
              <p className="text-sm text-muted-foreground mt-2">
                Bem-vindo, {session.name}
              </p>
            )}
          </div>

          <Button variant="outline" onClick={handleLogout}>
            <LogOut className="w-4 h-4" />
            Sair
          </Button>
        </div>

        <div className="mb-8 flex flex-col sm:flex-row gap-4 items-start sm:items-center justify-between">
          <StatusFilter
            selectedStatus={selectedStatus}
            onStatusChange={setSelectedStatus}
          />
          <Button
            onClick={() => setIsDialogOpen(true)}
            size="lg"
            className="shadow-md hover:shadow-lg transition-all"
          >
            <Plus className="w-5 h-5 mr-2" />
            Nova Tarefa
          </Button>
        </div>

        {isLoading ? (
          <div className="text-center py-12">
            <p className="text-muted-foreground">Carregando tarefas...</p>
          </div>
        ) : filteredTasks.length === 0 ? (
          <div className="text-center py-12">
            <p className="text-muted-foreground text-lg">
              {selectedStatus === "all"
                ? "Nenhuma tarefa encontrada. Crie sua primeira tarefa!"
                : "Nenhuma tarefa encontrada com este filtro."}
            </p>
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredTasks.map((task) => (
              <TaskCard
                key={task.id}
                task={task}
                onEdit={handleEditTask}
                onDelete={handleDeleteTask}
              />
            ))}
          </div>
        )}

        <Dialog open={isDialogOpen} onOpenChange={handleDialogClose}>
          <DialogContent className="sm:max-w-[500px]">
            <DialogHeader>
              <DialogTitle>
                {editingTask ? "Editar Tarefa" : "Nova Tarefa"}
              </DialogTitle>
              <DialogDescription>
                {editingTask
                  ? "Atualize as informações da tarefa."
                  : "Preencha as informações para criar uma nova tarefa."}
              </DialogDescription>
            </DialogHeader>
            <TaskForm
              task={editingTask}
              onSubmit={editingTask ? handleUpdateTask : handleCreateTask}
              onCancel={handleDialogClose}
            />
          </DialogContent>
        </Dialog>

        <AlertDialog
          open={deletingTaskId !== null}
          onOpenChange={() => setDeletingTaskId(null)}
        >
          <AlertDialogContent>
            <AlertDialogHeader>
              <AlertDialogTitle>Confirmar Exclusão</AlertDialogTitle>
              <AlertDialogDescription>
                Tem certeza que deseja excluir esta tarefa? Esta ação não pode ser
                desfeita.
              </AlertDialogDescription>
            </AlertDialogHeader>
            <AlertDialogFooter>
              <AlertDialogCancel>Cancelar</AlertDialogCancel>
              <AlertDialogAction onClick={confirmDelete}>
                Excluir
              </AlertDialogAction>
            </AlertDialogFooter>
          </AlertDialogContent>
        </AlertDialog>
      </div>
    </div>
  );
};

export default Main;
