# Clínica Vida+

Aplicação de agendamento para uma clínica multiespecialidades. O sistema
reúne cadastro de pacientes, agenda da recepção, histórico e API de
consultas, com ASP.NET Core MVC, Entity Framework Core e MySQL.

## Publicação

Aplicação publicada: https://probable-waddle-775j6rxjvjjp2rqgj-8080.app.github.dev

Para executar com Docker, crie um arquivo `.env` local com as variáveis
`MYSQL_ROOT_PASSWORD`, `MYSQL_PASSWORD`, `CONNECTION_STRING` e
`SEED_RECEPCAO_SENHA`. A connection string deve usar `server=db`, banco
`clinicavida`, usuário `clinica` e a mesma senha de `MYSQL_PASSWORD`.
Execute docker compose up -d --build e abra http://localhost:8080.
A aplicação aplica as migrations ao iniciar. Para Codespaces, abra a branch de deploy,
crie o `.env` no ambiente, inicie o Compose e torne a porta 8080 pública.
A URL só responde enquanto o Codespace e os contêineres estão ativos.
Em uma janela anônima, clique em **Continue** se o Codespaces mostrar o aviso
de acesso à porta pública. Em seguida, use o login da aplicação.

- [x] Imagens compiladas e serviços web e banco iniciados.
- [x] Porta 8080 pública e página inicial acessível sem login do GitHub.
- [x] Login, validação de CPF, cadastro, agendamento e API validados no Chromium pela URL pública. O login e a API passaram em cinco sessões anônimas independentes.
- [x] Banco com 4 especialidades, 4 médicos, 5 pacientes e 8 consultas fictícias. Os dados foram preservados após recriar os contêineres.

## Usuários de demonstração

| Perfil | Usuário |
| --- | --- |
| Recepção | `recepcao@clinicavida.local` |
| Médico | `medico@clinicavida.local` |

As senhas de demonstração são configuradas fora do repositório no `.env` do Codespace.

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

| Verbo | Rota | Operação | Sucesso | Outras falhas |
| --- | --- | --- | --- | --- |
| GET | `/api/consultas` | Lista a agenda, com filtros `data` e `medicoId` | 200 | 400 |
| GET | `/api/consultas/{id}` | Exibe uma consulta | 200 | 404 |
| POST | `/api/consultas` | Agenda uma consulta | 201 e `Location` | 400, 409 |
| PUT | `/api/consultas/{id}` | Altera uma consulta | 204 | 400, 404, 409 |
| DELETE | `/api/consultas/{id}` | Remove uma consulta | 204 | 404 |

Para testar com REST Client, abra `ClinicaVida.Web/ClinicaVida.http`. Ajuste
`host` para a URL HTTPS informada por `dotnet run --launch-profile https`,
selecione IDs de paciente e médico que existam no banco e informe o cookie
da sua sessão apenas na cópia local. Execute a requisição `criarConsulta`
antes das chamadas de consulta, alteração e exclusão do item. Essas três
chamadas usam o cabeçalho `Location` da criação.

## Aula 18 — Interface responsiva

As capturas usam o mesmo cadastro fictício e a mesma largura de tela.
Veja a tela de pacientes [antes](docs/aula18/pacientes-antes.png) e
[depois](docs/aula18/pacientes-depois.png) da atualização do layout.

No Chrome, a grade do corpo clínico apresentou uma coluna a 360 px, duas a
768 px e três a 1280 px. As telas do laboratório foram conferidas nessas
larguras, incluindo o menu móvel, o formulário de pacientes e as duas
etapas do agendamento.

## Aula 20 — Apresentação

O [roteiro de cinco minutos](docs/apresentacao.md) inclui o passo a passo da demonstração e o texto da entrega no Classroom.
