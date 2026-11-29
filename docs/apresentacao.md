# Roteiro de apresentação — Clínica Vida+

## Problema — 40 segundos

A clínica precisava substituir anotações em papel e ligações telefônicas por
uma agenda compartilhada, com controle de pacientes, profissionais e horários.

## Demonstração — 2 minutos

1. Abrir a aplicação publicada e entrar com o perfil da recepção.
2. Mostrar o cadastro de pacientes e selecionar um paciente fictício.
3. Escolher especialidade, médico, data e horário e confirmar o agendamento.
4. Mostrar a consulta na agenda e o histórico do paciente.

## Arquitetura — 1 minuto

As telas usam ASP.NET Core MVC. Controllers recebem as requisições, Models
representam os dados e Views Razor montam as páginas. O Entity Framework Core
acessa o MySQL. O Identity cuida do login e dos perfis. A API expõe consultas
em JSON para clientes autenticados.

## Decisão técnica — 1 minuto

O índice único de médico, data e horário protege a agenda contra reservas
duplicadas no banco. O servidor também verifica a disponibilidade e informa o
conflito ao usuário.

## Próximo passo — 20 segundos

Evoluir o acesso de sistemas parceiros para autenticação por token e ampliar
os testes automatizados das regras de agendamento.
