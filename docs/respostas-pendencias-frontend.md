# Mudanças da API para o front-end (23/12/2026)

## Endereços de produção

Sistema: `https://sistema.aliance.app.br`. API: `https://api.aliance.app.br/api/v1`. Trocar o endereço antigo (`api.aliance.com.br`) em `src/infrastructure/config/api.ts` e no `.env.example`.

## Cadastro de novas igrejas (público, gratuito)

`POST /cadastro`, sem token: `{ nomeIgreja, telefone?, nomeResponsavel, email }` → `{ emailEnviado }`.

1. Criar a tela pública (sugestão: `/cadastro`), com link "Cadastre sua igreja" na tela de entrada. Não há plano, cobrança nem período de teste.
2. Com `emailEnviado: true`, mostrar "Enviamos um link para {email}. Abra-o para criar a sua senha." O link leva a `/definir-senha`, a mesma tela do convite; depois é só entrar. A pessoa vira Administrador da igreja, que já nasce com a congregação Sede.
3. Com `emailEnviado: false`, o cadastro foi gravado, mas o e-mail não saiu. Oferecer "Enviar de novo", que repete o mesmo `POST` (não duplica a igreja).
4. Se o e-mail já tiver conta, a resposta é a mesma e a orientação vai por e-mail. Não diga na tela que o e-mail já existe.

Erros: 400 (campo inválido ou nome com link), 403 (enviado com token de quem está logado), 409 (envio duplo), 429 (mais de 5 cadastros em 10 minutos do mesmo IP).

Na lista de igrejas do SuperAdmin, `acessoAtivado: false` indica um cadastro em que ninguém criou a senha ainda.

# Respostas às pendências do front-end

Os 23 itens de `PENDENCIAS_BACKEND.md` foram atendidos na API. Sem migration nova. Abaixo, o que muda no contrato e o que o front pode simplificar.

## Respostas que mudaram de formato

| Endpoint | Antes | Agora |
|---|---|---|
| `PUT /auth/me/senha` | `true` | `LoginResponse` com novos tokens: guarde-os e remova o novo login automático (item 23) |
| `DELETE /escalas/{id}` | `true` | `AvisoEscala` (abaixo) |

`AvisoEscala` = `{ notificados, semEmail: string[], falhasEnvio, falhas: string[] }`. É o mesmo formato de `POST /escalas/{id}/publicar`, que ganhou `falhas` (nomes de quem não recebeu).

## Endpoints novos

| Item | Endpoint | Observação |
|---|---|---|
| 3 | `GET /membros/{id}/escalas?de&ate` | Padrão: hoje + 60 dias. Uma linha por função, com `status` (inclui rascunhos), `confirmacao`, `motivoRecusa` e `cultoStatus` |
| 4 | `POST /escalas/{id}/reenviar` | `{ membroId }` reenvia para a pessoa; sem corpo, para todos com `notificadoEm` nulo. Devolve `AvisoEscala` |
| 12 | `GET /musicas/tags?incluirInativas` | `string[]` em ordem alfabética |
| 16 | `DELETE /ebd/periodos/{id}`, `/ebd/periodos/{id}/licoes/{licaoId}`, `/ebd/aulas/{id}` | Só gestão. Período e lição são recusados (400) se houver aula ligada. Excluir a lição devolve o período; os outros, `true` |
| 20 | `POST /comunicados/previa` | `{ destino, destinoId, incluirCongregados, incluirVisitantes }` → `{ destinatarios, mensagens, semEmail, emailsRepetidos }` |

## Campos novos

| Item | Onde | Campo |
|---|---|---|
| 4 | itens de `EscalaResponse` | `temEmail`; `notificadoEm` só é preenchido quando o envio dá certo |
| 4, 6 | `EscalaResponse` | `aviso` (`AvisoEscala` ou nulo): resultado do e-mail disparado ao incluir, remover ou mudar a data |
| 5 | escalas (lista, detalhe, minhas) | `cultoStatus` (nulo se a escala não é de culto) |
| 7 | `EscalaResponse` | `congregacaoId` |
| 10 | músicas do repertório | `ativa` |
| 14 | corpo de `POST /ebd/classes/{id}/alunos` | `data` opcional (matrícula retroativa; não pode ser futura) |
| 17 | classes do relatório do domingo | `congregacaoId`, `congregacao` |
| 19 | resposta de `POST /usuarios` | `conviteEnviado` (nulo quando a senha é informada) |
| 21 | resposta de `POST /comunicados` | `emailsRepetidos`; a soma com enviados, falhas e sem e-mail dá `destinatarios` |

## Comportamento

- **1. Datas**: campos de auditoria saem com `Z`. `inicio`/`fim` de culto e `inicio` de escala continuam sem fuso (horário de Brasília).
- **2. Validação**: mensagens em português; `target` já vem como no JSON (`sexo`, `endereco.cep`), sem `$.` nem `request`.
- **5. Culto cancelado**: publicar, reenviar e incluir pessoas são recusados. O lembrete automático da véspera também não sai mais.
- **Cancelar culto**: `POST /cultos/{id}/cancelar` avisa por e-mail a equipe das escalas publicadas (menos quem recusou) e devolve o resultado em `avisoEscalas` (`AvisoEscala` ou nulo). O motivo não vai no e-mail. Ao reabrir o culto, nenhum e-mail sai: as respostas voltam para `Pendente` e `notificadoEm` fica nulo; use `POST /escalas/{id}/reenviar` (ou publicar de novo) para convocar a equipe outra vez.
- **6. Mudanças na escala**: numa escala publicada e futura, mudar data ou culto volta todas as respostas para `Pendente` e envia e-mail pedindo nova confirmação. Vale também quando o horário muda pelo `PUT /cultos/{id}` (nesse caso a resposta do culto não traz o aviso: veja `notificadoEm` na escala). Excluir a escala ou tirar alguém avisa quem não tinha recusado. O aviso "combine por fora" pode sair, menos para quem está em `semEmail` ou `falhas`.
- **7, 8, 18, 22. Usuário restrito a uma congregação**: recebe 403, antes de gravar, ao abrir ou editar escala de culto de outra congregação, editar ou desativar ministério da igreja toda, administrar usuários de fora da sua congregação (ou sem congregação) e criar congregação.
- **9. Cifra**: mantém os espaços do começo.
- **10. Música inativa**: pode continuar no culto em que já estava; em outro culto é recusada.
- **11. Alertas**: vêm também no `GET` do repertório e distinguem "foi tocada" de "está programada".
- **13. Links**: só `http` e `https` (vale também para o logo da igreja).
- **14 e 15. EBD**: a frequência conta aulas anteriores à matrícula se o aluno estiver na chamada. Matriculados, ausentes e percentual usam as matrículas vigentes na data da aula mais quem está na chamada, então não passam de 100%.
- **21. E-mail dividido**: a mensagem sai uma vez só e cumprimenta todos ("Olá, Ana e Davi!").
