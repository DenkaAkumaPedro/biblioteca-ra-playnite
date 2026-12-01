# Biblioteca RA no Playnite

> 🌐 **English version: [README.md](README.md)** — the primary readme on GitHub.

Addon para o **Playnite** que importa o catálogo do
[RetroAchievements](https://retroachievements.org) para a biblioteca do
usuário, detectando quais ROMs você já tem no PC por hash MD5.

> **Versão: 1.0.0** — importação + atividade/tempo de jogo, com
> tratamento de rate limit do RA (429), sessões **incrementais** no
> GameActivity e **configuração automática da execução via emulador**.
> Veja
> [PLANO.md](PLANO.md) para o escopo completo e [REGRAS.md](REGRAS.md) para
> as regras de operação deste projeto.

## O que faz (Projeto MK 2)

- Importa os jogos da **sua conta do RetroAchievements** (jogos com progresso
  no site) para a biblioteca do Playnite
- Detecta ROMs instaladas: varre as pastas que você indicar, calcula o MD5
  de cada arquivo e casa com os hashes oficiais do RA — match exato, nada de
  adivinhar por nome de arquivo
- Jogos detectados no PC que **não** estão na sua conta também entram no
  import (união conta ∪ detectados)
- O catálogo completo do RA **não** é importado — só é baixado como cache
  interno de hashes, e apenas se a detecção de ROMs estiver ligada
- Preenche: nome, plataforma, ícone e link para a página do jogo no RA
- Jogo detectado como instalado ganha `GameAction` apontando para a ROM e,
  a cada atualização de biblioteca, o addon **configura a execução via
  emulador** sozinho: casa a extensão da ROM (e a plataforma, como
  desempate) com os perfis dos emuladores já configurados no Playnite e
  troca a ação `File` por `Emulator` (mantendo a ROM em `Roms`). Sem
  emulador compatível, a ação continua apontando para a ROM e uma
  notificação avisa quantos jogos ficaram sem emulador
- **Sincroniza atividade e tempo de jogo** a cada atualização de biblioteca:
  - `LastActivity` = última vez jogado no RA (só avança, nunca retrocede)
  - `PlayCount` = 1 quando há atividade no RA e estava zerado
  - `Playtime` = **max(tempo local, tempo do RA)** — só sobe, nunca diminui
  - **Sessões no GameActivity** (checkbox, padrão ligado): a cada sync o addon
    anexa uma sessão nova só com o tempo **jogado desde a sync anterior**,
    datada na última vez jogado no RA — sem isso o GA ignora o `Playtime` do
    Playnite e não mostra o tempo nas estatísticas dele
- Cache local com validade configurável (a API do RA exige cache agressivo)
- Web API Key e usuário guardados só nas configurações locais (`ExtensionsData`)
- Ícone oficial do RetroAchievements (joystick do repo RAWeb)

## Instalar

1. Baixe o `.pext` da [página de releases](https://github.com/DenkaAkumaPedro/biblioteca-ra-playnite/releases)
   ou gere localmente com o `Toolbox pack` (ver **Desenvolver**)
2. No Playnite: **Configurações → Add-ons → Instalar do arquivo** e escolha
   o arquivo baixado
3. Reinicie o Playnite quando solicitado

## Usar

1. Abra **Configurações → Add-ons → Biblioteca RA → Configurar**
2. Cole sua **Web API Key**: no site do RA, vá em
   [Control Panel → Keys](https://retroachievements.org/controlpanel.php)
   e copie a chave (ela nunca é gravada no código nem enviada a terceiros
   além do próprio RA)
3. Informe seu **usuário do RetroAchievements** (nome no site, não a chave)
4. Adiciona as **pastas de ROM** do seu PC (ou use o botão
   **Importar pastas dos jogos** para coletar automaticamente as pastas das
   ROMs/ação de arquivo dos jogos já vinculados no Playnite)
5. Ajuste as **extensões de arquivo** se quiser (padrão cobre os formats
   comuns de retro)
6. Confira os checkboxes de **atividade e tempo de jogo** (padrão ligado),
   incluindo **Gravar sessão no GameActivity** (precisa do plugin
   [GameActivity](https://github.com/Lacro59/playnite-gameactivity-plugin)
   instalado para aparecer lá)
7. Clique em **Testar conexão** para confirmar chave e usuário
8. Volte à biblioteca e use **Atualizar biblioteca** do Playnite — os jogos
   da sua conta serão baixados e cacheados na primeira vez, e a atividade
   é sincronizada em seguida

### Botões das configurações

| Botão | Função |
|-------|--------|
| Testar conexão | Valida a Web API Key e (se informado) o usuário |
| Forçar atualização da biblioteca | Baixa de novo os jogos da conta, atualiza o cache de hashes (se ligado) e **refaz a sincronização de atividade/tempo com força total** |
| Limpar cache | Apaga todos os caches locais (biblioteca, hashes **e atividade**) — próxima atualização baixa de novo |
| Importar pastas dos jogos | Coleta as pastas das ROMs e ações de arquivo dos jogos do Playnite para a lista de pastas |

## Desenvolver

### Requisitos

- .NET SDK (build `net462`; o pacote de reference assemblies já vem no cache)
- Playnite 10 com `Toolbox.exe` (veio junto com o Playnite)

### Comandos

```powershell
# build
dotnet build "Projeto MK2/playnite-plugin/BibliotecaRA.slnx" -c Release

# empacotar (gera o .pext dentro de "Projeto MK2")
& "C:\caminho\do\Playnite\Toolbox.exe" pack `
  "Projeto MK2/playnite-plugin/bin/Release/net462" `
  "Projeto MK2"

# validar o manifest do addon browser
& "C:\caminho\do\Playnite\Toolbox.exe" verify addon addon.yaml
```

### Estrutura

```
├── addon.yaml                  manifest exibido no navegador de addons do Playnite
├── manifests/installer.yaml    manifesto de instalação (aponta para a release)
├── .github/workflows/build.yml CI: build do Projeto MK 2 a cada push
├── Notas.md                    bugs relatados nos testes
├── ESTADO.md                   memória de estado entre sessões
├── README.md                   este readme em inglês (primário)
├── README.pt-BR.md             este readme em português (secundário)
├── Modelo Base/                referência CONGELADA para sempre (o modelo mais simples)
├── Modelo MK 1/                CONGELADO a partir da 1.0.0 — só referência
└── Projeto MK2/                versão ativa de desenvolvimento (1.0.0)
    └── playnite-plugin/        projeto C# (net462, PlayniteSDK 6.17.0)
        ├── BibliotecaRA.cs             LibraryPlugin + GetGames() + OnLibraryUpdated()
        ├── BibliotecaRASettings*.cs/xaml  configurações (key + usuário do RA)
        ├── Models/                     modelos da API do RA + settings
        ├── Services/                   ApiClient, biblioteca da conta, hash MD5, atividade
        └── Localization/               en_US.xaml, pt_BR.xaml
```

### Publicação (automático)

- **Push automático**: sempre que há mudanças nesta pasta, elas são commitadas
  e enviadas ao GitHub (autorizado pelo usuário até pedir o contrário)
- **CI**: o GitHub Actions compila o projeto a cada push
- **Release**: nova versão = bump no `extension.yaml` + `manifests/installer.yaml`
  + `gh release create` com o `.pext` anexado — só para versões que já
  passaram por teste e estão descritas no `Notas.md` (versão não testada,
  ex.: 1.0.0, espera o teste do usuário)

### Regras do SDK (não violar)

- Referenciar só `PlayniteSDK` — nunca `Playnite.dll` / `Playnite.Common`
- `Newtonsoft.Json` fixo em **10.0.3** (a versão que o Playnite usa)
- Dado de usuário só em `GetPluginUserDataPath()` — nunca na pasta da extensão

## Limitações conhecidas (Projeto MK 2)

- Gênero, desenvolvedora e editora não vêm da lista da conta (Fase 6,
  metadados detalhados, fica para depois)
- Plataformas usam o nome do RA como está (ex.: "Mega Drive") — renomeie no
  Playnite se preferir outro nome
- Mensagens de status/erro das configurações estão em português; os rótulos
  têm en_US e pt_BR
- A Web API Key do RA pode ser bloqueada por rate limit se você forçar
  atualizações repetidas em pouco tempo
- Com detecção de ROMs ligada, a 1ª sincronização baixa o catálogo de
  hashes inteiro (necessário — a API não busca por MD5); depois usa cache
- **Tempo de jogo**: a 1ª sincronização consulta 1 requisição por jogo
  jogado no RA, a 1 req/s para respeitar o rate limit do site (≈8–9 min
  para 500 jogos, com progresso no status/log); depois só busca jogos
  novos ou jogados desde a última sync. O tempo aplicado é sempre o maior
  entre o local e o do RA. Se o RA responder 429, o addon espera (15/60/180s,
  respeitando o `Retry-After`), pausa todas as requisições e, se ainda
  assim estourar, para com o cache parcial salvo — a próxima sync continua
  de onde parou (notificação informativa, não é falha)
- **Atividade**: a data do RA vem em UTC e é convertida para o fuso local;
  `LastActivity` só avança (nunca retrocede), `PlayCount` só vira 1
- **GameActivity**: o plugin GameActivity ignora o campo `Playtime` do
  Playnite nas estatísticas dele (só soma as sessões próprias). Com a
  checkbox ligada, o addon grava **sessões incrementais** por jogo: a soma
  das sessões da extensão (identificadas por `SourceID` fixo) é a base, e
  cada sincronização anexa uma sessão nova só com o tempo desde a anterior,
  datada na última vez jogado — as sessões antigas ficam e sync repetida sem
  jogo novo não grava nada (não infla tempo; a sessão única das versões
  anteriores vira a base). **Limite:** a API do RA não expõe histórico por
  sessão/dia, então jogadas feitas entre duas sincronizações viram uma
  sessão só, e o histórico antigo não é dividido por data. Sem o
  GameActivity instalado, a sincronização segue e só avisa no log. Sessões
  de jogos lançados pelo Playnite são contadas à parte pelo GA (mesma
  limitação dos outros addons)
- A sincronização automática de atividade roda em segundo plano a cada
  atualização de biblioteca (resultado no log; notificação só quando algo
  mudou ou falha)
- Progresso do `GetGames` (import/detecção) não aparece na UI do Playnite
  (só no log) — adiado
- Cancelar no meio do download do catálogo não retoma de onde parou —
  adiado (o cache de tempo de jogo **já** grava incrementalmente)

## Links

- Repo: <https://github.com/DenkaAkumaPedro/biblioteca-ra-playnite>
- API do RA: <https://api-docs.retroachievements.org/>
- SDK do Playnite: <https://api.playnite.link/docs/tutorials/extensions/plugins.html>
