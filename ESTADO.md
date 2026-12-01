# Estado atual do projeto

Atualizado em: 01/12/2026

> Arquivo de memória entre sessões. Ler este arquivo junto com `PLANO.md` e
> `REGRAS.md` ao iniciar qualquer trabalho neste projeto. Atualizar este
> arquivo sempre que a etapa mudar.

## Situação

- **Plano do `Proximo_Plano.md` executado por completo (01/12/2026):**
  1. ✅ **Releases 0.0.2 → 0.1.3 publicadas** no GitHub (tags com target no
     commit de cada versão, assets `BibliotecaRA_0_0_2.pext` …
     `BibliotecaRA_0_1_3.pext`, notas em PT tiradas do `Notas.md`);
     **v0.1.3 é a Latest**; 1.0.0 continua sem release (aguarda teste)
  2. ✅ `manifests/installer.yaml` → **0.1.3** (PackageUrl da tag v0.1.3,
     RequiredApiVersion 6.17.0, ReleaseDate 2026-12-01, changelog curto)
  3. ✅ **README EN primário**: `README.md` reescrito em inglês (estrutura
     com MK2 ativo/MK1 congelado, link das releases, regra de release); o
     antigo virou `README.pt-BR.md` com banner apontando pro EN e comandos/
     estrutura atualizados pro MK2
  4. ✅ **REGRAS.md** ganhou: (a) §4 Git — `gh release create` autorizado
     para versões testadas e descritas no `Notas.md`, não testadas só após
     o teste do usuário; (b) nova **§7 Documentação em inglês** — README
     obrigatório em EN (pt-BR secundário), demais docs ganham cópia
     `*.EN.md` conforme forem mudados (§ "Resumo" virou §8)
  5. ✅ **`Projeto MK2/` criado**: cópia do `Modelo MK 1/playnite-plugin`
     sem bin/obj + `extension.yaml` (1.0.0) + pexts 0.1.3 e 1.0.0; sem
     snapshots de PLANO/REGRAS (raiz é a fonte de verdade); build Release
     ok (só NU1903)
  6. ✅ **CI + addon.yaml apontam pro MK2**: `build.yml` builda
     `Projeto MK2/playnite-plugin/BibliotecaRA.slnx`; `addon.yaml` IconUrl
     → `Projeto%20MK2/playnite-plugin/icon.png`
  7. ✅ **MK1 limpo e congelado**: pexts 0.1.0–0.1.3 apagados do `Modelo MK 1`
     (0.1.3 copiado pro MK2; 1.0.0 ficou); pexts antigos 0.1.x não estão no
     git (`*.pext` é gitignored) — as releases são a cópia
  8. ✅ Docs: `PLANO.md` §6 (árvore com MK2 ativo + MK1 congelado) e este
     `ESTADO.md` atualizados
- **Versão 1.0.0 no código (agora em `Projeto MK2`)** — itens 2–4 do teste
  da 0.1.3 (relato no `Notas.md`): aviso + configuração automática da ação
  de execução via emulador + bump para 1.0.0 (versão mínima funcional
  decidida pelo usuário):
  1. ✅ Aviso nas configurações: `LOCBibliotecaRADetectHelp` (pt_BR + en_US)
     logo abaixo do checkbox "Detectar ROMs instaladas por hash MD5"
     (`BibliotecaRASettingsView.xaml`) — explica que a execução é
     configurada sozinha com emulador compatível e, sem emulador, a ação
     fica na ROM (configuração manual em Editar jogo → Ações)
  2. ✅ `Services/LaunchActionService.cs` (novo): a cada `OnLibraryUpdated`
     (síncrono, **antes** dos guards do sync de atividade, dentro de
     `BufferedUpdate`) percorre os jogos instalados do addon com ação de
     play `File` cujo path é ROM (não `.exe/.bat/.cmd/.lnk`) e **sem** ação
     `Emulator` existente; `FindMatch` casa extensão da ROM com os
     `ImageExtensions` dos perfis custom (`CustomEmulatorProfile`) e
     built-in (definição via `PlayniteApi.Emulation.GetEmulator(
     emulator.BuiltInConfigId)` → perfil por `BuiltInProfileName`);
     extensão obrigatória (explícita > wildcard `*`), **plataforma como
     desempate** (bônus +1: custom = ∩ `PlatformIds`, built-in =
     `SpecificationId`); empate → primeiro encontrado; placar máximo
     (exata+plataforma) encerra a busca. Com match: troca a ação por
     `Emulator` (`EmulatorId` + `EmulatorProfileId` = Id do perfil,
     `IsPlayAction=true`, `Name` mantido) e garante a ROM em `Roms[0]`
     (inserir/mover — o Playnite lança `Roms[0]`, confirmado em
     `GamesEditor.cs`/`Scanner.cs` do Playnite). Sem match: mantém `File` e
     conta `Unmatched`. Ações já `Emulator` nunca são tocadas
  3. ✅ Notificação no fim do passa: `LOCBibliotecaRALaunchNotify` /
     `LOCBibliotecaRALaunchNotifyAll` (pt_BR + en_US, com fallback PT);
     avisa se `Converted > 0` **ou** se a contagem de "sem emulador" mudou
     (`RaSettings.LastUnmatchedLaunchCount`, default −1, persistido só
     quando muda). Erro no passa vira notificação de erro, sem derrubar o
     sync de atividade
  4. ✅ `BuildMetadata` popula `metadata.Roms` (jogos novos já entram com
     ROM em `Roms[0]`; a passada após o import cobre ação + fix de Roms)
  5. ✅ Versão **1.0.0** em ambos os `extension.yaml` + `UserAgent`
     `BibliotecaRA/1.0.0`; Notas/README/ESTADO atualizados
- **Antes disso (0.1.3) — teste da 0.1.2 (relato no
  `Notas.md`):**
  1. ❌ Teste da 0.1.2: as sessões do GameActivity eram **substituídas** na
     data mais recente (3h + 2h → 1 sessão de 5h) em vez de acumular
  2. ✅ Causa: `UpsertSession` removia as sessões próprias e recriava uma só
     com o total do RA datada no `LastPlayed`; a API do RA não expõe
     histórico por sessão/dia (só `UserTotalPlaytime` + `LastPlayed`)
  3. ✅ `Services/GameActivityWriter.cs`: escrita agora é **incremental** —
     soma `ElapsedSeconds` das sessões com o `SourceID` fixo (baseline) e
     anexa sessão nova só com o `delta = total − soma`, datada na última vez
     jogado; sem delta não grava nada (idempotente). A sessão única gravada
     pela 0.1.2 vira a base → primeira sync sem contagem em dobro. Guarda:
     `SourceID`/`ElapsedSeconds` desconhecidos → não grava (evita inflar)
  4. ✅ `BibliotecaRA.cs`: campo `PendingSession.TotalSeconds` (era
     `Seconds`); notificação passa a contar "N sessões **novas**" no GA
  5. ✅ Versão **0.1.3** em ambos os `extension.yaml` + `UserAgent`
     `BibliotecaRA/0.1.3`; Notas/README/PLANO/ESTADO atualizados
- **Antes disso (0.1.2) — sessões no GameActivity** (relato do teste da
  0.1.1 no `Notas.md`):
  1. ✅ Diagnóstico: **não era bug do sync** — o plugin GameActivity ignora
     `game.Playtime` e só soma as próprias sessões (`Items` →
     `SessionPlaytime`); tempo importado de biblioteca nunca aparece lá
     (issue #203 do GA)
  2. ✅ `Services/GameActivityWriter.cs` (port do addon AniList): grava 1
     sessão por jogo com o tempo do RA via reflexão no banco do GA
     (`GameActivityMonitoring` → `PluginDatabase`); `SourceID` fixo próprio
     (upsert idempotente, nunca infla tempo); `GameActionName =
     "RetroAchievements"`; falha degrada com log se o GA não estiver
     instalado
  3. ✅ Setting `WriteGameActivitySessions` (padrão ligado) + checkbox
     "Gravar sessão no GameActivity" + localização pt_BR/en_US
  4. ✅ `BibliotecaRA.cs`: monta as sessões do cache de tempo (só
     `Seconds > 0`, data = `LastPlayed` ou data da consulta) e chama o
     writer **fora** do `BufferedUpdate` (banco do GA é separado); contagem
     de sessões entra na notificação/status
  5. ✅ Versão **0.1.2** em ambos os `extension.yaml` + `UserAgent`
     `BibliotecaRA/0.1.2`; Notas/README/PLANO/ESTADO atualizados
- **Antes disso (0.1.1) — correção do 429:**
  1. ✅ Causa diagnosticada: **rate limit do servidor do RA** — o addon pedia
     4 req/s (250 ms) e o sync de tempo faz 1 req/jogo; batia no limite e a
     sync morria antes de aplicar o tempo
  2. ✅ `ApiClient`: taxa base **1 req/s** (era 4); em 429 espera
     **15s/60s/180s** (respeita `Retry-After` do servidor); **cooldown
     global** (toda requisição pausa, não só a que falhou); **taxa
     adaptativa** (dobra a cada 429 até 10s, volta devagar ao normal após
     5 min sem 429); exceção nova `RaRateLimitException`
  3. ✅ `ActivityService`: se estourar mesmo assim, o sync de tempo **para
     graciosamente** — cache parcial salvo, `PlaytimeSyncResult` com
     `RateLimited`/`Completed`/`Total`, e o `pending` da próxima sync retoma
     só o que faltou
  4. ✅ `BibliotecaRA.cs`: notificação **informativa** no rate limit (não
     mais "Falha ao sincronizar atividade"); o tempo já consultado é
     aplicado mesmo na parada parcial
- **`.pext` 1.0.0** sai no build desta leva (os anteriores continuam nas
  releases)
- Build Release sem erros (só aviso NU1903 do Newtonsoft 10.0.3, pinado
  de propósito pela versão do Playnite)
- Repo `biblioteca-ra-playnite` no GitHub: push automático ativo
- CI (`build.yml`) compila o **Projeto MK 2**
- Fase 6 (metadados detalhados) e backlog continuam fora do escopo
- **Releases no GitHub**: 0.0.1 (antiga), 0.0.2, 0.1.0, 0.1.1, 0.1.2,
  0.1.3 (Latest) publicadas; `manifests/installer.yaml` aponta para 0.1.3.
  Release da **1.0.0 continua só a pedido do usuário** (após o teste — regra
  nova na REGRAS §4)

## Como funciona a sincronização de atividade (0.1.3)

- **Automática**: `OnLibraryUpdated` dispara após a atualização da
  biblioteca do Playnite → roda em `Task.Run` (não bloqueia), com trava
  anti-reentrada; loga o resultado; notificação só se algo mudou ou se
  parou no rate limit (informativa, não é erro)
- **Manual**: botão "Forçar atualização da biblioteca" refaz tudo com
  força total (status visível na tela de configurações)
- **Dados**: `API_GetUserRecentlyPlayedGames` (paginado 50, UTC → local)
  p/ `LastActivity`; `API_GetGameInfoAndUserProgress` (1 req/jogo) p/
  `Playtime` (segundos) — só consulta jogo novo ou cuja última vez jogado
  avançou desde a consulta; fallback grátis: `MostRecentAwardedDate` do
  cache da biblioteca da conta
- **Sessões no GameActivity**: se a checkbox "Gravar sessão no GameActivity"
  estiver ligada (padrão), após aplicar o tempo o addon grava sessões
  **incrementais** no banco do plugin GameActivity: a soma das sessões da
  extensão (`SourceID` fixo) é a base e cada sync anexa uma sessão nova só
  com o delta do tempo jogado desde a anterior, datada na última vez jogado
  no RA. Sem delta não grava nada — rodar a sync N vezes não infla tempo e
  as sessões antigas ficam no lugar (a única gravada pela 0.1.2 vira a base).
  Limite: jogadas entre duas syncs viram uma sessão só (a API do RA não tem
  histórico por dia). Sem o GA instalado, só avisa no log e segue
- **Rate limit (429)**: taxa base 1 req/s; em 429 espera 15s/60s/180s
  (ou o `Retry-After` do servidor), com cooldown global; a taxa dobra até
  10s e volta devagar após 5 min sem 429. Se estourar após as tentativas,
  o sync de tempo para graciosamente com o cache parcial (não vira erro);
  a próxima sync retoma só o que faltou
- **Janela de frescor**: cache de atividade vale 10 min (força total
  ignora); caches de tempo gravam a cada 10 consultas (cancelar não perde)

## Como funciona a configuração de execução via emulador (1.0.0)

- **Gatilho**: `OnLibraryUpdated` → `ConfigureLaunchActions()` chama o
  `LaunchActionService.ConfigureInstalledGames()` **síncrono e antes** dos
  guards do sync de atividade (evita corrida com o `Task.Run` do sync);
  passa inteira dentro de `BufferedUpdate`
- **O que converte**: jogo do addon (`PluginId`), instalado, com ação de
  play `File` cujo path tem extensão de ROM (exclui `.exe/.bat/.cmd/.lnk`)
  e **sem** nenhuma ação `Emulator` (ação do usuário nunca é tocada)
- **Match emulador↔jogo** (decisão do usuário): extensão da ROM
  **obrigatória**, plataforma só como desempate (bônus). Perfis custom
  (`ImageExtensions` sem ponto + `Platforms` = Guids) e built-in (definição
  `EmulatorDefinition` por `BuiltInConfigId`, perfil por
  `BuiltInProfileName`, `Platforms` = specification ids). Placar:
  exata×4 + bônus de plataforma; wildcard `*` vale menos; placar máximo
  encerra a busca; empate → primeiro perfil encontrado
- **Gravação**: troca a ação no lugar (`Type=Emulator`, `EmulatorId`,
  `EmulatorProfileId` = Id do perfil, `IsPlayAction=true`) + garante a ROM
  em `game.Roms[0]` (o Playnite usa `Roms[0]` como `SelectedRomPath`) +
  `Games.Update`. Jogos novos: `BuildMetadata` já grava `Roms`; a passada
  pós-import converte a ação
- **Sem match**: mantém a ação `File` (jogo segue "jogável" apontando pra
  ROM) e soma em `Unmatched`
- **Notificação**: `Converted > 0` → aviso com contagem (chave
  `...LaunchNotifyAll` se `Unmatched == 0`); ou, se a contagem de sem
  emulador **mudou** (`LastUnmatchedLaunchCount`, salvo só quando muda) e
  `Unmatched > 0` → aviso só do saldo. Erro no passa → notificação de erro

## Melhorias adiadas (guardadas para versão futura)

O usuário pediu para lembrar — não implementar ainda:

- **Progresso visível na UI** durante o sync do `GetGames` (hoje só log)
- **Cache parcial retomável** do download do `GetGames` (atividade/tempo
  **já** grava incremental)
- **Correções B1/B2/B5 do sync** (investigação 0.1.1): apply não roda em
  erro/cancelamento antes dele; resposta `[]` envenena cache com
  `Seconds=0`; um jogo com erro derruba o apply inteiro
- ~~Sessões no plugin GameActivity~~ — **implementado na 0.1.2**

## Regra de versionamento de `.pext`

- Para a **v0.1.0** o usuário determinou o número (bump de minor, não da
  unidade mais baixa) — vale só para esta leva.
- **v1.0.0** também foi decisão do usuário (marco: funções mínimas
  completas, teste da 0.1.3 item 4) — vale só para esta leva.
- Da próxima em diante volta a regra: **aumentar a unidade mais baixa**
  (ex.: 1.0.0 → 1.0.1), a menos que o usuário peça outro número.
- Isso vale para o `Version` no `extension.yaml` (cópia em
  `Projeto MK2/playnite-plugin/` e a de conferência na pasta do MK2) antes
  do `dotnet build` + `Toolbox pack`.
- Bump para release oficial (`manifests/installer.yaml`, tag, `gh release`)
  segue a REGRAS §4: versão já testada e descrita no `Notas.md` é liberado;
  não testada espera o teste do usuário.

## Congelamentos

- **`Modelo Base` é referência congelada para sempre** (o modelo mais
  simples do projeto). Não alterar nada dentro dela — nem código, nem
  documentação — sem pedido explícito do usuário.
- **`Modelo MK 1` está congelado a partir da 1.0.0** — virou referência
  (junto com o Modelo Base): não alterar nada dentro dele sem pedido
  explícito do usuário. O desenvolvimento ativo é o **`Projeto MK2`**.
- As cópias de `PLANO.md`/`REGRAS.md` dentro de `Modelo Base` são snapshot;
  **parar de sincronizar** por lá. Mesma coisa para as cópias dentro de
  `Modelo MK 1` — fonte de verdade é a raiz. O `Projeto MK2` não tem
  snapshots (a raiz continua sendo a fonte de verdade).
- `Modelo Teste 01` foi deletado a pedido do usuário (histórico no git).
- O congelamento vale até o usuário pedir o contrário.

## Próximo passo

- Usuário instalar o `.pext` 1.0.0 do `Projeto MK2`
  (**Configurações → Add-ons → Instalar do arquivo**) e testar a
  configuração automática de execução:
  - ter um emulador configurado no Playnite (ex.: RetroArch com perfis) →
    atualizar biblioteca → jogos detectados devem ganhar ação **Emulator**
    (conferir em Editar jogo → Ações) e o Play deve abrir a ROM no emulador
    (ação usa `Roms[0]`)
  - notificação "**N jogo(s) configurado(s) para executar via emulador; M
    sem emulador compatível**" no fim da atualização (na 1ª vez)
  - atualizar a biblioteca de novo sem mudanças → sem notificação
    (idempotência; `LastUnmatchedLaunchCount` salvo)
  - jogo com ação configurada **manualmente** pelo usuário → não é tocado
  - sem nenhum emulador no Playnite → ações continuam `File` (ROM) e o
    aviso conta os sem emulador
  - conferir o help abaixo do checkbox "Detectar ROMs instaladas" nas
    configurações
- Na volta: registrar resultados/bugs no `Notas.md` e decidir se vira
  release oficial ou próxima versão (eventuais correções B1/B2/B5 do sync
  ficam para a próxima; a divisão retroativa do histórico antigo por data
  continua impossível — a API do RA não expõe).
- Antes de qualquer edição: ler este arquivo, o PLANO e as REGRAS.
