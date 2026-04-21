import { TaskStatus } from "@/types/task";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";

interface StatusFilterProps {
  selectedStatus: TaskStatus | "all";
  onStatusChange: (status: TaskStatus | "all") => void;
}

export const StatusFilter = ({ selectedStatus, onStatusChange }: StatusFilterProps) => {
  const filters = [
    { label: "Todas", value: "all" as const },
    { label: "Pendente", value: TaskStatus.Pendente },
    { label: "Em Progresso", value: TaskStatus.EmProgresso },
    { label: "Concluída", value: TaskStatus.Concluida },
  ];

  return (
    <div className="flex flex-wrap gap-2">
      {filters.map((filter) => (
        <Button
          key={filter.value}
          variant={selectedStatus === filter.value ? "default" : "outline"}
          onClick={() => onStatusChange(filter.value)}
          className={cn(
            "transition-all",
            selectedStatus === filter.value && "shadow-md"
          )}
        >
          {filter.label}
        </Button>
      ))}
    </div>
  );
};
