1- ao sincronizar demora muito ver se pode ser erro no codigo ou é normal pelo volume de dados
   → TRATADO (Modelo Teste 02): volume reduzido. Com detecção desligada, sincroniza só a conta. Com ligada, 1ª vez baixa catálogo de hashes (necessário), depois cache.
   ok

2-ele esta puxando todos os jogos e sub sets do site, era para ele puxar apenas os jogos da conta do usuario
   → TRATADO (Modelo Teste 02): importa só jogos da conta (API_GetUserCompletionProgress) + jogos detectados por hash no PC. Catálogo completo só como cache interno de hashes, nunca importado inteiro. Novo setting: Usuário do RetroAchievements.
   ok

3- pode ter cido por ele puxar tudo mas estava estranhamente não atualizando, tanto que só reparei que estava puxando tudo no momento que cancelei e vi que puxou mais que 16000 itens
   → TRATADO PARCIALMENTE (Modelo Teste 02): importa muito menos, então não deve mais puxar 16000 itens. Progresso visível na UI e cache parcial ao cancelar ficaram ADIADOS para versão futura (ver ESTADO.md).
   ok


Testes da verção 0.0.2

1- Sincronizou os jogos de maneira rapida então agorra temos o basico isso é bom vamos para as melhorias
   ok (aval para a 0.1.0)

2- queria que ele sinccronizace os dados de atividade, ultima vez jogado e tempo de jogo
   → TRATADO (Modelo MK 1): nova ActivityService com caches activity_lastplayed.json (API_GetUserRecentlyPlayedGames, paginado) e activity_playtime.json (API_GetGameInfoAndUserProgress, 1 req/jogo, incremental). Escrita no banco no OnLibraryUpdated: LastActivity só avança, PlayCount vira 1, tudo com BufferedUpdate. Checkboxes novos: Sincronizar última vez jogado / Sincronizar tempo de jogo (padrão ligado). A cada atualização de biblioteca sincroniza; "Forçar atualização" refaz com força total; "Limpar cache" limpa os caches de atividade.
   ok

3- sobre o tempo de jogo quero que ele lance o tempo no tempo de atividade (usar de refencia meu outro addon do aniilist)
   → TRATADO (Modelo MK 1): Playtime = max(tempo local, tempo do RA em segundos) — só sobe, nunca diminui nem duplica (decisão do usuário; sem arquivo de baseline como o AniList). 1ª sync ≈ 2–4 min p/ 500 jogos; depois só busca jogos novos ou jogados desde a última sync. Progresso no log/status ("Tempo de jogo: 120/500...") e gravação incremental (cancelar no meio não perde o já consultado).
   ok

4- gostaria que a verificação de pastas dele por arquivos de emuladores possa ser sincronizada automaticamente, pegando as pastas cconfiguradas da parte de configurar emuladores do proprio playnite
   → TRATADO (Modelo MK 1): a config de emuladores do Playnite não tem campo de pasta de ROM (só pasta do emulador/executável), então por decisão do usuário o botão "Importar pastas dos jogos" varre os jogos do Playnite e coleta as pastas das ROMs (Game.Roms[].Path) e dos GameActions Type File, com dedupe e só pastas existentes.
   ok

5- ele n possui icoe pegue o icone do RA para usar como icone do addon
   → TRATADO (Modelo MK 1): substituído pelo joystick oficial do RA (ra-joystick-square.png, 128x128, repo RAWeb) + campo IconUrl no addon.yaml apontando para o raw do GitHub (aparece no navegador de addons). Toolbox verify addon passou.
   ok


Testes Verção 0.1.0

1-não importou o tempo, o playnite ddeu uma notificação que foi: 
"falha ao sincronizar atividade: O RetroAchiviments respondeu 429 após cárias tentativas. tente novamente mais tarde."
Tem que verifiar se isso foi um erro no codogo ou um erro do servidor do RA
   → TRATADO (Modelo MK 1, 0.1.1): era o **servidor do RA limitando** (429 = rate limit) — o addon pedia 4 req/s (250 ms entre elas) e o sync de tempo faz 1 req por jogo, então batia no limite e a sync morria antes de aplicar o tempo. Correções: taxa base para 1 req/s; em 429 espera 15s/60s/180s (respeitando o `Retry-After` do servidor se vier); cooldown global (toda requisição pausa); a taxa dobra a cada 429 e volta devagar ao normal. Se estourar mesmo assim, o sync de tempo **para graciosamente** com o cache parcial salvo e o restante continua na próxima sincronização — notificação informativa, não mais "falha".
   ok


Testes Verção 0.1.1

1- parece que o tempo não esta sendo lançado no tempo de atividade (GameActivity). não sei qual pode ser o motivo
   → TRATADO (Modelo MK 1, 0.1.2): não era bug do sync — o plugin GameActivity ignora o campo Playtime do Playnite e só soma as **próprias sessões** (issue #203 dele). Implementado o padrão do addon AniList: nova checkbox "Gravar sessão no GameActivity" (padrão ligado) que grava 1 sessão por jogo com o tempo do RA (SourceID fixo, upsert idempotente, via reflexão — sem referenciar a DLL do GA). Se o GameActivity não estiver instalado, a sync continua e só avisa no log. Conferir também o campo "Tempo de jogo" nos detalhes do jogo no Playnite (esse já era gravado desde a 0.1.0).
   ok

2- de resto não testei, mas prefiro resolver isso antes e depois ver as outras coisas
   ok (pendente dos testes da 0.1.2)

Testes Verção 0.1.2

1- ele esta sempre subistituindo o tempo para a data mais recente, queria que o tempo fosse adicionado. exemplo: se joguei 3h no dia 1/1/2026 e depois jogace mais 2h no dia 2/1/2026 quero que tenha 2 sessoes de tempo de 3h e 2h em vez do que ta fazendo agora que é uma sessão de 5h no dia 2/1/2026
(como aconte no adon do anilist)
   → TRATADO (Modelo MK 1, 0.1.3): era o upsert — apagava as sessões próprias
   (SourceID fixo) e recriava uma só com o total, sempre na data mais
   recente. Agora a escrita é **incremental**: soma as sessões da extensão
   já gravadas no GameActivity (vira a baseline) e anexa uma sessão nova só
   com o tempo jogado desde a última sync, datada na última vez jogado no RA;
   as sessões antigas ficam no lugar e sync sem jogo novo não grava nada. A
   sessão única gravada pela 0.1.2 vira a base do delta, então não há
   contagem em dobro na primeira sync com a 0.1.3. Limite: a API do RA não
   expõe histórico por sessão/dia, então jogadas feitas entre duas
   sincronizações viram uma sessão só e o histórico antigo não é dividido
   (o que dá pra datar corretamente é o tempo novo a partir de agora).
   ok

Testes Verção 0.1.3

1- os testes de sync deerram todos certo pelo visto
   ok

2- testei importação da pasta e deeu certo e ele reconheece os jogos intalados, mas não faz mais nada com isso tornando meio inutil, quero colocar um aviso que a configuração não vem junto e é nessesario configurar na barra ação do jogo a execução do jogo
   → TRATADO (Modelo MK 1, 1.0.0): aviso adicionado — help logo abaixo do
   checkbox "Detectar ROMs instaladas por hash MD5" nas configurações
   (LOCBibliotecaRADetectHelp, pt_BR + en_US), explicando que a execução é
   configurada automaticamente com um emulador compatível e, se não houver,
   a ação fica apontando para a ROM (configuração manual em Editar jogo →
   Ações).
   ok

3- levando em contra o item 2 trazer uma forma automatica de configuração da ação é um bom proximo passa para o projeto, ainda mais para as pessoas que não configuraram pelo playnite e podeream usar este adon direto. 
   → TRATADO (Modelo MK 1, 1.0.0): `Services/LaunchActionService.cs` — a
   cada atualização de biblioteca (OnLibraryUpdated, síncrono antes do sync
   de atividade) os jogos instalados do addon com ação `File` de ROM ganham
   ação `Emulator` automática: casa a extensão da ROM com os
   `ImageExtensions` dos perfis (custom e built-in) dos emuladores do
   Playnite, plataforma como desempate (extensão obrigatória); a ROM entra
   em `Roms[0]` (o Playnite lança `Roms[0]`). Sem match → mantém a ação
   `File` e conta como "sem emulador compatível"; ações já `Emulator`
   (configuradas pelo usuário) nunca são tocadas. Notificação no fim do
   passa (LOCBibliotecaRALaunchNotify/All) + `LastUnmatchedLaunchCount`
   persistido para avisar só quando a contagem muda. Jogos novos do import
   também são cobertos (Roms populado no BuildMetadata + passa após o
   import).
   ok

4-como as funçoes que eu foquei ja foram resolvidas a proxima veerção sera a 1.0.0, pois acredito que como ele esta agora atenda os requesitos minimos de função
   → TRATADO (Modelo MK 1, 1.0.0): bump para **1.0.0** em ambos os
   `extension.yaml` + `UserAgent` `BibliotecaRA/1.0.0`; Notas/README/PLANO/
   ESTADO atualizados.
   ok
