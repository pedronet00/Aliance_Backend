# Prompt: front-end do Aliance

> Cole o texto abaixo numa sessão nova do Claude Code aberta na pasta onde o front vai morar
> (sugestão: `C:\Users\pedro\source\repos\Aliance_Front`). Antes, deixe a API rodando:
> `dotnet run --project Aliance.API` em `C:\Users\pedro\source\repos\Aliance`.

---

Quero que você construa o front-end web do **Aliance**, um ERP para igrejas. O back-end já existe e está pronto. Esta pasta está vazia: comece do zero.

## Contexto

- **API**: ASP.NET Core em `C:\Users\pedro\source\repos\Aliance` (rodando em `http://localhost:5101`). O contrato completo está no OpenAPI em `http://localhost:5101/openapi/v1.json` (interface em `/scalar/v1`). **Use o OpenAPI e o código dos controllers/DTOs como fonte da verdade**: não invente campos. Se faltar algo na API para uma tela, anote numa lista de pendências do back-end em vez de contornar ou alterar o back-end.
- **Referência de arquitetura**: o front do OdonTech em `C:\Users\pedro\Desktop\Dev\OdonTech\OdonTech_Front`. Leia antes de começar, principalmente `src/infrastructure/api/apiClient.ts`, `src/application/contexts/AuthContext.tsx`, `src/App.tsx`, `src/presentation/components/Layout.tsx`, `src/utils/alerts.ts`, `src/utils/apiErrors.ts` e `src/index.css`. O Aliance deve **se parecer na organização do código**, não ser uma cópia: nada de nomes, textos, telas ou regras do OdonTech.
- **Logos** (copie para `src/assets/brand/` com nomes simples, sem espaços):
  - `C:\Users\pedro\Downloads\PNG PRETO CORTADO.png`: símbolo + "ALIANCE" em preto, horizontal (fundos claros).
  - `C:\Users\pedro\Downloads\PNG BRANCO 2 CORTADO.png`: versão horizontal clara (fundos escuros, ex.: sidebar escura e tema escuro).
  - `C:\Users\pedro\Downloads\PNG PRETO.png` / `PNG BRANCO.png`: só o símbolo (duas alianças entrelaçadas com um ramo de trigo), quadrado. Use no favicon, na sidebar recolhida e na tela de carregamento.
  Abra as imagens para conferir antes de usar. Gere o favicon a partir do símbolo.

## Stack (mesma linha do OdonTech)

React 19 + TypeScript + Vite, `react-router-dom` 7, `lucide-react` (ícones), `react-hot-toast` (avisos), `sweetalert2` (confirmações, estilizado como o app), `date-fns` (datas, locale pt-BR), `jwt-decode`. CSS próprio com variáveis (sem Tailwind e sem biblioteca de componentes), um `.css` por página/componente quando fizer sentido. Tema claro e escuro via `ThemeContext`, trocando as variáveis. ESLint configurado. Não adicione bibliotecas além dessas sem me perguntar. Para gráficos simples do painel, use SVG próprio.

## Arquitetura de pastas

```
src/
  domain/models/          tipos TypeScript dos DTOs da API e enums (como union de strings)
  infrastructure/
    config/api.ts         API_BASE_URL (dev: http://localhost:5101/api/v1; prod: https://api.aliance.app.br/api/v1)
    api/apiClient.ts      fetch com envelope, token, refresh e download de arquivo
    api/*Service.ts       um service por área (authService, membroService, contribuicaoService, cultoService...)
  application/contexts/   AuthContext (usuário, perfis, igreja ativa), ThemeContext
  application/hooks/      hooks reutilizáveis (useAsync/useFetch, usePaginacao, useDebounce...)
  presentation/
    components/           Layout, Sidebar, Topbar, componentes comuns (Modal, Tabela, Paginação, campos, EmptyState, Badge...)
    components/<modulo>/  componentes específicos de cada módulo
    pages/<modulo>/       páginas
  utils/                  alerts.ts, apiErrors.ts, formatadores (moeda, CPF, telefone, CEP, datas)
```

## Contrato da API (o essencial; confira no OpenAPI)

- **Envelope** em toda resposta JSON: `{ isSuccess, isFailure, data, errors: [{ code, message, target }] }`. Códigos: `VALIDATION`, `DOMAIN_VALIDATION`, `NOT_FOUND`, `FORBIDDEN`, `CONFLICT`, `UNAUTHORIZED`, `INTERNAL_ERROR`. Quando `target` vier preenchido, mostre o erro junto ao campo do formulário; senão, num toast. Siga o padrão de `ApiError` do OdonTech.
- **Paginação**: `PagedResult` = `{ itens, pagina, tamanhoPagina, total, totalPaginas }`; parâmetros de query `pagina` e `tamanhoPagina`.
- **Enums** trafegam como string (`"Dizimo"`, `"Pix"`, `"Membro"`, `"Sunday"`...). Mapeie cada um para um rótulo em português num único lugar.
- **Auth** (`/auth`): `POST login` → `{ accessToken, expiraEm, refreshToken, usuario }`, com `usuario` = `{ id, nome, email, perfis[], igrejaId, igrejaNome, congregacaoId, congregacaoNome, membroId }`. `POST refresh` (rotativo: o refresh token antigo deixa de valer), `POST logout`, `GET me`, `PUT me/senha`, `POST esqueci-senha`, `POST redefinir-senha`, `POST definir-senha` (convite), `POST selecionar-igreja` (só SuperAdmin; devolve novos tokens). Guarde os tokens com prefixo `@Aliance:` e implemente refresh automático com uma única promessa compartilhada, como no OdonTech.
- **Links que chegam por e-mail e caem no front**: `/redefinir-senha?email=...&token=...` e `/definir-senha?email=...&token=...` (o token já vem em Base64Url; repasse como veio).
- **Datas**: horários de culto/escala são **horário de Brasília sem fuso** (ex.: `2026-12-27T19:00:00`). Exiba e envie como estão, sem converter fuso. Campos de auditoria (`dataCriacao`, `enviadoEm`...) vêm em UTC: converta para exibir. Datas puras (`DateOnly`) são `yyyy-MM-dd`.
- **PDFs** (recibo, informe anual) vêm como arquivo binário: baixe com o header de autorização (blob) e ofereça abrir/baixar.
- **Isolamento**: a API filtra tudo pela igreja do token. O front não envia `igrejaId` em lugar nenhum.

## Perfis e acesso

Perfis: `SuperAdmin`, `Administrador`, `Secretaria`, `Tesouraria`, `Lider`. Espelhe as policies da API (veja `Aliance.API/Configurations/Policies.cs` e os `[Authorize]` de cada action) para **esconder** do menu e das telas o que o perfil não acessa. A API continua sendo quem barra: trate 403 com uma mensagem amigável. Resumo:

- **Administração** (Admin): usuários, congregações, dados da igreja, log de e-mails.
- **Gestão** (Admin, Secretaria): membresia, cultos, cadastros de culto, EBD, comunicados.
- **Financeiro** (Admin, Tesouraria): contribuições, resumo, dizimistas, financeiro do membro, recibos, informe anual.
- **Ministérios** (gestão + Líder): ministérios e escalas. O líder só gerencia os ministérios que lidera (a API valida) e monta o repertório se liderar um ministério de louvor.
- **Todos**: painel, consultas gerais, "Minhas escalas" (se o usuário tiver `membroId`), indisponibilidades próprias, chamada da EBD para professores.
- Usuário com `congregacaoId` fica restrito à própria congregação: esconda os seletores de congregação e mostre a congregação dele fixa.
- **SuperAdmin**: entra numa área própria com a lista de igrejas (criar igreja com sede e administrador, ativar/desativar) e um seletor "Entrar na igreja" que chama `selecionar-igreja` e passa a ver o app como aquela igreja, com um aviso fixo no topo e opção de sair.

## Telas (ordem de construção)

Construa em fases. Ao fim de cada fase: `npm run build` e `npm run lint` sem erros e teste no navegador contra a API real. Use o login de dev `admin@aliance.local` / `Aliance@dev1` (SuperAdmin); o banco já tem uma igreja de exemplo, cujo administrador é `joao@ibesperanca.org` / `senhaforte1`.

1. **Fundação**: projeto Vite, tema (claro/escuro), ApiClient, AuthContext, rotas privadas por perfil, Layout com sidebar recolhível (logo clara sobre fundo escuro, símbolo quando recolhida), topbar com igreja/congregação ativa, usuário e troca de tema. Telas públicas: entrar, esqueci a senha, redefinir senha, definir senha (convite). Área do SuperAdmin e seleção de igreja. Página 404 e tela de "sem permissão".
2. **Painel** (`/dashboard`): blocos de membresia, aniversariantes da semana, financeiro do mês (só se vier no payload), próximos cultos e pendências de escala.
3. **Membresia**: lista paginada com busca e filtros (situação, status, congregação, cargo, dizimista); cadastro/edição em seções (dados pessoais, contato e endereço com máscara de CPF/telefone/CEP, dados eclesiásticos); ficha do membro com abas: **Resumo**, **Família** (vínculos recíprocos), **Histórico** (linha do tempo + observação manual), **Financeiro** (só Financeiro: total do ano, gráfico mês a mês, regularidade do dízimo, lista de contribuições, botão do informe anual em PDF), **Ministérios/Escalas** e **Indisponibilidades**. Ações: situação, status, transferência de congregação, cargo, dizimista. Aniversariantes do mês. Cadastro de cargos.
4. **Financeiro**: lançamento rápido de contribuição pensado para o pós-culto (vários lançamentos seguidos sem sair da tela; dízimo exige membro; oferta pode ser avulsa com nome ou anônima; competência do dízimo; vínculo opcional com culto; opção de enviar recibo por e-mail), lista com filtros, detalhe com recibo PDF / reenviar recibo / estornar (com motivo e confirmação), resumo do período e regularidade dos dizimistas (grade membro × mês).
5. **Cultos**: calendário (semana e mês) e lista; cadastros de locais, tipos de culto (com cor) e programações semanais; "Gerar cultos" por período mostrando gerados/já existentes/conflitos; detalhe do culto com responsáveis, visitantes (registrar e transformar em cadastro), registro de realização (público, decisões), cancelar/reabrir, escalas do culto e repertório.
6. **Ministérios e escalas**: ministérios com funções e integrantes (marcar líder); escalas com filtro por período/ministério/status; montagem da escala por culto mostrando os erros da API (indisponibilidade, outro ministério no mesmo culto, função que o integrante não tem); publicar (avisa que dispara e-mails); acompanhamento de confirmações (pendente/confirmado/recusado com motivo). **Minhas escalas** para quem tem `membroId`, com confirmar/recusar.
7. **Louvor**: biblioteca de músicas (busca, tags, tom, ordenação por mais tocadas / há mais tempo sem tocar), ficha com letra/cifra/links e últimas execuções; montagem do repertório do culto com reordenação, tom e ministrante, exibindo os alertas de música repetida que a API devolve; mais tocadas do período.
8. **EBD**: períodos/trimestres com lições; classes com professores e alunos (matrícula em lote); **chamada** pensada para celular (lista de alunos com presente, Bíblia e revista em toques grandes, visitantes e oferta); relatório do domingo (por classe + totais) e frequência por aluno com destaque para faltas seguidas.
9. **Comunicação e administração**: enviar comunicado (destino: igreja, congregação, ministério ou classe; prévia antes de enviar; resultado com enviados/falhas/sem e-mail); log de e-mails com filtros; usuários (convidar com perfis, congregação e vínculo com membro, reenviar convite, ativar/desativar); congregações (CRUD, dirigente); dados da igreja; alterar a própria senha.

A página pública de confirmação de escala (`/escala/{token}`) é servida pela própria API. **Não** a recrie no front.

## Design

- Identidade: as logos são monocromáticas (preto/branco). A paleta dos e-mails que a API já envia é **berinjela e dourado**; use a mesma para o app ficar coerente: berinjela profundo `#2A1F3D` (sidebar, superfícies de destaque), roxo de marca `#6A3FB5` (ações primárias, links, foco), lavanda clara `#F1EBFA` (fundos suaves), dourado `#9A6B12` sobre `#F7EFDC` (avisos e destaques pontuais), tinta `#231B2E`, texto secundário `#6E6578`, linhas `#E4DFE8`, fundo `#F6F4F1`; sucesso `#1F6B3A`/`#DFF2E8`, perigo `#A3302A`/`#FBE5E3`. Defina tudo como variáveis CSS e derive o tema escuro delas (não inverta cores no automático) e confira o contraste.
- Tom sóbrio, acolhedor e organizado: é um sistema usado por secretarias e tesourarias de igreja, muitas vezes por voluntários. Priorize clareza, rótulos explícitos em português e estados vazios que expliquem o próximo passo ("Nenhum culto gerado ainda. Cadastre uma programação semanal e use Gerar cultos").
- Fonte: uma sans legível (ex.: Inter, como no OdonTech, ou outra que combine com o logotipo geométrico).
- Responsivo: o uso principal é no desktop, mas chamada da EBD, minhas escalas, lançamento de contribuição e ficha do membro precisam funcionar bem no celular.
- Acessibilidade: foco visível, labels ligadas aos campos, navegação por teclado em modais e tabelas, `aria-live` nos toasts.
- Formatação brasileira em tudo: `R$ 1.234,56`, `dd/MM/yyyy`, nomes de dias/meses em português.

## Regras de trabalho

- Textos da interface em português do Brasil. Nomes de código podem seguir o OdonTech (mistura de português no domínio e inglês na infraestrutura).
- Nada de dados falsos ou mocks no código final: tudo vem da API.
- Não altere o back-end. Ao encontrar uma lacuna (campo que falta, endpoint que não existe, erro de contrato), registre em `PENDENCIAS_BACKEND.md` com endpoint, o que falta e por quê.
- Não commite segredos; `.env` no `.gitignore`. A URL da API pode vir de `VITE_API_URL` com o fallback de `config/api.ts`.
- Antes de começar a fase 1, me mostre em poucas linhas o plano (estrutura, rotas e a ordem das fases) e espere minha aprovação. Depois siga fase a fase e me dê um resumo curto ao fim de cada uma, com o que foi testado no navegador.
