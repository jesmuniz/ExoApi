
# ExoApi

API REST desenvolvida em C# com ASP.NET Core para gerenciamento de projetos, utilizando SQL Server como banco de dados e autenticação JWT (JSON Web Token).

## Objetivo

O ExoApi tem como objetivo permitir o cadastro e o gerenciamento de projetos por usuários autenticados, garantindo que cada usuário tenha acesso somente aos seus próprios projetos.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT (JSON Web Token)
- Swagger / OpenAPI
- Visual Studio Code

## Arquitetura do projeto

O projeto utiliza uma arquitetura em camadas para organizar as responsabilidades e facilitar a manutenção do código:

- **Controllers:** recebem as requisições HTTP e retornam as respostas da API.
- **Services:** concentram a lógica de negócio da aplicação.
- **Repositories:** realizam o acesso e a manipulação dos dados.
- **Models:** representam as entidades do sistema.
- **DTOs:** definem os dados recebidos e enviados pelas requisições.
- **Data:** contém o contexto de acesso ao banco de dados.
- **Middlewares:** realizam o tratamento global de exceções.

### Estrutura de pastas

```text
ExoApi/
├── Controllers/
├── Data/
├── DTOs/
├── Middlewares/
├── Models/
├── Repositories/
├── Services/
├── Program.cs
├── appsettings.json
├── db.sql
└── README.md
```

## Funcionalidades

- Cadastro de usuários.
- Autenticação de usuários com JWT.
- Geração de token de acesso.
- Cadastro de projetos.
- Listagem dos projetos do usuário autenticado.
- Consulta de projetos por identificador.
- Atualização completa de projetos (PUT).
- Atualização parcial de projetos (PATCH).
- Exclusão de projetos (DELETE).
- Restrição de acesso aos projetos por usuário autenticado.
- Validação dos dados recebidos.
- Verificação de e-mails duplicados no cadastro.
- Tratamento global de exceções.
- Documentação dos endpoints com Swagger.

### Controle de acesso aos projetos

A API utiliza autenticação JWT e controle de propriedade dos recursos.

Cada projeto é associado ao usuário responsável por meio do campo `UsuarioId`.

Nas operações de consulta, atualização e exclusão, a API verifica se o projeto pertence ao usuário autenticado.

Dessa forma, um usuário não consegue acessar, atualizar ou excluir projetos pertencentes a outras contas.

## Configuração do ambiente

### Pré-requisitos

- .NET 10 SDK
- SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio Code

### 1. Clonar o repositório

```bash
git clone https://github.com/jesmuniz/ExoApi
cd ExoApi
```

### 2. Criar o banco de dados

Execute o arquivo `db.sql` no SQL Server Management Studio.

O script cria o banco de dados `ExoApi` e as tabelas necessárias para o funcionamento da API.

### 3. Configurar a conexão com o banco de dados

No arquivo `appsettings.json`, ajuste a connection string de acordo com a configuração da sua instalação do SQL Server.

Verifique principalmente:

- Nome ou instância do servidor.
- Nome do banco de dados (`ExoApi`).
- Tipo de autenticação utilizado.
- Demais parâmetros necessários para estabelecer a conexão.

### 4. Configurar a chave JWT

Na pasta do projeto, execute os comandos:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_SECRETA"
```

Substitua `SUA_CHAVE_SECRETA` por uma chave aleatória e segura, conforme os requisitos de configuração da aplicação.

A chave JWT deve permanecer protegida e não deve ser publicada no GitHub.

### 5. Restaurar as dependências

```bash
dotnet restore
```

### 6. Executar a aplicação

```bash
dotnet run
```

Após iniciar a aplicação, utilize a URL informada no terminal para acessar a API.

## Endpoints

### Usuários

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Usuarios` | Cadastra um novo usuário. |
| POST | `/api/Usuarios/login` | Autentica o usuário e gera um token JWT. |

### Projetos

Todos os endpoints de projetos exigem autenticação JWT.

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Projetos` | Lista os projetos do usuário autenticado. |
| GET | `/api/Projetos/{id}` | Consulta um projeto pelo identificador. |
| POST | `/api/Projetos` | Cadastra um novo projeto. |
| PUT | `/api/Projetos/{id}` | Atualiza todos os dados de um projeto existente. |
| PATCH | `/api/Projetos/{id}` | Atualiza parcialmente os dados de um projeto. |
| DELETE | `/api/Projetos/{id}` | Exclui um projeto existente. |

### Exemplo de cadastro de projeto

Requisição:

```http
POST /api/Projetos
```

Corpo da requisição:

```json
{
  "nome": "Projeto Exemplo",
  "descricao": "Exemplo de cadastro de projeto.",
  "dataInicio": "2026-12-14",
  "dataFim": "2027-01-30",
  "status": "Planejado"
}
```

A API associa automaticamente o projeto ao usuário autenticado, sem necessidade de informar o `UsuarioId` na requisição.

Resposta esperada: `201 Created`.

## Autenticação

A API utiliza JWT (JSON Web Token) para autenticar os usuários e proteger os endpoints de gerenciamento de projetos.

Para acessar os endpoints protegidos:

1. Realize o cadastro de usuário pelo endpoint `POST /api/Usuarios`.
2. Realize o login pelo endpoint `POST /api/Usuarios/login`.
3. Copie o token JWT retornado pela autenticação.
4. No Swagger, clique em **Authorize**.
5. Informe o token JWT no campo de autenticação.
6. Execute os endpoints protegidos.

Cada usuário pode consultar e manipular somente os projetos vinculados à sua própria conta.

## Principais códigos de resposta HTTP

| Código | Descrição |
|---|---|
| 200 | Requisição realizada com sucesso. |
| 201 | Recurso criado com sucesso. |
| 204 | Operação realizada com sucesso, sem conteúdo na resposta. |
| 400 | Dados inválidos ou requisição malformada. |
| 401 | Usuário não autenticado ou credenciais inválidas. |
| 404 | Projeto não encontrado ou sem permissão de acesso. |
| 409 | Conflito, como tentativa de cadastro com e-mail já existente. |
| 500 | Erro interno do servidor. |

## Documentação da API

A documentação interativa dos endpoints é disponibilizada pelo Swagger, permitindo visualizar e testar as operações da API.

Endereço local:

```text
http://localhost:5142/swagger/index.html
```

A porta pode variar conforme a configuração de execução da aplicação.

## Banco de dados

O banco de dados utiliza duas tabelas principais:

- **Usuarios:** armazena os dados dos usuários e suas senhas protegidas por hash.
- **Projetos:** armazena os projetos e o identificador do usuário responsável.

As tabelas possuem um relacionamento por meio da chave estrangeira `UsuarioId`, permitindo associar cada projeto ao seu respectivo usuário.

## Testes realizados

Foram realizados testes funcionais utilizando o Swagger para verificar as principais operações e os mecanismos de segurança da API.

Entre os cenários testados estão:

- Cadastro e autenticação de usuários.
- Geração e utilização de tokens JWT.
- Cadastro, consulta, atualização e exclusão de projetos.
- Atualização completa utilizando PUT.
- Atualização parcial utilizando PATCH.
- Validação de dados obrigatórios.
- Tratamento de e-mails duplicados.
- Rejeição de credenciais incorretas.
- Bloqueio de requisições sem autenticação.
- Isolamento de projetos entre usuários diferentes.
- Tratamento de recursos não encontrados.

## Evidências

O projeto contém capturas de tela que documentam a configuração do Swagger e os testes funcionais realizados na API.

As evidências estão organizadas da seguinte forma:

- **Evidencias/Swagger:** documentação dos endpoints, métodos HTTP, parâmetros e operações disponíveis na API.
- **Evidencias/Testes:** registros dos testes de cadastro e autenticação de usuários, operações CRUD de projetos, validações, respostas HTTP e controle de acesso por usuário.

Algumas evidências são compostas por duas imagens identificadas como `(1)` e `(2)`, correspondentes a diferentes partes da mesma execução.

As capturas foram organizadas em sequência numérica para facilitar a consulta e a verificação do funcionamento da API.

## Autora

Projeto desenvolvido como atividade individual do curso de Desenvolvedor Back-End do SENAI.
