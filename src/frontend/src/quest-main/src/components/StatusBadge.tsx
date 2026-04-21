import { TaskStatus } from "@/types/task";
import { Badge } from "@/components/ui/badge";

interface StatusBadgeProps {
  status: TaskStatus;
}

export const StatusBadge = ({ status }: StatusBadgeProps) => {
  const getStatusConfig = () => {
    switch (status) {
      case TaskStatus.Pendente:
        return {
          label: "Pendente",
          className: "bg-pending text-pending-foreground hover:bg-pending/90",
        };
      case TaskStatus.EmProgresso:
        return {
          label: "Em Progresso",
          className: "bg-warning text-warning-foreground hover:bg-warning/90",
        };
      case TaskStatus.Concluida:
        return {
          label: "Concluída",
          className: "bg-success text-success-foreground hover:bg-success/90",
        };
      default:
        return {
          label: "Pendente",
          className: "bg-pending text-pending-foreground hover:bg-pending/90",
        };
    }
  };

  const { label, className } = getStatusConfig();

  return <Badge className={className}>{label}</Badge>;
};
