# AgendaAPI

Bem-vindo ao repositório da AgendaAPI, uma aplicação ASP.NET Core para gerenciar compromissos. Este documento fornece uma visão geral da estrutura do projeto, instruções de instalação, execução, testes e diretrizes para contribuição.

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
├── Program.cs
│
└── obj/
    └── Debug/
        ├── net8.0/
        └── net10.0/
```

## Linguagens de Programação Usadas

- C#

## Dependências e Instruções de Instalação

### Dependências

- .NET 8.0 ou superior
- Entity Framework Core
- ASP.NET Core
- Swashbuckle.AspNetCore (para documentação Swagger)
- PostgreSQL (ou outro banco de dados compatível)

### Instruções de Instalação

1. **Clone o Repositório**

   ```bash
   git clone https://github.com/seu-usuario/AgendaAPI.git
   cd AgendaAPI
   ```

2. **Configure o Banco de Dados**

   - Atualize a string de conexão no `Program.cs` para apontar para o seu banco de dados PostgreSQL.

3. **Instale as Dependências**

   No diretório do projeto, execute:

   ```bash
   dotnet restore
   ```

## Como Rodar o Projeto e Executar Testes

### Executar o Projeto

Para iniciar a aplicação, execute:

```bash
dotnet run
```

A API estará disponível em `https://localhost:5001`.

### Executar Testes

Atualmente, não há testes automatizados configurados. Recomenda-se o uso de frameworks como xUnit ou NUnit para testes unitários e de integração.

## Explicação Detalhada dos Arquivos de Código

### Controllers/CompromissosController.cs

- **Responsabilidade**: Gerencia requisições HTTP para operações de compromissos.
- **Principais Métodos**:
  - `GetCompromissos`: Retorna uma lista paginada de compromissos.
  - `GetCompromisso`: Retorna um compromisso específico por ID.
  - `PostCompromisso`: Cria um novo compromisso.

### Data/AgendaContext.cs

- **Responsabilidade**: Configura o contexto do banco de dados usando Entity Framework Core.
- **Principais Componentes**:
  - `DbSet<Compromisso>`: Representa a tabela de compromissos.
  - `OnModelCreating`: Configurações de mapeamento de entidade.

### DTOs/CompromissoDTO.cs

- **Responsabilidade**: Define objetos de transferência de dados para compromissos.
- **Principais Classes**:
  - `CompromissoDTO`: Estrutura básica de um compromisso.
  - `CompromissoCriacaoDTO` e `CompromissoAtualizacaoDTO`: Para criação e atualização de compromissos.
  - `CompromissoRespostaDTO`: Inclui informações adicionais para respostas da API.

### Repositories/CompromissoRepository.cs

- **Responsabilidade**: Implementa operações CRUD para compromissos.
- **Principais Métodos**:
  - `GetAllAsync`: Retorna compromissos paginados.
  - `GetByIdAsync`: Busca compromisso por ID.
  - `CreateAsync`: Adiciona um novo compromisso.
  - `UpdateAsync`: Atualiza um compromisso existente.
  - `DeleteAsync`: Remove um compromisso por ID.

## Exemplos de Uso

### Criar um Novo Compromisso

```http
POST /api/compromissos
Content-Type: application/json

{
  "titulo": "Reunião de Projeto",
  "descricao": "Discussão sobre o andamento do projeto.",
  "dataHora": "2023-10-15T14:00:00",
  "local": "Sala de Reuniões 1",
  "contato": "joao@example.com"
}
```

### Obter Compromissos Paginados

```http
GET /api/compromissos?pagina=1&itensPorPagina=10
```

## Boas Práticas e Dicas para Contribuir

1. **Siga o Padrão de Código**: Mantenha o estilo de código consistente com o restante do projeto.
2. **Escreva Testes**: Sempre que possível, adicione testes para novas funcionalidades ou correções de bugs.
3. **Documente o Código**: Adicione comentários e documentação para facilitar o entendimento do código.
4. **Abra Issues**: Antes de começar a trabalhar em uma nova funcionalidade ou correção, abra uma issue para discussão.
5. **Faça Pull Requests**: Envie suas contribuições através de pull requests, descrevendo claramente as alterações feitas.

Esperamos que este README ajude você a entender e contribuir para o projeto AgendaAPI. Se tiver dúvidas ou sugestões, sinta-se à vontade para abrir uma issue ou entrar em contato.