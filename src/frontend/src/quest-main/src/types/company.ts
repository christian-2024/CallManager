export type CompanyFormData = {
  companyName: string;
  socialReason: string;
  clientType: "fisica" | "juridica" | "";
  cpf: string;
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
  state: string;
  city: string;
  cityId: number | null;
};

export const initialCompanyFormData: CompanyFormData = {
  companyName: "",
  socialReason: "",
  clientType: "juridica",
  cpf: "",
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
  state: "",
  city: "",
  cityId: null,
};