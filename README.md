
# ExoApi

API REST desenvolvida em C# com ASP.NET Core para gerenciamento de projetos, utilizando SQL Server como banco de dados e autenticação JWT.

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
- Postman
- Visual Studio Code

## Arquitetura do projeto

O projeto utiliza uma arquitetura em camadas para organizar as responsabilidades:

- **Controllers:** recebem e respondem às requisições HTTP.
- **Services:** concentram a lógica de negócio.
- **Repositories:** realizam o acesso e a manipulação dos dados.
- **Models:** representam as entidades do sistema.
- **DTOs:** definem os dados recebidos nas requisições.
- **Data:** contém o contexto de acesso ao banco de dados.
- **Middlewares:** realizam o tratamento global de exceções.

## Funcionalidades

- Cadastro de usuários.
- Autenticação com JWT.
- Cadastro de projetos.
- Consulta de projetos.
- Atualização completa de projetos (PUT).
- Atualização parcial de projetos (PATCH).
- Exclusão de projetos (DELETE).
- Restrição de acesso aos projetos por usuário autenticado.
- Tratamento global de exceções.
- Documentação dos endpoints com Swagger.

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

O script cria o banco `ExoApi` e as tabelas necessárias para o funcionamento da API.

### 3. Configurar a conexão com o banco

No arquivo `appsettings.json`, ajuste a connection string conforme a configuração do seu SQL Server.

### 4. Configurar a chave JWT

Na pasta do projeto, execute:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_SECRETA"
```

A chave JWT deve ser uma sequência aleatória e segura. Não publique essa chave no GitHub.

### 5. Restaurar as dependências

```bash
dotnet restore
```

### 6. Executar a aplicação

```bash
dotnet run
```

## Endpoints

### Usuários

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Usuarios/Criar` | Cadastra um usuário |
| POST | `/api/Usuarios/Login` | Autentica e gera um token JWT |

### Projetos

Os endpoints de projetos exigem autenticação JWT.

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Projetos` | Lista os projetos do usuário autenticado |
| GET | `/api/Projetos/{id}` | Consulta um projeto |
| POST | `/api/Projetos` | Cadastra um projeto |
| PUT | `/api/Projetos/{id}` | Atualiza um projeto |
| PATCH | `/api/Projetos/{id}` | Atualiza parcialmente um projeto |
| DELETE | `/api/Projetos/{id}` | Exclui um projeto |

## Autenticação

A API utiliza JWT para autenticar os usuários.

Para acessar os endpoints protegidos:

1. Realize o login pelo endpoint `/api/Usuarios/Login`.
2. Copie o token JWT retornado.
3. No Swagger, clique em **Authorize**.
4. Informe o token no campo de autenticação.

Cada usuário pode consultar e manipular somente os projetos vinculados à sua própria conta.

## Documentação da API

A documentação interativa é disponibilizada pelo Swagger:

```text
http://localhost:5142/swagger/index.html
```

## Banco de dados

O banco utiliza duas tabelas principais:

- **Usuarios:** armazena os dados dos usuários e suas senhas protegidas por hash.
- **Projetos:** armazena os projetos e seu respectivo usuário responsável.

## Autora

Projeto desenvolvido como atividade individual do curso de Desenvolvedor Back-End do SENAI.
