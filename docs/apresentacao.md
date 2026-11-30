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
duplicadas no banco. A interface lista horários livres, mas duas requisições podem escolher o mesmo horário antes da gravação. O índice resolve esse conflito no banco e o servidor informa o
conflito ao usuário.

## Próximo passo — 20 segundos

Evoluir o acesso de sistemas parceiros para autenticação por token e ampliar
os testes automatizados das regras de agendamento.

## Preparação para a demonstração

Abra o Codespace da branch de publicação e confira os serviços com
`docker compose ps`. Na aba **Ports**, verifique se a porta 8080 está pública.
Abra o link em janela anônima. Se aparecer o aviso do GitHub Codespaces,
clique em **Continue** e entre na aplicação com a conta de demonstração da
recepção. Use um paciente fictício, escolha um horário livre e consulte a
agenda na mesma data do agendamento.

## Texto para o Classroom

Repositório — https://github.com/danielrojasfacu/uninove-2026-2-clinica-vida

Aplicação publicada — https://probable-waddle-775j6rxjvjjp2rqgj-8080.app.github.dev

Funcionalidade demonstrada: agendamento de uma consulta pela recepção, da
escolha de especialidade, médico e horário até a confirmação e a conferência
na agenda.

Publique o texto após a apresentação e com o Codespace em execução.
