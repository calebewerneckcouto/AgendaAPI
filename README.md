# AgendaAPI

Bem-vindo ao repositório da AgendaAPI, uma aplicação ASP.NET Core para gerenciar compromissos. Este documento fornece uma visão geral da estrutura do projeto, instruções de instalação, execução, testes, e diretrizes para contribuição.

## Estrutura do Projeto

```
AgendaAPI/
│
├── Controllers/
│   └── CompromissosController.cs
│
├── Data/
│   └── AgendaContext.cs
│
├── DTOs/
│   ├── CompromissoDTO.cs
│   └── PaginacaoDTO.cs
│
├── Models/
│   └── Compromisso.cs
│
├── Repositories/
│   ├── ICompromissoRepository.cs
│   └── CompromissoRepository.cs
│
├── obj/
│   └── Debug/
│       ├── net8.0/
│       └── net10.0/
│
└── Program.cs
```

## Linguagens de Programação Usadas

- C#
- ASP.NET Core

## Dependências e Instruções de Instalação

### Dependências

- .NET 8.0 ou superior
- Entity Framework Core
- PostgreSQL
- Swashbuckle.AspNetCore (para Swagger)

### Instruções de Instalação

1. **Clone o repositório:**

   ```bash
   git clone https://github.com/seu-usuario/AgendaAPI.git
   cd AgendaAPI
   ```

2. **Configure o banco de dados:**

   Certifique-se de ter um banco de dados PostgreSQL em execução e atualize a string de conexão no `Program.cs` conforme necessário.

3. **Restaurar pacotes:**

   ```bash
   dotnet restore
   ```

## Como Rodar o Projeto e Executar Testes

### Rodar o Projeto

1. **Inicie a aplicação:**

   ```bash
   dotnet run
   ```

2. **Acesse a documentação da API:**

   Abra o navegador e acesse `http://localhost:5000/swagger` para visualizar a documentação interativa da API.

### Executar Testes

Atualmente, o projeto não inclui testes automatizados. Recomenda-se adicionar testes de unidade e de integração para garantir a qualidade do código.

## Explicação Detalhada dos Arquivos de Código

### Controllers/CompromissosController.cs

- **Responsabilidade:** Gerenciar operações HTTP relacionadas a compromissos.
- **Principais Métodos:**
  - `GetCompromissos`: Retorna uma lista paginada de compromissos.
  - `GetCompromisso`: Retorna um compromisso específico por ID.
  - `PostCompromisso`: Cria um novo compromisso.

### Data/AgendaContext.cs

- **Responsabilidade:** Configurar o contexto do banco de dados usando Entity Framework Core.
- **Principais Componentes:**
  - `DbSet<Compromisso> Compromissos`: Representa a tabela de compromissos.

### DTOs/CompromissoDTO.cs

- **Responsabilidade:** Definir objetos de transferência de dados para compromissos.
- **Classes:**
  - `CompromissoDTO`: Modelo básico de compromisso.
  - `CompromissoCriacaoDTO`: Para criação de compromissos.
  - `CompromissoAtualizacaoDTO`: Para atualização de compromissos.
  - `CompromissoRespostaDTO`: Para respostas de API.

### Repositories/CompromissoRepository.cs

- **Responsabilidade:** Implementar operações de acesso a dados para compromissos.
- **Principais Métodos:**
  - `GetAllAsync`: Retorna compromissos paginados.
  - `GetByIdAsync`: Busca compromisso por ID.
  - `CreateAsync`: Adiciona novo compromisso.
  - `UpdateAsync`: Atualiza compromisso existente.
  - `DeleteAsync`: Remove compromisso por ID.

## Exemplos de Uso

### Criar um Compromisso

```http
POST /api/compromissos
Content-Type: application/json

{
  "titulo": "Reunião de Projeto",
  "descricao": "Discussão sobre o andamento do projeto.",
  "dataHora": "2023-10-15T14:00:00",
  "local": "Sala de Reuniões 1"
}
```

### Obter Compromissos Paginados

```http
GET /api/compromissos?pagina=1&itensPorPagina=10
```

## Boas Práticas e Dicas para Contribuir

1. **Siga o padrão de codificação:** Mantenha o código limpo e bem documentado.
2. **Adicione testes:** Sempre que possível, adicione testes para novas funcionalidades.
3. **Faça pull requests pequenos:** Isso facilita a revisão e a integração do código.
4. **Documente suas mudanças:** Atualize o README e a documentação do Swagger conforme necessário.

Esperamos que este guia ajude você a entender e contribuir para o projeto AgendaAPI. Se tiver dúvidas ou sugestões, sinta-se à vontade para abrir uma issue ou um pull request.