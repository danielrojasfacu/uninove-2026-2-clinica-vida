# Clínica Vida+

Sistema de agendamento de consultas médicas, construído ao longo do semestre da
disciplina Desenvolvimento Web, na Uninove. Este é o repositório-esqueleto: o
aluno faz um fork deste projeto na Aula 01 e o evolui, aula após aula, até a
aplicação completa entregue na Aula 20. O enunciado completo do case está em
[`docs/CASE.md`](docs/CASE.md).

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
