# Arquitetura da Clínica Vida+

## O caminho de uma requisição

```mermaid
sequenceDiagram
    participant N as Navegador do paciente
    participant D as Servidor DNS
    participant S as Servidor da Clínica Vida+
    N->>D: Consulta o endereço da clínica
    D-->>N: Retorna o endereço IP
    N->>S: Conexão TCP e TLS na porta 443
    N->>S: GET /consultas/agendar
    S-->>N: Resposta HTTP com a página
```

## Evidência do DNS

Consulta realizada para github.com em 28/11/2026:

```text
Servidor:  menuvivofibra.br
Address:  fe80::c23d:d9ff:feb2:c3c0

Não é resposta autoritativa:
Nome:    github.com
Address:  4.228.31.150
```

## Evidência do HTTP

Requisições observadas na aba Network do Chrome em 28/11/2026:

| Método | Recurso | Status |
| --- | --- | --- |
| GET | `https://github.com/dashboard` | 200 |
| GET | `https://github.githubassets.com/assets/react-is-e0b593954b4706d8.js` | 200 (cache de memória) |
| GET | `https://github.githubassets.com/assets/dark-534def0b30583f22.css` | 200 (cache de disco) |

Na lista do Network também foi observado `repositories_search?limit=10` com status 304. O método dessa requisição não ficou visível na captura.

Consultas adicionais feitas com curl para github.com na mesma data:

| Método | Recurso | Status |
| --- | --- | --- |
| GET | `/` | 200 |
| GET | `/favicon.ico` | 200 |
| GET | `/robots.txt` | 200 |
| GET | `/pagina-que-nao-existe-atividade-uni9` | 404 |

## Por que o formulário de agendamento precisa de HTTPS

O formulário de agendamento pode transmitir CPF, telefone e data de nascimento.
O HTTPS protege esses dados durante o transporte, dificultando sua leitura ou alteração por terceiros.
Ele também permite ao navegador verificar o certificado do servidor com o qual está se comunicando.
Sem essa proteção, informações enviadas em texto puro podem ser interceptadas na rede.
