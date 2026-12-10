# ExoApi

API para cadastro e gerenciamento de projetos, feita em ASP.NET Core com Entity Framework, SQL Server, JWT e Swagger.

## Como rodar

1. Executar o script `database/db.sql` no SQL Server.
2. Conferir a connection string no `appsettings.json`.
3. Abrir o `ExoApi.sln` no Visual Studio e executar. O Swagger abre em `/swagger`.

## Endpoints

- `POST /api/Login` - gera o token
- `GET /api/Projetos` - lista os projetos
- `GET /api/Projetos/{id}` - busca um projeto
- `POST /api/Projetos` - cadastra (precisa de login)
- `PUT /api/Projetos/{id}` - atualiza (precisa de login)
- `DELETE /api/Projetos/{id}` - exclui (somente administrador)

Usuários para teste: `admin@email.com` / `1234` (administrador) e `comum@email.com` / `1234`.
