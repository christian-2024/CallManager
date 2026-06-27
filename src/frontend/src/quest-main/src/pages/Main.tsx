import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { taskService } from "@/services/taskService";
import { companyService } from "@/services/companyService";
import { Task, TaskStatus, CreateTaskDto, UpdateTaskDto } from "@/types/task";
import { StatusBadge } from "@/components/StatusBadge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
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
import { cn } from "@/lib/utils";
import { format } from "date-fns";
import { ptBR } from "date-fns/locale";
import { LogOut, Plus, ListTodo, Pencil, Trash2, Menu, X } from "lucide-react";
import { toast } from "sonner";

type TaskViewFilter = "all" | "open" | "closed";
type RequestTab = "principal" | "servicos" | "materiais";

type MaterialItem = {
  id: number;
  code: string;
  description: string;
  quantity: string;
  unitValue: string;
};

type RequestFormState = {
  enterprise: string;
  title: string;
  technicianName: string;
  occurrence: string;
  executedServices: string;
  materials: MaterialItem[];
};

const DESCRIPTION_LABELS = {
  technician: "Técnico:",
  occurrence: "Ocorrência:",
  services: "Serviços executados:",
  materials: "Materiais:",
} as const;

const createEmptyMaterial = (id: number): MaterialItem => ({
  id,
  code: "",
  description: "",
  quantity: "",
  unitValue: "",
});

const createEmptyRequestForm = (): RequestFormState => ({
  enterprise: "",
  title: "",
  technicianName: "",
  occurrence: "",
  executedServices: "",
  materials: [createEmptyMaterial(1)],
});

const parseCurrencyInput = (value: string) => {
  const normalized = value.replace(/\./g, "").replace(",", ".").trim();
  const amount = Number(normalized);
  return Number.isFinite(amount) ? amount : 0;
};

const parseQuantityInput = (value: string) => {
  const normalized = value.replace(",", ".").trim();
  const amount = Number(normalized);
  return Number.isFinite(amount) ? amount : 0;
};

const formatCurrency = (value: number) =>
  new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value);

const getMaterialTotal = (material: MaterialItem) =>
  parseQuantityInput(material.quantity) * parseCurrencyInput(material.unitValue);

const hasMaterialContent = (material: MaterialItem) =>
  [material.code, material.description, material.quantity, material.unitValue].some((value) =>
    value.trim().length > 0,
  );

const serializeDescription = (form: RequestFormState) => {
  const materials = form.materials
    .filter(hasMaterialContent)
    .map((material) => {
      const totalItem = getMaterialTotal(material);
      return [
        material.code.trim(),
        material.description.trim(),
        material.quantity.trim(),
        material.unitValue.trim(),
        totalItem.toFixed(2),
      ].join(" | ");
    })
    .join("\n");

  return [
    form.technicianName.trim() && `${DESCRIPTION_LABELS.technician} ${form.technicianName.trim()}`,
    form.occurrence.trim() && `${DESCRIPTION_LABELS.occurrence}\n${form.occurrence.trim()}`,
    form.executedServices.trim() && `${DESCRIPTION_LABELS.services}\n${form.executedServices.trim()}`,
    materials && `${DESCRIPTION_LABELS.materials}\n${materials}`,
  ]
    .filter(Boolean)
    .join("\n\n");
};

const extractSectionContent = (description: string, label: string, nextLabels: string[]) => {
  const escapedLabel = label.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
  const nextLabelPattern = nextLabels
    .map((nextLabel) => nextLabel.replace(/[.*+?^${}()|[\]\\]/g, "\\$&"))
    .join("|");
  const pattern = nextLabelPattern
    ? new RegExp(`${escapedLabel}\\n?([\\s\\S]*?)(?=\\n\\n(?:${nextLabelPattern})|$)`)
    : new RegExp(`${escapedLabel}\\n?([\\s\\S]*)$`);

  return description.match(pattern)?.[1]?.trim() ?? "";
};

const parseMaterials = (materialsBlock: string): MaterialItem[] => {
  const rows = materialsBlock
    .split("\n")
    .map((line, index) => {
      const [code = "", description = "", quantity = "", unitValue = ""] = line
        .split("|")
        .map((part) => part.trim());

      if (![code, description, quantity, unitValue].some(Boolean)) {
        return null;
      }

      return {
        id: index + 1,
        code,
        description,
        quantity,
        unitValue,
      };
    })
    .filter((item): item is MaterialItem => item !== null);

  return rows.length > 0 ? rows : [createEmptyMaterial(1)];
};

const parseTaskToForm = (task?: Task): RequestFormState => {
  if (!task) {
    return createEmptyRequestForm();
  }

  const description = task.description || "";
  const tecnicoNome = description.includes(DESCRIPTION_LABELS.technician)
    ? extractSectionContent(description, DESCRIPTION_LABELS.technician, [
        DESCRIPTION_LABELS.occurrence,
        DESCRIPTION_LABELS.services,
        DESCRIPTION_LABELS.materials,
      ]).replace(/^:/, "").trim()
    : "";
  const ocorrencia = description.includes(DESCRIPTION_LABELS.occurrence)
    ? extractSectionContent(description, DESCRIPTION_LABELS.occurrence, [
        DESCRIPTION_LABELS.services,
        DESCRIPTION_LABELS.materials,
      ])
    : description;
  const servicosExecutados = description.includes(DESCRIPTION_LABELS.services)
    ? extractSectionContent(description, DESCRIPTION_LABELS.services, [DESCRIPTION_LABELS.materials])
    : "";
  const materiais = description.includes(DESCRIPTION_LABELS.materials)
    ? parseMaterials(extractSectionContent(description, DESCRIPTION_LABELS.materials, []))
    : [createEmptyMaterial(1)];

  return {
    enterprise: task.enterprise || "",
    title: task.title || "",
    technicianName: tecnicoNome,
    occurrence: ocorrencia,
    executedServices: servicosExecutados,
    materials: materiais,
  };
};

const Main = () => {
  const [selectedView, setSelectedView] = useState<TaskViewFilter>("all");
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | undefined>();
  const [deletingTaskId, setDeletingTaskId] = useState<number | null>(null);
  const [activeRequestTab, setActiveRequestTab] = useState<RequestTab>("principal");
  const [requestForm, setRequestForm] = useState<RequestFormState>(createEmptyRequestForm);

  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const session = authStorage.getSession();

  const { data: tasks = [], isLoading } = useQuery({
    queryKey: ["tasks"],
    queryFn: taskService.getAllTasks,
  });

  const { data: companiesResponse } = useQuery({
    queryKey: ["companies"],
    queryFn: () => companyService.getAllCompanies({ pageNumber: 1, pageSize: 100 }),
  });

  const companies = companiesResponse?.items || [];

  const createMutation = useMutation({
    mutationFn: taskService.createTask,
    onSuccess: () => {
      console.log('✅ Tarefa criada com SUCESSO!');
      queryClient.invalidateQueries({ queryKey: ["tasks"] });
      setIsDialogOpen(false);
      toast.success("Tarefa criada com sucesso!");
    },
    onError: (error) => {
      console.error('❌ ERRO ao criar tarefa:', error);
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

  const openTasks = useMemo(
    () => tasks.filter((task) => task.status !== TaskStatus.Concluida),
    [tasks],
  );

  const closedTasks = useMemo(
    () => tasks.filter((task) => task.status === TaskStatus.Concluida),
    [tasks],
  );

  const filteredTasks = useMemo(() => {
    if (selectedView === "open") return openTasks;
    if (selectedView === "closed") return closedTasks;
    return tasks;
  }, [closedTasks, openTasks, selectedView, tasks]);

  const formatDate = (date?: string) => {
    if (!date) return "-";
    return format(new Date(date), "dd/MM/yyyy", { locale: ptBR });
  };

  const filterOptions: Array<{ key: TaskViewFilter; label: string; count: number }> = [
    { key: "all", label: "Todos", count: tasks.length },
    { key: "open", label: "Abertos", count: openTasks.length },
    { key: "closed", label: "Fechados", count: closedTasks.length },
  ];

  const requestMaterialsTotal = useMemo(
    () => requestForm.materials.reduce((sum, material) => sum + getMaterialTotal(material), 0),
    [requestForm.materials],
  );

  useEffect(() => {
    if (!isDialogOpen) return;
    setRequestForm(parseTaskToForm(editingTask));
    setActiveRequestTab("principal");
  }, [editingTask, isDialogOpen]);

  const handleCreateTask = (data: CreateTaskDto) => {
    console.log('🟠 Chamando createTask com:', data);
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
    setRequestForm(createEmptyRequestForm());
    setActiveRequestTab("principal");
  };

  const updateRequestField = <K extends keyof Omit<RequestFormState, "materiais">>(
    field: K,
    value: RequestFormState[K],
  ) => {
    setRequestForm((current) => ({
      ...current,
      [field]: value,
    }));
  };

  const updateMaterialField = (
    materialId: number,
    field: keyof Omit<MaterialItem, "id">,
    value: string,
  ) => {
    setRequestForm((current) => ({
      ...current,
      materials: current.materials.map((material) =>
        material.id === materialId ? { ...material, [field]: value } : material,
      ),
    }));
  };

  const handleAddMaterial = () => {
    setRequestForm((current) => ({
      ...current,
      materials: [...current.materials, createEmptyMaterial(Date.now())],
    }));
  };

  const handleRemoveMaterial = (materialId: number) => {
    setRequestForm((current) => {
      const nextMaterials = current.materials.filter((material) => material.id !== materialId);

      return {
        ...current,
        materials: nextMaterials.length > 0 ? nextMaterials : [createEmptyMaterial(Date.now())],
      };
    });
  };

  const handleRequestSubmit = (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    console.log('🟢 Formulário submetido com dados:', requestForm);

    if (!requestForm.enterprise.trim()) {
      setActiveRequestTab("principal");
      toast.error("Informe o cliente.");
      return;
    }

    if (!requestForm.title.trim()) {
      setActiveRequestTab("principal");
      toast.error("Informe o título.");
      return;
    }

    const payloadBase = {
      enterprise: requestForm.enterprise.trim(),
      title: requestForm.title.trim(),
      description: serializeDescription(requestForm),
      technician: requestForm.technicianName.trim() || undefined,
      status: editingTask?.status ?? TaskStatus.Pendente,
      projectId: editingTask?.projectId ?? 0,
    };

    console.log('🟡 Payload preparado:', payloadBase);

    if (editingTask) {
      handleUpdateTask({
        id: editingTask.id,
        ...payloadBase,
        dateConclusion: editingTask.dateConclusion,
      });
      return;
    }

    handleCreateTask(payloadBase);
  };

  const handleLogout = () => {
    authStorage.clearSession();
    toast.success("Sessão encerrada com sucesso!");
    navigate("/", { replace: true });
  };

  const handleMenu = () => {
    navigate("/menu");
  };

  return (
    <div className="min-h-screen bg-background">
      <div className="container mx-auto px-4 py-8 max-w-7xl">
        <div className="mb-8 flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <div className="flex items-center gap-3 mb-2">
              <ListTodo className="w-10 h-10 text-primary" />
              <h1 className="text-4xl font-bold bg-gradient-primary bg-clip-text text-transparent">
                Requisição de Serviços Técnicos
              </h1>
            </div>
            <p className="text-muted-foreground text-lg">
              Acompanhe chamados abertos e fechados em uma visualização única
            </p>
            {session?.name && (
              <p className="text-sm text-muted-foreground mt-2">
                Bem-vindo, {session.name}
              </p>
            )}
          </div>
          <div className="flex items-center gap-2">
            <Button variant="outline" onClick={handleMenu}>
              <Menu className="w-4 h-4" />
              Menu
            </Button>

            <Button variant="outline" onClick={handleLogout}>
              <LogOut className="w-4 h-4" />
              Sair
            </Button>
          </div>
        </div>

        <div className="mb-6 grid gap-3 sm:grid-cols-3">
          <div className="rounded-xl border bg-card p-4 shadow-sm">
            <p className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
              Total
            </p>
            <p className="mt-1 text-3xl font-bold">{tasks.length}</p>
          </div>
          <div className="rounded-xl border bg-card p-4 shadow-sm">
            <p className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
              Abertos
            </p>
            <p className="mt-1 text-3xl font-bold text-warning">{openTasks.length}</p>
          </div>
          <div className="rounded-xl border bg-card p-4 shadow-sm">
            <p className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
              Fechados
            </p>
            <p className="mt-1 text-3xl font-bold text-success">{closedTasks.length}</p>
          </div>
        </div>

        <div className="mb-6 flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex flex-wrap gap-2">
            {filterOptions.map((option) => (
              <Button
                key={option.key}
                variant={selectedView === option.key ? "default" : "outline"}
                onClick={() => setSelectedView(option.key)}
                className={cn("rounded-full", selectedView === option.key && "shadow-md")}
              >
                {option.label} ({option.count})
              </Button>
            ))}
          </div>
          <Button
            onClick={() => {
              console.log("🔵 Botão 'Incluir Requisição' clicado");
              setIsDialogOpen(true);
            }}
            size="lg"
            className="shadow-md hover:shadow-lg transition-all"
          >
            <Plus className="w-5 h-5 mr-2" />
            Incluir Requisição
          </Button>
        </div>

        {isLoading ? (
          <div className="text-center py-12">
            <p className="text-muted-foreground">Carregando requisições...</p>
          </div>
        ) : filteredTasks.length === 0 ? (
          <div className="text-center py-12">
            <p className="text-muted-foreground text-lg">
              Nenhuma requisição encontrada para este filtro.
            </p>
          </div>
        ) : (
          <div className="overflow-hidden rounded-2xl border bg-card shadow-sm">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead className="w-[90px]">ID</TableHead>
                  <TableHead className="min-w-[280px]">Descrição</TableHead>
                  <TableHead>Empresa</TableHead>
                  <TableHead className="w-[140px]">Abertura</TableHead>
                  <TableHead className="w-[140px]">Conclusão</TableHead>
                  <TableHead className="w-[160px]">Status</TableHead>
                  <TableHead className="w-[160px] text-right">Ações</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredTasks.map((task) => (
                  <TableRow key={task.id}>
                    <TableCell className="font-semibold">#{task.id}</TableCell>
                    <TableCell>
                      <p className="line-clamp-2 text-sm">
                        {task.description || "Sem descrição"}
                      </p>
                    </TableCell>
                    <TableCell>{task.enterprise || "Não informado"}</TableCell>
                    <TableCell>{formatDate(task.dateCreated)}</TableCell>
                    <TableCell>{formatDate(task.dateConclusion)}</TableCell>
                    <TableCell>
                      <StatusBadge status={task.status} />
                    </TableCell>
                    <TableCell>
                      <div className="flex justify-end gap-2">
                        <Button
                          variant="outline"
                          size="icon"
                          onClick={() => handleEditTask(task)}
                          aria-label="Editar chamado"
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button
                          variant="destructive"
                          size="icon"
                          onClick={() => handleDeleteTask(task.id)}
                          aria-label="Excluir chamado"
                        >
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
        )}

        <Dialog open={isDialogOpen} onOpenChange={handleDialogClose}>
          <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-[940px]">
            <DialogHeader>
              <DialogTitle>
                {editingTask ? "Editar Requisição" : "Nova Requisição"}
              </DialogTitle>
              <DialogDescription>
                {editingTask
                  ? "Atualize as informações da requisição."
                  : "Preencha as informações para criar uma nova requisição."}
              </DialogDescription>
            </DialogHeader>
            <form onSubmit={handleRequestSubmit} className="space-y-6">
              <Tabs value={activeRequestTab} onValueChange={(value) => setActiveRequestTab(value as RequestTab)}>
                <TabsList className="grid h-auto w-full grid-cols-1 gap-2 bg-transparent p-0 sm:grid-cols-3">
                  <TabsTrigger value="principal" className="rounded-md border border-border px-4 py-3 data-[state=active]:border-primary">
                    Principal
                  </TabsTrigger>
                  <TabsTrigger value="servicos" className="rounded-md border border-border px-4 py-3 data-[state=active]:border-primary">
                    Serviço Executado
                  </TabsTrigger>
                  <TabsTrigger value="materiais" className="rounded-md border border-border px-4 py-3 data-[state=active]:border-primary">
                    Materiais
                  </TabsTrigger>
                </TabsList>

                <TabsContent value="principal" className="mt-6 space-y-5">
                  <div className="grid gap-5 md:grid-cols-2">
                    <div className="space-y-2">
                      <Label htmlFor="cliente">Cliente</Label>
                      <Select
                        value={requestForm.enterprise}
                        onValueChange={(value) => updateRequestField("enterprise", value)}
                      >
                        <SelectTrigger id="cliente">
                          <SelectValue placeholder="Selecione um cliente" />
                        </SelectTrigger>
                        <SelectContent>
                          {companies.map((company: any) => (
                            <SelectItem key={company.id} value={company.companyName}>
                              {company.companyName}
                            </SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                    </div>

                    <div className="space-y-2">
                      <Label htmlFor="titulo">Título</Label>
                      <Input
                        id="titulo"
                        placeholder="Digite o título da requisição"
                        value={requestForm.title}
                        onChange={(event) => updateRequestField("title", event.target.value)}
                      />
                    </div>
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="tecnico-nome">Nome do técnico</Label>
                    <Input
                      id="tecnico-nome"
                      placeholder="Digite o nome do técnico"
                      value={requestForm.technicianName}
                      onChange={(event) => updateRequestField("technicianName", event.target.value)}
                    />
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="ocorrencia">Ocorrência</Label>
                    <Textarea
                      id="ocorrencia"
                      placeholder="Descreva a ocorrência"
                      className="min-h-36 resize-y"
                      value={requestForm.occurrence}
                      onChange={(event) => updateRequestField("occurrence", event.target.value)}
                    />
                  </div>
                </TabsContent>

                <TabsContent value="servicos" className="mt-6 space-y-2">
                  <Label htmlFor="servicos-executados">Serviços executados</Label>
                  <Textarea
                    id="servicos-executados"
                    placeholder="Descreva o que foi executado"
                    className="min-h-64 resize-y"
                    value={requestForm.executedServices}
                    onChange={(event) => updateRequestField("executedServices", event.target.value)}
                  />
                </TabsContent>

                <TabsContent value="materiais" className="mt-6 space-y-4">
                  <div className="overflow-hidden rounded-xl border">
                    <Table>
                      <TableHeader>
                        <TableRow>
                          <TableHead className="w-[140px]">Cod</TableHead>
                          <TableHead className="min-w-[220px]">Descrição</TableHead>
                          <TableHead className="w-[110px]">Qtde</TableHead>
                          <TableHead className="w-[150px]">Valor unitário</TableHead>
                          <TableHead className="w-[150px]">Total item</TableHead>
                          <TableHead className="w-[80px] text-right">Ação</TableHead>
                        </TableRow>
                      </TableHeader>
                      <TableBody>
                        {requestForm.materials.map((material) => (
                          <TableRow key={material.id}>
                            <TableCell>
                              <Input
                                placeholder="Código"
                                value={material.code}
                                onChange={(event) =>
                                  updateMaterialField(material.id, "code", event.target.value)
                                }
                              />
                            </TableCell>
                            <TableCell>
                              <Input
                                placeholder="Descrição do material"
                                value={material.description}
                                onChange={(event) =>
                                  updateMaterialField(material.id, "description", event.target.value)
                                }
                              />
                            </TableCell>
                            <TableCell>
                              <Input
                                inputMode="decimal"
                                placeholder="0"
                                value={material.quantity}
                                onChange={(event) =>
                                  updateMaterialField(material.id, "quantity", event.target.value)
                                }
                              />
                            </TableCell>
                            <TableCell>
                              <Input
                                inputMode="decimal"
                                placeholder="0,00"
                                value={material.unitValue}
                                onChange={(event) =>
                                  updateMaterialField(material.id, "unitValue", event.target.value)
                                }
                              />
                            </TableCell>
                            <TableCell className="font-medium">
                              {formatCurrency(getMaterialTotal(material))}
                            </TableCell>
                            <TableCell>
                              <div className="flex justify-end">
                                <Button
                                  type="button"
                                  variant="ghost"
                                  size="icon"
                                  onClick={() => handleRemoveMaterial(material.id)}
                                  aria-label="Remover material"
                                >
                                  <X className="h-4 w-4" />
                                </Button>
                              </div>
                            </TableCell>
                          </TableRow>
                        ))}
                      </TableBody>
                    </Table>
                  </div>

                  <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                    <Button type="button" variant="outline" onClick={handleAddMaterial}>
                      <Plus className="mr-2 h-4 w-4" />
                      Adicionar material
                    </Button>
                    <div className="rounded-lg border bg-muted/30 px-4 py-3 text-sm">
                      <span className="text-muted-foreground">Valor total</span>
                      <p className="text-lg font-semibold">{formatCurrency(requestMaterialsTotal)}</p>
                    </div>
                  </div>
                </TabsContent>
              </Tabs>

              <div className="flex justify-end gap-3">
                <Button type="button" variant="outline" onClick={handleDialogClose}>
                  Cancelar
                </Button>
                <Button
                  type="submit"
                  disabled={createMutation.isPending || updateMutation.isPending}
                >
                  {editingTask ? "Atualizar Requisição" : "Criar Requisição"}
                </Button>
              </div>
            </form>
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
                Tem certeza que deseja excluir esta requisição? Esta ação não pode ser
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
