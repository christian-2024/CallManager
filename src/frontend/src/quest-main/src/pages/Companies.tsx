import { FormEvent, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ArrowLeft, Building2, Save } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { addressService } from "@/services/addressService";
import { companyService } from "@/services/companyService";
import { CityOption, StateOption } from "@/types/address";
import { CompanyFormData, initialCompanyFormData } from "@/types/company";
import { applyFieldMask } from "@/pages/utils/formValidation";

const Companies = () => {
  const navigate = useNavigate();
  const [formData, setFormData] = useState<CompanyFormData>(initialCompanyFormData);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submittedJson, setSubmittedJson] = useState<string>("");
  const isPhysicalPerson = formData.clientType === "fisica";
  const [states, setStates] = useState<StateOption[]>([]);
  const [cities, setCities] = useState<CityOption[]>([]);
  const [loadingStates, setLoadingStates] = useState<boolean>(true);
  const [loadingCities, setLoadingCities] = useState<boolean>(false);

  useEffect(() => {
    const fetchStates = async () => {
      try {
        setLoadingStates(true);
        const stateData = await addressService.getStates();
        setStates(stateData);
      } catch (error) {
        console.error("Erro ao buscar estados:", error);
      } finally {
        setLoadingStates(false);
      }
    };

    fetchStates();
  }, []);

  const buildPayload = (data: CompanyFormData) => {
    // Remove campos não aceitos pela API e adiciona cityId
    const { clientType, cpf, state, city, escrEstadual, cityId, ...basePayload } = data;
    
    // Validar se cityId foi selecionado
    if (!cityId) {
      throw new Error("Por favor, selecione uma cidade");
    }

    // Monta o payload base com cityId
    const payload: any = {
      ...basePayload,
      cityId,
    };

    // Adiciona CNPJ apenas se for pessoa jurídica
    if (clientType === "juridica" && data.cnpj) {
      payload.cnpj = data.cnpj;
    }

    return payload;
  };

  const handleChange = (field: keyof CompanyFormData, value: string) => {
    const maskedValue = applyFieldMask(field, value);
    setFormData((prev) => ({
      ...prev,
      [field]: maskedValue,
    }));
  };

  const handleStateChange = async (stateValue: string) => {
    handleChange("state", stateValue);
    setFormData((prev) => ({
      ...prev,
      state: stateValue,
      city: "",
      cityId: null,
    }));
    setCities([]);

    if (!stateValue) return;

    try {
      setLoadingCities(true);
      const cityData = await addressService.getCitiesByState(stateValue);
      setCities(cityData);
    } catch (error) {
      console.error("Erro ao buscar cidades:", error);
      setCities([]);
    } finally {
      setLoadingCities(false);
    }
  };

  const handleCityChange = (cityId: string) => {
    // Encontra a cidade selecionada para pegar o nome e o ID
    const selectedCity = cities.find(c => c.id === cityId);
    
    if (selectedCity) {
      setFormData((prev) => ({
        ...prev,
        city: selectedCity.name,
        cityId: parseInt(cityId),
      }));
    }
  };

  const handleClientTypeChange = (clientType: CompanyFormData["clientType"]) => {
    setFormData((prev) => ({
      ...prev,
      clientType,
      cpf: clientType === "fisica" ? prev.cpf : "",
      cnpj: clientType === "juridica" ? prev.cnpj : "",
      escrEstadual: clientType === "juridica" ? prev.escrEstadual : "",
    }));
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const requiredFields: Array<keyof CompanyFormData> = [
      "companyName",
      "socialReason",
      "clientType",
      "address",
      "number",
      "neighborhood",
      "zipCode",
      "phoneFirst",
      "email",
      isPhysicalPerson ? "cpf" : "cnpj",
    ];

    const hasEmptyRequiredField = requiredFields.some((field) => {
      const value = formData[field];
      return typeof value === 'string' && !value.trim();
    });

    if (hasEmptyRequiredField || !formData.cityId) {
      toast.error("Preencha todos os campos obrigatórios para continuar.");
      return;
    }

    setIsSubmitting(true);

    try {
      const payload = buildPayload(formData);
      
      // Chamada real à API para cadastrar a empresa
      await companyService.createCompany(payload);
      
      setSubmittedJson(JSON.stringify(payload, null, 2));
      toast.success("Empresa cadastrada com sucesso!");
      setFormData(initialCompanyFormData);
    } catch (error) {
      console.error("Erro ao cadastrar empresa:", error);
      // Exibe a mensagem de erro retornada pelo backend
      const errorMessage = error instanceof Error ? error.message : "Erro ao cadastrar empresa. Tente novamente.";
      toast.error(errorMessage);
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
                  onValueChange={(value) => handleClientTypeChange(value as CompanyFormData["clientType"])}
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
                   maxLength={6}
                  onChange={(event) => handleChange("number", event.target.value)}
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

              {isPhysicalPerson ? (
                <>
                <div className="space-y-2 ">
                  <Label htmlFor="cpf">CPF *</Label>
                  <Input
                    id="cpf"
                    placeholder="000.000.000-00"
                    value={formData.cpf}
                    maxLength={14}
                    onChange={(event) => handleChange("cpf", event.target.value)}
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
                </>
              ) : (
                <>
                  <div className="space-y-2">
                    <Label htmlFor="cnpj">CNPJ *</Label>
                    <Input
                      id="cnpj"
                      placeholder="000.000.000/0000-00"
                      value={formData.cnpj}
                      maxLength={18}
                      onChange={(event) => handleChange("cnpj", event.target.value)}
                    />
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="escrEstadual">Inscrição Estadual</Label>
                    <Input
                      id="escrEstadual"
                      placeholder="00.000.000.000"
                      value={formData.escrEstadual}
                       maxLength={15}
                      onChange={(event) => handleChange("escrEstadual", event.target.value)}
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
                </>
              )}
              
              

              <div className="space-y-2">
                <Label htmlFor="zipCode">CEP *</Label>
                <Input
                  id="zipCode"
                  placeholder="00000-000"
                  value={formData.zipCode}
                  maxLength={9}
                  onChange={(event) => handleChange("zipCode", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="state">Estado</Label>
                <Select value={formData.state} onValueChange={handleStateChange}>
                  <SelectTrigger id="state">
                    <SelectValue placeholder={loadingStates ? "Carregando estados..." : "Selecione um estado"} />
                  </SelectTrigger>
                  <SelectContent className="bg-popover z-50">
                    {states.map((state) => (
                      <SelectItem key={state.id} value={state.id}>
                        {state.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-2">
                <Label htmlFor="city">Cidade *</Label>
                <Select
                  value={formData.cityId?.toString() || ""}
                  onValueChange={handleCityChange}
                  disabled={!formData.state || loadingCities}
                >
                  <SelectTrigger id="city">
                    <SelectValue
                      placeholder={
                        !formData.state
                          ? "Selecione um estado primeiro"
                          : loadingCities
                          ? "Carregando cidades..."
                          : "Selecione uma cidade"
                      }
                    />
                  </SelectTrigger>
                  <SelectContent className="bg-popover z-50">
                    {cities.map((city) => (
                      <SelectItem key={city.id} value={city.id}>
                        {city.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-2">
                <Label htmlFor="phoneFirst">Telefone*</Label>
                <Input
                  id="phoneFirst"
                  placeholder="(00) 00000-0000"
                  value={formData.phoneFirst}
                  maxLength={14}
                  onChange={(event) => handleChange("phoneFirst", event.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="phoneSecond">Celular</Label>
                <Input
                  id="phoneSecond"
                  placeholder="(00) 00000-0000"
                  value={formData.phoneSecond}
                  maxLength={15}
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