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
