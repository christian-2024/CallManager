import { FormEvent, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ArrowLeft, Building2, Save } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";

type CompanyFormData = {
  companyName: string;
  socialReason: string;
  clientType: "fisica" | "juridica" | "";
  address: string;
  number: string;
  complement: string;
  cnpj: string;
  escrEstadual: string;
  neighborhood: string;
  zipCode: string;
  phoneFirst: string;
  phoneSecond: string;
  email: string;
};

const initialFormData: CompanyFormData = {
  companyName: "",
  socialReason: "",
  clientType: "juridica",
  address: "",
  number: "",
  complement: "",
  cnpj: "",
  escrEstadual: "",
  neighborhood: "",
  zipCode: "",
  phoneFirst: "",
  phoneSecond: "",
  email: "",
};

const Companies = () => {
  const navigate = useNavigate();
  const [formData, setFormData] = useState<CompanyFormData>(initialFormData);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleChange = (field: keyof CompanyFormData, value: string) => {
    setFormData((prev) => ({
      ...prev,
      [field]: value,
    }));
  };

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const requiredFields: Array<keyof CompanyFormData> = [ //camos obrigatórios para validação
      "companyName",
      "socialReason",
      "clientType",
      "address",
      "number",
      "cnpj",
      "neighborhood",
      "zipCode",
      "phoneFirst",
      "email",
    ];

    const hasEmptyRequiredField = requiredFields.some((field) => !formData[field].trim());

    if (hasEmptyRequiredField) {
      toast.error("Preencha todos os campos obrigatórios para continuar.");
      return;
    }

    setIsSubmitting(true);

    try {
      // Placeholder until API integration for company creation is available.
      console.log("Empresa cadastrada:", formData);
      toast.success("Empresa cadastrada com sucesso!");
      setFormData(initialFormData);
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen bg-muted/30 px-4 py-10">
      <div className="mx-auto w-full max-w-4xl space-y-6">
        <div className="flex items-center justify-between gap-4">
          <div className="space-y-2">
            <div className="inline-flex items-center gap-2 rounded-full bg-primary/10 px-4 py-2 text-sm font-medium text-primary">
              <Building2 className="h-4 w-4" />
              Cadastro de Empresas
            </div>
            <h1 className="text-3xl font-bold tracking-tight text-foreground">Incluir Empresa</h1>
            <p className="text-muted-foreground">Preencha os dados para cadastrar uma nova empresa no sistema.</p>
          </div>

          <Button variant="outline" onClick={() => navigate("/menu")}> 
            <ArrowLeft className="h-4 w-4" />
            Voltar ao Menu
          </Button>
        </div>

        <Card className="shadow-lg border-border/60">
          <CardHeader>
            <CardTitle>Dados da Empresa</CardTitle>
            <CardDescription>Campos com * são obrigatórios.</CardDescription>
          </CardHeader>
          <CardContent>
            <form className="grid gap-5 md:grid-cols-2" onSubmit={handleSubmit}>
              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="companyName">Nome Fantasia *</Label>
                <Input
                  id="companyName"
                  placeholder="Digite o nome fantasia da empresa"
                  value={formData.companyName}
                  onChange={(event) => handleChange("companyName", event.target.value)}
                />
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="socialReason">Razão Social *</Label>
                <Input
                  id="socialReason"
                  placeholder="Digite a razão social da empresa"
                  value={formData.socialReason}
                  onChange={(event) => handleChange("socialReason", event.target.value)}
                />
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="clientType">Tipo de Cliente *</Label>
                <Select
                  value={formData.clientType}
                  onValueChange={(value) => handleChange("clientType", value)}
                >
                  <SelectTrigger id="clientType">
                    <SelectValue placeholder="Selecione o tipo de cliente" />
                  </SelectTrigger>
                  <SelectContent className="bg-popover z-50">
                    <SelectItem value="fisica">Pessoa Física</SelectItem>
                    <SelectItem value="juridica">Pessoa Jurídica</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="address">Endereço *</Label>
                <Input
                  id="address"
                  placeholder="Rua, avenida, etc."
                  value={formData.address}
                  onChange={(event) => handleChange("address", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="number">Número *</Label>
                <Input
                  id="number"
                  placeholder="Ex.: 123"
                  value={formData.number}
                  onChange={(event) => handleChange("number", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="complement">Complemento</Label>
                <Input
                  id="complement"
                  placeholder="Apto, sala, bloco"
                  value={formData.complement}
                  onChange={(event) => handleChange("complement", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="cnpj">CNPJ *</Label>
                <Input
                  id="cnpj"
                  placeholder="000.000.000/0000-00"
                  value={formData.cnpj}
                  onChange={(event) => handleChange("cnpj", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="escrEstadual">Inscrição Estadual</Label>
                <Input
                  id="escrEstadual"
                  placeholder="00.000.000.000"
                  value={formData.escrEstadual}
                  onChange={(event) => handleChange("escrEstadual", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="neighborhood">Bairro *</Label>
                <Input
                  id="neighborhood"
                  placeholder="Digite o bairro"
                  value={formData.neighborhood}
                  onChange={(event) => handleChange("neighborhood", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="zipCode">CEP *</Label>
                <Input
                  id="zipCode"
                  placeholder="00000-000"
                  value={formData.zipCode}
                  onChange={(event) => handleChange("zipCode", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="phoneFirst">Telefone 1 *</Label>
                <Input
                  id="phoneFirst"
                  placeholder="(00) 00000-0000"
                  value={formData.phoneFirst}
                  onChange={(event) => handleChange("phoneFirst", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="phoneSecond">Telefone 2</Label>
                <Input
                  id="phoneSecond"
                  placeholder="(00) 00000-0000"
                  value={formData.phoneSecond}
                  onChange={(event) => handleChange("phoneSecond", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="email">E-mail *</Label>
                <Input
                  id="email"
                  type="email"
                  placeholder="contato@empresa.com"
                  value={formData.email}
                  onChange={(event) => handleChange("email", event.target.value)}
                />
              </div>

              <div className="md:col-span-2 flex justify-end gap-3 pt-2">
                <Button type="button" variant="outline" onClick={() => navigate("/menu")}>Cancelar</Button>
                <Button type="submit" disabled={isSubmitting}>
                  <Save className="h-4 w-4" />
                  {isSubmitting ? "Salvando..." : "Cadastrar"}
                </Button>
              </div>
            </form>
          </CardContent>
        </Card>
      </div>
    </div>
  );
};

export default Companies;