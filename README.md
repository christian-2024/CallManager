# 📞 CallManager - Sistema de Gerenciamento de Chamados

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net)
![React](https://img.shields.io/badge/React-18.3-61DAFB?logo=react)
![TypeScript](https://img.shields.io/badge/TypeScript-5.8-3178C6?logo=typescript)
![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?logo=mysql)
![Vite](https://img.shields.io/badge/Vite-5.4-646CFF?logo=vite)

## 📋 Sobre o Projeto

Sistema completo de gerenciamento de chamados (tickets) desenvolvido com arquitetura moderna e boas práticas de desenvolvimento. O projeto implementa uma **API RESTful** robusta em **.NET 8** com frontend **React** e **TypeScript**, seguindo os princípios de **Clean Code**, **SOLID** e **Clean Architecture**.

### ✨ Principais Características

- 🏗️ **Arquitetura em Camadas** (Domain, Application, Infrastructure, WebAPI)
- 🔐 **Autenticação JWT** com token seguro
- 🗃️ **MySQL** como banco de dados principal (gerenciado via MySQL Workbench)
- 🎨 **Interface moderna** com React, TailwindCSS e ShadcnUI
- 📝 **Validação de formulários** com React Hook Form e Zod
- 🔄 **Entity Framework Core** com Migrations
- 📊 **Swagger** para documentação da API
- 🌐 **CORS** configurado para integração Front-Backend

---

## 🏛️ Arquitetura do Backend

O backend foi estruturado seguindo os princípios da **Clean Architecture**, garantindo separação de responsabilidades e manutenibilidade:

```
src/backend/CallManager/
├── CallManager.Domain/              # Camada de Domínio
│   ├── Entities/                    # Entidades do domínio
│   │   ├── Ticket.cs               # Entidade principal (Chamados)
│   │   ├── User.cs                 # Usuários
│   │   ├── Company.cs              # Empresas
│   │   ├── City.cs                 # Cidades
│   │   └── State.cs                # Estados
│   ├── Enum/                        # Enumeradores
│   │   ├── Status.cs               # Status dos chamados
│   │   ├── Situation.cs            # Situação (Active/Inactive/Deleted)
│   │   └── Perfil.cs               # Perfis de usuário
│   ├── Interfaces/                  # Contratos de repositórios e serviços
│   ├── Dtos/                        # Objetos de Transferência de Dados
│   └── SeedWork/                    # Classes base
│       └── EntityBase.cs           # Classe base para todas as entidades
│
├── CallManager.Service/             # Camada de Aplicação
│   └── Services/                    # Serviços de negócio
│       ├── TicketService.cs
│       ├── UserService.cs
│       ├── CompanyService.cs
│       ├── CityService.cs
│       └── StateService.cs
│
├── CallManager.Infra.Data.EF/      # Camada de Infraestrutura
│   ├── CallManagerDbContext.cs    # Contexto do Entity Framework
│   ├── Repositories/               # Implementação dos repositórios
│   │   ├── TicketRepository.cs
│   │   ├── UserRepository.cs
│   │   ├── CompanyRepository.cs
│   │   ├── CityRepository.cs
│   │   └── StateRepository.cs
│   ├── Mapping/                    # Mapeamento EF Core
│   ├── Migrations/                 # Migrações do banco de dados
│   └── Seed/                       # Dados iniciais
│
├── CallManager.WebApi/             # Camada de Apresentação
│   ├── Controllers/                # Controllers da API
│   │   ├── AuthController.cs      # Autenticação
│   │   ├── TicketController.cs    # Gerenciamento de chamados
│   │   ├── UserController.cs
│   │   ├── CompanyController.cs
│   │   ├── CityController.cs
│   │   └── StateController.cs
│   ├── Program.cs                  # Ponto de entrada da aplicação
│   └── appsettings.json            # Configurações da aplicação
│
├── CallManager.CrossCutting/       # Recursos Transversais
│   └── DependencyInjection/        # Injeção de dependências
│       ├── AutoMapper/
│       ├── DbConfig/
│       ├── Repository/
│       ├── Service/
│       └── Validation/
│
└── CallManager.Shared/             # Recursos Compartilhados
    └── Jwt/                        # Utilitários JWT
```

---

## 🎨 Estrutura do Frontend

Frontend moderno construído com React, TypeScript e as melhores práticas:

```
src/frontend/src/quest-main/
├── src/
│   ├── components/                 # Componentes React
│   │   ├── ui/                    # Componentes do ShadcnUI
│   │   │   ├── button.tsx
│   │   │   ├── card.tsx
│   │   │   ├── dialog.tsx
│   │   │   ├── form.tsx
│   │   │   ├── input.tsx
│   │   │   ├── select.tsx
│   │   │   ├── table.tsx
│   │   │   └── ... (outros componentes)
│   │   ├── ProtectedRoute.tsx     # Proteção de rotas
│   │   ├── StatusBadge.tsx        # Badge de status
│   │   ├── StatusFilter.tsx       # Filtro de status
│   │   ├── TaskCard.tsx           # Card de chamado
│   │   └── TaskForm.tsx           # Formulário de chamado
│   │
│   ├── pages/                      # Páginas da aplicação
│   │   ├── Index.tsx              # Página inicial
│   │   ├── Main.tsx               # Dashboard principal
│   │   ├── Companies.tsx          # Gerenciamento de empresas
│   │   ├── Menu.tsx               # Menu de navegação
│   │   ├── NotFound.tsx           # Página 404
│   │   └── utils/
│   │       └── formValidation.ts  # Validações de formulário
│   │
│   ├── services/                   # Serviços de API
│   │   ├── authService.ts         # Autenticação
│   │   ├── taskService.ts         # Chamados
│   │   ├── userService.ts         # Usuários
│   │   ├── companyService.ts      # Empresas
│   │   └── addressService.ts      # Endereços
│   │
│   ├── types/                      # Definições TypeScript
│   │   ├── task.ts                # Tipos de chamados
│   │   ├── company.ts             # Tipos de empresas
│   │   └── address.ts             # Tipos de endereços
│   │
│   ├── hooks/                      # Hooks customizados
│   │   ├── use-mobile.tsx
│   │   └── use-toast.ts
│   │
│   ├── lib/                        # Utilitários e configurações
│   │   ├── auth.ts                # Utilitários de autenticação
│   │   └── utils.ts               # Funções auxiliares
│   │
│   ├── App.tsx                     # Componente raiz
│   ├── main.tsx                    # Ponto de entrada
│   └── index.css                   # Estilos globais
│
├── public/                         # Arquivos estáticos
├── vite.config.ts                  # Configuração do Vite
├── tailwind.config.ts              # Configuração do TailwindCSS
├── tsconfig.json                   # Configuração do TypeScript
└── package.json                    # Dependências do projeto
```

---

## 🗄️ Estrutura do Banco de Dados

### **Banco de Dados: MySQL**

O projeto utiliza **MySQL 8.0** como sistema de gerenciamento de banco de dados, acessado via **MySQL Workbench**.

### **Tabela Principal: Ticket (Chamados)**

| Coluna            | Tipo          | Descrição                                  |
|-------------------|---------------|--------------------------------------------|
| `Id`              | BIGINT        | Identificador único (PK)                   |
| `Enterprise`      | VARCHAR       | Nome da empresa do chamado                 |
| `Title`           | VARCHAR       | Título do chamado                          |
| `Description`     | TEXT          | Descrição detalhada (nullable)             |
| `DateConclusion`  | DATETIME      | Data de conclusão (nullable)               |
| `Status`          | TINYINT       | Status: 1-Open, 2-CompletedByTechnician, 3-CompletedBySupervisor, 4-Canceled |
| `Situation`       | TINYINT       | Situação: 1-Active, 2-Inactive, 3-Deleted  |
| `DateCreated`     | DATETIME      | Data de criação                            |
| `UserIdCreated`   | VARCHAR       | ID do usuário que criou                    |
| `DateModified`    | DATETIME      | Data de modificação (nullable)             |
| `UserIdModified`  | VARCHAR       | ID do usuário que modificou (nullable)     |
| `DateDeleted`     | DATETIME      | Data de exclusão lógica (nullable)         |
| `UserIdDeleted`   | VARCHAR       | ID do usuário que excluiu (nullable)       |

### **Outras Tabelas**

- **User**: Usuários do sistema
- **Company**: Empresas/Clientes
- **City**: Cidades
- **State**: Estados

### **Enumeradores**

**Status (Status do Chamado):**
- `1` - Open (Aberto)
- `2` - CompletedByTechnician (Concluído pelo Técnico)
- `3` - CompletedBySupervisor (Concluído pelo Supervisor)
- `4` - Canceled (Cancelado)

**Situation (Situação do Registro):**
- `1` - Active (Ativo)
- `2` - Inactive (Inativo)
- `3` - Deleted (Excluído - Soft Delete)

---

## 🚀 Tecnologias Utilizadas

### **Backend**

- **.NET 8.0** - Framework principal
- **ASP.NET Core** - Web API
- **Entity Framework Core** - ORM
- **MySQL** - Banco de dados relacional
- **Pomelo.EntityFrameworkCore.MySql** - Provider MySQL para EF Core
- **JWT Bearer** - Autenticação
- **AutoMapper** - Mapeamento de objetos
- **FluentValidation** - Validação de dados
- **Swagger/OpenAPI** - Documentação da API
- **Serilog** - Logging estruturado

### **Frontend**

- **React 18.3** - Biblioteca UI
- **TypeScript 5.8** - Tipagem estática
- **Vite 5.4** - Build tool
- **TailwindCSS 3.4** - Framework CSS
- **ShadcnUI** - Componentes UI
- **React Router DOM 6.30** - Roteamento
- **React Hook Form 7.61** - Gerenciamento de formulários
- **Zod 3.25** - Validação de schemas
- **TanStack Query 5.83** - Gerenciamento de estado e cache
- **Axios** - Cliente HTTP
- **Lucide React** - Ícones
- **Sonner** - Notificações toast
- **date-fns** - Manipulação de datas

---

## ⚙️ Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- **[.NET SDK 8.0+](https://dotnet.microsoft.com/download/dotnet/8.0)**
- **[Node.js 18+](https://nodejs.org/)** e **npm**
- **[MySQL 8.0+](https://dev.mysql.com/downloads/mysql/)**
- **[MySQL Workbench](https://dev.mysql.com/downloads/workbench/)** (opcional, mas recomendado)
- **[Visual Studio 2022](https://visualstudio.microsoft.com/)** ou **[Visual Studio Code](https://code.visualstudio.com/)**
- **[Git](https://git-scm.com/)**

---

## 📦 Instalação e Configuração

### **1️⃣ Clonar o Repositório**

```bash
git clone <URL_DO_REPOSITORIO>
cd TaskManagerNew
```

### **2️⃣ Configurar o Banco de Dados MySQL**

#### **Criar o Banco de Dados**

Abra o **MySQL Workbench** e execute:

```sql
CREATE DATABASE CallManagerDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

#### **Criar o Usuário (se necessário)**

```sql
CREATE USER 'master'@'localhost' IDENTIFIED BY 'q1w2e3r4';
GRANT ALL PRIVILEGES ON CallManagerDb.* TO 'master'@'localhost';
FLUSH PRIVILEGES;
```

### **3️⃣ Configurar o Backend**

#### **Navegar até a pasta do Backend**

```bash
cd src/backend/CallManager
```

#### **Configurar a Connection String**

Edite o arquivo `CallManager.WebApi/appsettings.Development.json`:

```json
{
  "connectionstrings": {
    "mysql": {
      "defaultconnection": "Server=localhost;Port=3306;Database=CallManagerDb;Uid=master;Pwd=q1w2e3r4;"
    }
  }
}
```

> **⚠️ Atenção:** Ajuste `Server`, `Port`, `Uid` e `Pwd` conforme sua configuração local do MySQL.

#### **Restaurar Pacotes NuGet**

```bash
dotnet restore
```

#### **Aplicar as Migrations**

Navegue até a pasta da WebApi:

```bash
cd CallManager.WebApi
```

Execute as migrations para criar as tabelas no banco:

```bash
dotnet ef database update
```

> **Alternativa usando Package Manager Console no Visual Studio:**
> ```powershell
> Update-Database
> ```

### **4️⃣ Configurar o Frontend**

#### **Navegar até a pasta do Frontend**

```bash
cd ../../../frontend/src/quest-main
```

#### **Instalar Dependências**

```bash
npm install
```

#### **Configurar a URL da API (se necessário)**

Se a API estiver rodando em porta diferente de `https://localhost:7000`, ajuste os arquivos de serviço em `src/services/`.

---

## ▶️ Executando o Projeto

### **🔧 Backend - API**

Na pasta `src/backend/CallManager/CallManager.WebApi`:

```bash
dotnet run
```

A API estará disponível em:
- **HTTPS**: `https://localhost:7000`
- **HTTP**: `http://localhost:5000`
- **Swagger**: `https://localhost:5246/swagger`

### **🎨 Frontend - React**

Na pasta `src/frontend/src/quest-main`:

```bash
npm run dev
```

O frontend estará disponível em:
- **URL**: `http://localhost:8080`

> **💡 Dica:** O Vite possui Hot Module Replacement (HMR) ativo, então as alterações serão refletidas automaticamente.

---

## 🔐 Autenticação

O sistema utiliza **JWT (JSON Web Tokens)** para autenticação.

### **Fluxo de Autenticação**

1. O usuário faz login via `POST /api/auth/login`
2. A API retorna um token JWT
3. O token deve ser enviado no header `Authorization: Bearer {token}` nas requisições seguintes
4. O frontend armazena o token (localStorage/sessionStorage)
5. O componente `ProtectedRoute` protege rotas que exigem autenticação

### **Exemplo de Requisição Autenticada**

```http
GET /api/ticket HTTP/1.1
Host: localhost:7000
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## 📚 Endpoints Principais da API

### **Autenticação**
- `POST /api/auth/login` - Login de usuário
- `POST /api/auth/register` - Registro de novo usuário

### **Chamados (Tickets)**
- `GET /api/ticket` - Listar todos os chamados
- `GET /api/ticket/{id}` - Buscar chamado por ID
- `POST /api/ticket` - Criar novo chamado
- `PUT /api/ticket/{id}` - Atualizar chamado
- `DELETE /api/ticket/{id}` - Excluir chamado (soft delete)

### **Empresas (Companies)**
- `GET /api/company` - Listar empresas
- `GET /api/company/{id}` - Buscar empresa por ID
- `POST /api/company` - Criar empresa
- `PUT /api/company/{id}` - Atualizar empresa

### **Usuários**
- `GET /api/user` - Listar usuários
- `GET /api/user/{id}` - Buscar usuário por ID
- `POST /api/user` - Criar usuário
- `PUT /api/user/{id}` - Atualizar usuário

> **📖 Documentação completa:** Acesse o Swagger em `https://localhost:5246/swagger` com a API rodando.

---

## 🛠️ Comandos Úteis

### **Backend**

```bash
# Restaurar dependências
dotnet restore

# Compilar o projeto
dotnet build

# Executar testes (se houver)
dotnet test

# Criar nova migration
dotnet ef migrations add NomeDaMigration

# Aplicar migrations
dotnet ef database update

# Reverter última migration
dotnet ef migrations remove

# Gerar script SQL das migrations
dotnet ef migrations script

# Limpar build
dotnet clean
```

### **Frontend**

```bash
# Instalar dependências
npm install

# Executar em desenvolvimento
npm run dev

# Build para produção
npm run build

# Preview da build de produção
npm run preview

# Linting
npm run lint

# Build para desenvolvimento
npm run build:dev
```

---

## 📁 Variáveis de Ambiente

### **Backend - appsettings.Development.json**

```json
{
  "connectionstrings": {
    "mysql": {
      "defaultconnection": "Server=localhost;Port=3306;Database=CallManagerDb;Uid=master;Pwd=q1w2e3r4;"
    }
  },
  "AppSettings": {
    "SecretKey": "sua-chave-secreta-jwt-aqui-minimo-32-caracteres",
    "Issuer": "CallManagerApi",
    "Audience": "CallManagerApi"
  }
}
```

### **Frontend - Configuração da API**

Os serviços em `src/services/` devem apontar para a URL correta da API:

```typescript
const API_URL = 'https://localhost:7000/api';
```

---

## 🧪 Testes

### **Backend**

_(Seção reservada para testes unitários e de integração quando implementados)_

```bash
dotnet test
```

### **Frontend**

_(Seção reservada para testes com Jest/Vitest quando implementados)_

```bash
npm run test
```

---

## 🤝 Boas Práticas Implementadas

- ✅ **Clean Architecture** - Separação clara de responsabilidades
- ✅ **SOLID Principles** - Código manutenível e extensível
- ✅ **Repository Pattern** - Abstração da camada de dados
- ✅ **Dependency Injection** - Baixo acoplamento
- ✅ **DTO Pattern** - Transferência segura de dados
- ✅ **Soft Delete** - Exclusão lógica de registros
- ✅ **Auditoria** - Rastreamento de criação, modificação e exclusão
- ✅ **Validação** - Validação de dados no backend e frontend
- ✅ **Tratamento de Erros** - Respostas consistentes da API
- ✅ **Logging** - Registro de eventos e erros
- ✅ **Autenticação JWT** - Segurança com tokens
- ✅ **CORS Configurado** - Comunicação segura entre frontend e backend

---

## 📝 Convenções de Código

### **Backend (C#)**

- PascalCase para classes, métodos e propriedades públicas
- camelCase para variáveis locais e parâmetros
- Prefixo `I` para interfaces
- Sufixos: `Service`, `Repository`, `Controller`, `Dto`
- Uso de `async/await` para operações assíncronas

### **Frontend (TypeScript/React)**

- PascalCase para componentes React
- camelCase para funções, variáveis e propriedades
- kebab-case para nomes de arquivos CSS
- Hooks customizados iniciam com `use`
- Componentes de UI em `components/ui/`
- Páginas em `pages/`
- Serviços em `services/`

---

## 🐛 Troubleshooting

### **Erro de conexão com MySQL**

**Sintoma:** `Unable to connect to any of the specified MySQL hosts`

**Solução:**
1. Verifique se o MySQL está rodando: `mysql -u root -p`
2. Confirme o usuário e senha na connection string
3. Verifique a porta (padrão: 3306)
4. Teste a conexão com MySQL Workbench

### **Erro ao aplicar migrations**

**Sintoma:** `No migrations found`

**Solução:**
1. Execute na pasta correta (CallManager.WebApi)
2. Verifique se o projeto de Startup está correto
3. Tente: `dotnet ef migrations add Initial`

### **CORS Error no Frontend**

**Sintoma:** `Access to XMLHttpRequest blocked by CORS policy`

**Solução:**
1. Verifique se o backend está rodando
2. Confirme a configuração de CORS no `Program.cs`
3. Verifique a URL da API nos serviços do frontend

### **Erro 401 Unauthorized**

**Sintoma:** Requisições retornam 401 mesmo com token

**Solução:**
1. Verifique se o token está sendo enviado no header
2. Confirme se o token não expirou
3. Verifique a SecretKey no appsettings.json

---

## 👨‍💻 Desenvolvido por

**Desenvolvedor Full-Stack Pleno**

---

## 📄 Licença

Este projeto é proprietário e confidencial. Todos os direitos reservados.

---


