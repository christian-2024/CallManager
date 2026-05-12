/**
 * Formata CPF com máscara 000.000.000-00
 * @param value - Valor a ser formatado
 * @returns String formatada com máscara de CPF
 */
export const formatCPF = (value: string): string => {
  const numbers = value.replace(/\D/g, '').slice(0, 11);
  const part1 = numbers.slice(0, 3);
  const part2 = numbers.slice(3, 6);
  const part3 = numbers.slice(6, 9);
  const part4 = numbers.slice(9, 11);

  let formatted = part1;
  if (part2) formatted += `.${part2}`;
  if (part3) formatted += `.${part3}`;
  if (part4) formatted += `-${part4}`;
  return formatted;
};

/**
 * Formata CNPJ com máscara 00.000.000/0000-00
 * @param value - Valor a ser formatado
 * @returns String formatada com máscara de CNPJ
 */
export const formatCNPJ = (value: string): string => {
  const numbers = value.replace(/\D/g, '').slice(0, 14);
  const part1 = numbers.slice(0, 2);
  const part2 = numbers.slice(2, 5);
  const part3 = numbers.slice(5, 8);
  const part4 = numbers.slice(8, 12);
  const part5 = numbers.slice(12, 14);

  let formatted = part1;
  if (part2) formatted += `.${part2}`;
  if (part3) formatted += `.${part3}`;
  if (part4) formatted += `/${part4}`;
  if (part5) formatted += `-${part5}`;

  return formatted;
};

/**
 * Formata CEP com máscara 00000-000
 * @param value - Valor a ser formatado
 * @returns String formatada com máscara de CEP
 */
export const formatCEP = (value: string): string => {
  const numbers = value.replace(/\D/g, '').slice(0, 8);
  if (numbers.length <= 5) {
    return numbers;
  }

  const part1 = numbers.slice(0, 5);
  const part2 = numbers.slice(5, 8);

  return `${part1}-${part2}`;
};

/**
 * Formata telefone com máscara (00) 0000-0000 ou (00) 00000-0000
 * @param value - Valor a ser formatado
 * @returns String formatada com máscara de telefone
 */
export const formatPhone = (value: string): string => {
  const numbers = value.replace(/\D/g, '').slice(0, 11);

  if (numbers.length <= 2) {
    return numbers;
  }

  if (numbers.length <= 6){
    return numbers.replace(/(\d{2})(\d{0,5})/, '($1) $2');
  }
  if (numbers.length <= 10) {
      return numbers.replace(/(\d{2})(\d{4})(\d{0,4})/, '($1) $2-$3');
  }
  if (numbers.length <= 10) {
      return numbers.replace(/(\d{2})(\d{4})(\d{0,4})/, '($1) $2-$3');
    } 
    return numbers.replace(/(\d{2})(\d{5})(\d{0,4})/, '($1) $2-$3');
};

/**
 * Formata RG removendo caracteres especiais e limitando tamanho
 * @param value - Valor a ser formatado
 * @returns String formatada
 */
export const formatRG = (value: string): string => {
  const cleaned = value.replace(/[^\w]/g, '').slice(0, 9);

  if (cleaned.length <= 2) {
    return cleaned;
  } else if (cleaned.length <= 5) {
    return cleaned.replace(/(\d{2})(\d{0,3})/, '$1.$2');
  } else if (cleaned.length <= 8) {
    return cleaned.replace(/(\d{2})(\d{3})(\d{0,3})/, '$1.$2.$3');
  } else {
    return cleaned.replace(/(\d{2})(\d{3})(\d{3})(\w{0,1})/, '$1.$2.$3-$4');
  }
};

/**
 * Formata Inscrição Estadual removendo caracteres especiais
 * @param value - Valor a ser formatado
 * @returns String formatada
 */
export const formatInscrRegistration = (value: string): string => {
  return value.replace(/[^\d.-]/g, '').slice(0, 15);
};

export const applyFieldMask = (fieldName: string, value: string): string => { //essa linha então
  switch (fieldName) {
    case 'cpf':
      return formatCPF(value);
    case 'cnpj':
      return formatCNPJ(value);
    case 'zipCode':
        return formatCEP(value);
    case 'phoneFirst':
      return formatPhone(value);
    case 'phoneSecond':
      return formatPhone(value);
    case 'escrEstadual':
      return formatInscrRegistration(value);
    default:
      return value;
  }
};