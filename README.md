
# 🔐 DotNetApiSwaggerAuth

Este projeto é uma **API RESTful** desenvolvida com **ASP.NET Core 7** que implementa autenticação **JWT (JSON Web Token)**, endpoints protegidos com `[Authorize]`, documentação interativa via **Swagger**, e persistência de dados com **Entity Framework Core** e **SQL Server**.

Ideal para quem deseja aprender ou revisar os fundamentos de APIs seguras com .NET e entender como estruturar um backend limpo, reutilizável e escalável.

---

## 🧩 Funcionalidades

- Registro e autenticação de usuários
- Geração de tokens JWT válidos com Claims
- Validação de tokens em endpoints protegidos
- Documentação Swagger com suporte para autenticação via JWT
- Integração com banco de dados SQL Server
- Estrutura limpa com `Controllers`, `Data`, `Models` e `Services`

---

## 📁 Estrutura de Pastas

```
DotNetApiSwaggerAuth_Completo/
│
├── Controllers/         # Controladores da API (Auth, Produto, Usuario)
├── Data/                # Contexto do banco de dados (EF Core)
├── Models/              # Modelos de dados
├── Services/            # Serviços (lógica de autenticação, etc)
├── appsettings.json     # Configurações (inclui chave JWT, conexão SQL)
├── Program.cs           # Configuração da aplicação (middlewares, Swagger, JWT)
└── README.md            # Você está aqui!
```

---

## ⚙️ Como executar o projeto

### 1. Requisitos

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Alguma ferramenta para testar API (ex: Thunder Client, Postman)

---

### 2. Configuração do Banco

A conexão já está configurada em `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\SQLEXPRESS;Database=DotNetSwaggerAuthDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Você pode alterar de acordo com seu ambiente.

---

### 3. Criar o banco de dados

Abra o terminal na pasta do projeto e execute:

```bash
dotnet ef database update
```

---

### 4. Executar a API

```bash
dotnet run
```

A API estará disponível em:

```
http://localhost:5000/swagger
```

---

## 🧪 Testando a API

1. Faça o login com um usuário existente (ou crie via SQL Server).
2. Copie o token JWT retornado.
3. No Swagger, clique em **Authorize** e cole o token como:

```
Bearer SEU_TOKEN_AQUI
```

4. Agora você pode acessar os endpoints protegidos!

---

## 🧠 Minha Experiência com o Projeto

Esse projeto foi uma forma de revisar meus conhecimentos em .NET, especialmente com:

- Autenticação JWT real
- Configuração do Swagger com suporte à autorização
- Boas práticas com Services e estrutura de projeto
- Integração com SQL Server

Foi desafiador corrigir erros como `401 Unauthorized`, configurar corretamente os `Issuer` e `Audience`, entender o funcionamento do Swagger e deixar os IDs automáticos invisíveis no body.

Mas valeu muito a pena — o projeto agora está funcional, seguro e pronto para servir de base para projetos maiores!

---

## 📌 Observações

- O Swagger mostra o cadeado **fechado quando está autorizado** e **aberto quando não está autorizado**.
- Os IDs dos modelos são ocultados no Swagger para evitar que o usuário tenha que preencher isso manualmente.

---

## 📃 Licença

MIT — Sinta-se à vontade para usar e modificar!
