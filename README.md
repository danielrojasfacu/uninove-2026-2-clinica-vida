# Clínica Vida+

Sistema de agendamento de consultas médicas, construído ao longo do semestre da
disciplina Desenvolvimento Web, na Uninove. A aplicação reúne cadastro de
pacientes, agendamento, agenda, autenticação por perfil e API de consultas,
usando ASP.NET Core MVC, Entity Framework Core e MySQL. O enunciado do case está em
[`docs/CASE.md`](docs/CASE.md).

Aplicação publicada: https://probable-waddle-775j6rxjvjjp2rqgj-8080.app.github.dev

A URL responde enquanto o Codespace e os contêineres estiverem em execução.

## Identificação

- Nome completo: Daniel Andre Rojas Elgueta
- RA: 925110230
- Turma: quinta-feira
- O que espero aprender: espero aprender muito.

## Ambiente .NET

- SDK: 10.0.404
- Executar: `cd ClinicaVida.Web` e depois `dotnet watch run`.

## Banco de dados local

O projeto usa MySQL e Pomelo 9 com EF Core 9 no .NET 10. A configuração padrão
aponta para `127.0.0.1:3307`, banco `clinicavida` e usuário `clinicaapp`.
A senha é configurada fora do repositório, com `dotnet user-secrets set
"ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3307;Database=clinicavida;User=clinicaapp;Password=SUA_SENHA;"`
na pasta `ClinicaVida.Web`. Com o MySQL em execução, aplique as migrations com
`dotnet ef database update`, usando a ferramenta `dotnet-ef` da versão 9.

## API de consultas

Os endpoints exigem autenticação. Sem cookie válido, retornam 401.

| Verbo | Rota | Operação | Sucesso |
| --- | --- | --- | --- |
| GET | `/api/consultas` | Lista a agenda, com filtros `data` e `medicoId` | 200 |
| GET | `/api/consultas/{id}` | Exibe uma consulta | 200 |
| POST | `/api/consultas` | Agenda uma consulta | 201 e Location |
| PUT | `/api/consultas/{id}` | Altera uma consulta | 204 |
| DELETE | `/api/consultas/{id}` | Cancela uma consulta | 204 |

## Publicação

Aplicação publicada: https://probable-waddle-775j6rxjvjjp2rqgj-8080.app.github.dev

Para executar com Docker, crie um arquivo `.env` local com as variáveis
`MYSQL_ROOT_PASSWORD`, `MYSQL_PASSWORD`, `CONNECTION_STRING` e
`SEED_RECEPCAO_SENHA`. A connection string deve usar `server=db`, banco
`clinicavida`, usuário `clinica` e a mesma senha de `MYSQL_PASSWORD`.
Execute `docker compose up --build`. Para Codespaces, abra a branch de deploy,
crie o `.env` no ambiente, inicie o Compose e torne a porta 8080 pública.
A URL só responde enquanto o Codespace e os contêineres estão ativos.

- [x] Imagens compiladas e serviços web e banco iniciados.
- [x] Porta 8080 pública e página inicial acessível sem login do GitHub.
- [x] Login, validação de CPF, agendamento e API verificados na URL pública.
- [x] Banco com dados fictícios de demonstração.

## Usuários de demonstração

| Perfil | Usuário |
| --- | --- |
| Recepção | `recepcao@clinicavida.local` |
| Médico | `medico@clinicavida.local` |

As senhas de demonstração são configuradas fora do repositório no `.env` do Codespace.
