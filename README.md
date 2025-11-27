# Plataforma EAD - Sistema de Matrículas

Sistema completo de gerenciamento de matrículas de alunos em cursos para uma plataforma EAD (Educação a Distância), desenvolvido com **ASP.NET Core MVC**, **Entity Framework Core** e **PostgreSQL**.

## Características Principais

### Modelo de Dados N:N com Carga
- **Relacionamento Muitos-para-Muitos** entre Alunos e Cursos
- **Entidade de Junção Explícita** (Matrícula) com dados adicionais:
  - Data da matrícula (UTC)
  - Preço pago
  - Status (Ativo, Concluído, Cancelado)
  - Progresso (0-100%)
  - Nota final (0-10)

### Entidades

#### Aluno
- Id (PK)
- Nome (obrigatório)
- Email (único, opcional)
- Telefone (opcional)

#### Curso
- Id (PK)
- Título (obrigatório)
- Descrição (opcional)
- Preço Base (decimal 18,2)
- Carga Horária (int)

#### Matrícula
- **Chave Composta**: AlunoId + CursoId
- Data (timestamp with time zone - UTC)
- Preço Pago (decimal 18,2)
- Status (enum: Ativo, Concluído, Cancelado)
- Progresso (0-100%)
- Nota Final (0-10, opcional)

## Tecnologias Utilizadas

- **ASP.NET Core 9.0 MVC**
- **Entity Framework Core 9.0**
- **Npgsql.EntityFrameworkCore.PostgreSQL 9.0.4**
- **PostgreSQL** (banco de dados)
- **Bootstrap 5** (interface)
- **Font Awesome 6** (ícones)

## Configurações do EF Core

### Mapeamento com Fluent API

```csharp
// Chave composta
entity.HasKey(m => new { m.AlunoId, m.CursoId });

// Precisão decimal para valores monetários
entity.Property(m => m.PrecoPago).HasPrecision(18, 2);

// Timestamp UTC (timestamp with time zone no PostgreSQL)
entity.Property(m => m.Data).HasColumnType("timestamp with time zone");

// DeleteBehavior.Restrict para não apagar registros com histórico
entity.HasOne(m => m.Aluno)
    .WithMany(a => a.Matriculas)
    .HasForeignKey(m => m.AlunoId)
    .OnDelete(DeleteBehavior.Restrict);
```

### Tratamento de Data/Hora

- **Armazenamento**: UTC (`timestamp with time zone`)
- **Salvamento**: `DateTime.UtcNow`
- **Exibição**: `.ToLocalTime()` para conversão ao timezone local

## Funcionalidades

### CRUD Completo

**Alunos**
- Criar, Editar, Excluir, Listar e Detalhes
- Busca por nome ou email
- Validação de email único
- Proteção: não permite excluir aluno com matrículas

**Cursos**
- Criar, Editar, Excluir, Listar e Detalhes
- Busca por título ou descrição
- Validações de preço e carga horária
- Proteção: não permite excluir curso com matrículas

**Matrículas**
- Criar matrícula selecionando múltiplos cursos
- Editar informações de matrícula individual
- Excluir matrícula
- Listagem com status visual (badges e progress bar)

### Validações de Negócio

**Preços**
- PreçoPago ≥ 0
- Formato decimal com 2 casas

**Progresso**
- Valor entre 0 e 100
- Exibição com barra de progresso visual

**Nota Final**
- Valor entre 0 e 10 (opcional)
- Formato decimal com 2 casas

**Status**
- **Regra crítica**: Para marcar como "Concluído", o progresso DEVE ser 100%
- Validação no servidor (controller)
- Feedback visual para o usuário

**Seleção de Cursos**
- Não permite criar matrícula sem selecionar cursos
- Verifica duplicidade de matrícula (aluno + curso)

## Como Executar

### 1. Pré-requisitos

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)
- [PostgreSQL 12+](https://www.postgresql.org/download/)

### 2. Configurar Banco de Dados

Edite o arquivo `appsettings.json` com suas credenciais PostgreSQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=plataforma_ead;Username=postgres;Password=sua_senha"
  }
}
```

### 3. Criar o Banco de Dados

```powershell
cd PlataformaEAD
dotnet ef database update
```

### 4. Executar a Aplicação

```powershell
dotnet run
```

Acesse: `https://localhost:5001` ou `http://localhost:5000`

## 📁 Estrutura do Projeto

```
PlataformaEAD/
├── Controllers/
│   ├── AlunosController.cs
│   ├── CursosController.cs
│   ├── MatriculasController.cs
│   └── HomeController.cs
├── Models/
│   ├── Aluno.cs
│   ├── Curso.cs
│   ├── Matricula.cs
│   └── ViewModels/
│       └── MatriculaViewModel.cs
├── Views/
│   ├── Alunos/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   ├── Cursos/
│   │   └── (mesma estrutura)
│   ├── Matriculas/
│   │   └── (mesma estrutura)
│   ├── Home/
│   │   └── Index.cshtml
│   └── Shared/
│       └── _Layout.cshtml
├── Data/
│   └── ApplicationDbContext.cs
├── Migrations/
├── Program.cs
└── appsettings.json
```

## Interface do Usuário

- **Bootstrap 5** para design responsivo
- **Font Awesome 6** para ícones consistentes
- **Alerts contextuais** (sucesso, erro, info)
- **Badges coloridos** para status de matrícula
- **Progress bars** para visualização de progresso
- **Formulários validados** com feedback em tempo real
- **Busca integrada** em listagens

## Segurança e Integridade

- **Anti-Forgery Tokens** em todos os formulários
- **Validação server-side** de todos os dados
- **DeleteBehavior.Restrict** para preservar histórico
- **Validação de chave única** em emails
- **Validação de duplicidade** em matrículas

## Decisões Técnicas

### Por que UTC?
- Timestamps armazenados em UTC (`timestamp with time zone`)
- Permite aplicação funcionar em múltiplos fusos horários
- Conversão para hora local apenas na apresentação

### Por que DeleteBehavior.Restrict?
- Preserva integridade dos dados históricos
- Impede exclusão acidental de registros com dependências
- Garante rastreabilidade de matrículas antigas

### Por que Chave Composta?
- Relacionamento N:N natural (aluno + curso)
- Performance otimizada para consultas
- Garante unicidade da matrícula

## Testando a Aplicação

### Fluxo de Teste Recomendado

1. **Criar alguns alunos** (mínimo 3)
2. **Criar alguns cursos** (mínimo 3)
3. **Criar matrículas**:
   - Selecione um aluno
   - Selecione múltiplos cursos
   - Defina preço, progresso, status
4. **Testar validações**:
   - Tente marcar como "Concluído" sem progresso 100%
   - Tente criar matrícula duplicada
   - Tente excluir aluno/curso com matrículas
5. **Testar edição**:
   - Alterar progresso e status
   - Adicionar nota final

## Notas de Implementação

### Formato de Data
- **Banco**: `timestamp with time zone` (UTC)
- **C#**: `DateTime.UtcNow`
- **Exibição**: `ToLocalTime()` + formato brasileiro

### Formato Monetário
- **Banco**: `decimal(18,2)`
- **C#**: `decimal` com `[Column(TypeName = "decimal(18,2)")]`
- **Exibição**: `.ToString("C")` (formato de moeda local)

### Enum Status
- **Armazenamento**: String no banco (`.HasConversion<string>()`)
- **C#**: `enum StatusMatricula`
- **View**: `Html.GetEnumSelectList<StatusMatricula>()`

## Contribuindo

Este é um projeto educacional. Sinta-se livre para:
- Clonar e modificar
- Adicionar novas funcionalidades
- Melhorar a interface
- Implementar autenticação
- Adicionar relatórios

## Licença

Projeto de estudo - uso livre para fins educacionais.

---

**Desenvolvido com ASP.NET Core MVC + EF Core + PostgreSQL**
