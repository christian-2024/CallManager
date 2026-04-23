import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import * as z from "zod";
import { Task, TaskStatus, CreateTaskDto, UpdateTaskDto } from "@/types/task";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Button } from "@/components/ui/button";

const taskSchema = z.object({
  empresa: z
    .string()
    .min(1, "Título é obrigatório")
    .max(100, "Título deve ter no máximo 100 caracteres"),
  descricao: z.string().optional(),
  titulo: z.string().optional(),
  tecnico: z.number().optional(),
  status: z.nativeEnum(TaskStatus),
  dataCriacao: z.string().optional(),
});

type TaskFormValues = z.infer<typeof taskSchema>;

interface TaskFormProps {
  task?: Task;
  onSubmit: (data: CreateTaskDto | UpdateTaskDto) => void;
  onCancel: () => void;
}
 const formatToHTMLDate =(isoString: string | undefined): string => {
    if (!isoString) return "";
    return isoString.split('T')[0];
  }

export const TaskForm = ({ task, onSubmit, onCancel }: TaskFormProps) => {
  const form = useForm<TaskFormValues>({
    resolver: zodResolver(taskSchema),
    defaultValues: {
      empresa: task?.empresa || "",
      titulo: task?.titulo || "",
      tecnico: task?.tecnico ?? undefined,
      descricao: task?.descricao || "",
      status: task?.status ?? TaskStatus.Pendente,
      dataCriacao: formatToHTMLDate(task?.dataCriacao) || new Date().toISOString().split('T')[0],
    },
  });

  const handleSubmit = (data: TaskFormValues) => {
    if (task) {
      onSubmit({
        id: task.id,
        ...data,
      } as UpdateTaskDto);
    } else {
      onSubmit(data as CreateTaskDto);
    }
  };

 

  return (
    <Form {...form}>
      <form onSubmit={form.handleSubmit(handleSubmit)} className="space-y-6">
        <FormField
          control={form.control}
          name="empresa"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Cliente *</FormLabel>
              <Select
                onValueChange={(value) => field.onChange(Number(value))}
                value={field.value?.toString()}
              >
                <FormControl>
                  <SelectTrigger>
                    <SelectValue placeholder="Selecione o cliente" />
                  </SelectTrigger>
                </FormControl>
                <SelectContent className="bg-popover z-50">
                  <SelectItem value="0">Cliente A</SelectItem>
                  <SelectItem value="1">Cliente B</SelectItem>
                  <SelectItem value="2">Cliente C</SelectItem>
                </SelectContent>
              </Select>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="titulo"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Título</FormLabel>
              <FormControl>
                <Input
                  placeholder="Digite o título da tarefa"
                  {...field}
                />
              </FormControl>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="tecnico"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Técnico *</FormLabel>
              <Select
                onValueChange={(value) => field.onChange(Number(value))}
                value={field.value?.toString()}
              >
                <FormControl>
                  <SelectTrigger>
                    <SelectValue placeholder="Selecione o técnico" />
                  </SelectTrigger>
                </FormControl>
                <SelectContent className="bg-popover z-50">
                  <SelectItem value="0">Técnico A</SelectItem>
                  <SelectItem value="1">Técnico B</SelectItem>
                  <SelectItem value="2">Técnico C</SelectItem>
                </SelectContent>
              </Select>
              <FormMessage />
            </FormItem>
          )}
        />

         <FormField
          control={form.control}
          name="descricao"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Descrição</FormLabel>
              <FormControl>
                <Textarea
                  placeholder="Digite a descrição da tarefa"
                  className="resize-none"
                  {...field}
                />
              </FormControl>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="status"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Status *</FormLabel>
              <Select
                onValueChange={(value) => field.onChange(Number(value))}
                value={field.value?.toString()}
              >
                <FormControl>
                  <SelectTrigger>
                    <SelectValue placeholder="Selecione o status" />
                  </SelectTrigger>
                </FormControl>
                <SelectContent className="bg-popover z-50">
                  <SelectItem value="0">Em Aberto</SelectItem>
                  <SelectItem value="1">Concluído pelo Técnico</SelectItem>
                  <SelectItem value="2">Concluído pelo Supervisor</SelectItem>
                </SelectContent>
              </Select>
              <FormMessage />
            </FormItem>
          )}
        />

          <FormField
            control={form.control}
            name="dataCriacao"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Data de Abertura</FormLabel>
                <FormControl>
                  <Input type="date" min={new Date().toISOString().split('T')[0]}
                   {...field} />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
        

        <div className="flex gap-3 justify-end">
          <Button type="button" variant="outline" onClick={onCancel}>
            Cancelar
          </Button>
          <Button type="submit">
            {task ? "Atualizar" : "Criar"} Tarefa
          </Button>
        </div>
      </form>
    </Form>
  );
};
