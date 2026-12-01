# Biblioteca RA for Playnite

> 🌐 **Versão em português: [README.pt-BR.md](README.pt-BR.md)**

A **Playnite** addon that imports the
[RetroAchievements](https://retroachievements.org) catalog into the user's
library, detecting which ROMs you already have on your PC by MD5 hash.

> **Version: 1.0.0** — import + playtime/activity sync, RetroAchievements
> rate-limit handling (429), **incremental** GameActivity sessions and
> **automatic emulator launch-action setup**. See [PLANO.md](PLANO.md) for
> the full scope and [REGRAS.md](REGRAS.md) for this project's operating
> rules.

## What it does (Projeto MK 2)

- Imports the games from **your RetroAchievements account** (games with
  progress on the site) into the Playnite library
- Detects installed ROMs: scans the folders you choose, computes the MD5 of
  each file and matches it against RA's official hashes — exact match, no
  guessing by filename
- Games detected on your PC that are **not** in your account are also
  imported (account ∪ detected)
- The full RA catalog is **never** imported — it is only downloaded as an
  internal hash cache, and only when ROM detection is enabled
- Fills in name, platform, icon and a link to the game's page on RA
- A game detected as installed gets a `GameAction` pointing to the ROM and,
  on every library update, the addon **sets up emulator launch** by itself:
  it matches the ROM extension (and platform, as a tie-breaker) with the
  profiles of the emulators already configured in Playnite and swaps the
  `File` action for `Emulator` (keeping the ROM in `Roms`). With no
  compatible emulator the action keeps pointing at the ROM and a
  notification reports how many games were left without an emulator
- **Syncs activity and playtime** on every library update:
  - `LastActivity` = last time played on RA (only moves forward)
  - `PlayCount` = 1 when there is RA activity and it was zero
  - `Playtime` = **max(local time, RA time)** — only goes up
  - **GameActivity sessions** (checkbox, on by default): each sync appends a
    new session with only the time played **since the previous sync**, dated
    on the last time played on RA — without this the GA ignores Playnite's
    `Playtime` and shows no time in its stats
- Local cache with a configurable lifetime (the RA API requires aggressive
  caching)
- Web API Key and username stored only in local settings (`ExtensionsData`)
- Official RetroAchievements icon (joystick from the RAWeb repo)

## Install

1. Download the `.pext` from the
   [releases page](https://github.com/DenkaAkumaPedro/biblioteca-ra-playnite/releases)
   or build it locally with `Toolbox pack` (see **Develop**)
2. In Playnite: **Settings → Add-ons → Install from file** and pick the
   downloaded file
3. Restart Playnite when asked

## Usage

1. Open **Settings → Add-ons → Biblioteca RA → Configure**
2. Paste your **Web API Key**: on the RA site, go to
   [Control Panel → Keys](https://retroachievements.org/controlpanel.php)
   and copy the key (it is never written into the code or sent to third
   parties other than RA itself)
3. Enter your **RetroAchievements username** (the site name, not the key)
4. Add your PC's **ROM folders** (or use the **Import game folders** button
   to automatically collect the folders of ROMs/file actions from games
   already linked in Playnite)
5. Adjust the **file extensions** if you want (the default covers common
   retro formats)
6. Check the **activity and playtime** checkboxes (on by default),
   including **Write session to GameActivity** (requires the
   [GameActivity](https://github.com/Lacro59/playnite-gameactivity-plugin)
   plugin to show up there)
7. Click **Test connection** to confirm key and username
8. Go back to the library and run Playnite's **Update library** — your
   account games are downloaded and cached on the first run, and activity
   is synced right after

### Settings buttons

| Button | Function |
|--------|----------|
| Test connection | Validates the Web API Key and (if set) the username |
| Force library update | Re-downloads the account games, refreshes the hash cache (if enabled) and **reruns the activity/playtime sync at full force** |
| Clear cache | Deletes all local caches (library, hashes **and activity**) — the next update downloads everything again |
| Import game folders | Collects the ROM folders and file actions of Playnite games into the folder list |

## Develop

### Requirements

- .NET SDK (builds `net462`; the reference assemblies package comes from
  the cache)
- Playnite 10 with `Toolbox.exe` (ships with Playnite)

### Commands

```powershell
# build
dotnet build "Projeto MK2/playnite-plugin/BibliotecaRA.slnx" -c Release

# pack (generates the .pext inside "Projeto MK2")
& "C:\path\to\Playnite\Toolbox.exe" pack `
  "Projeto MK2/playnite-plugin/bin/Release/net462" `
  "Projeto MK2"

# validate the addon browser manifest
& "C:\path\to\Playnite\Toolbox.exe" verify addon addon.yaml
```

### Structure

```
├── addon.yaml                  manifest shown in Playnite's addon browser
├── manifests/installer.yaml    installer manifest (points to the release)
├── .github/workflows/build.yml CI: builds Projeto MK2 on every push
├── Notas.md                    bugs reported during testing
├── ESTADO.md                   session-to-session state memory
├── README.md                   this file (English, primary)
├── README.pt-BR.md             Portuguese readme (secondary)
├── Modelo Base/                FROZEN reference forever (the simplest model)
├── Modelo MK 1/                FROZEN from 1.0.0 — reference only
└── Projeto MK2/                active development (version 1.0.0)
    ├── extension.yaml          copy for checking; the real one comes from the build
    ├── BibliotecaRA_..._0_1_3.pext
    ├── BibliotecaRA_..._1_0_0.pext
    └── playnite-plugin/        C# project (net462, PlayniteSDK 6.17.0)
        ├── BibliotecaRA.cs             LibraryPlugin + GetGames() + OnLibraryUpdated()
        ├── BibliotecaRASettings*.cs/xaml  settings (key + RA username)
        ├── Models/                     RA API models + settings
        ├── Services/                   ApiClient, account library, MD5 hash, activity
        └── Localization/               en_US.xaml, pt_BR.xaml
```

### Publishing (automatic)

- **Auto push**: changes in this folder are committed and pushed to GitHub
  (authorized by the user until they say otherwise)
- **CI**: GitHub Actions compiles the project on every push
- **Release**: new version = bump in `extension.yaml` +
  `manifests/installer.yaml` + `gh release create` with the `.pext`
  attached. A release is only created for versions that already passed
  testing and are recorded in `Notas.md` (untested versions, e.g. 1.0.0,
  wait for the user's test first)

### SDK rules (do not violate)

- Reference only `PlayniteSDK` — never `Playnite.dll` / `Playnite.Common`
- `Newtonsoft.Json` pinned to **10.0.3** (the version Playnite uses)
- User data only in `GetPluginUserDataPath()` — never in the extension
  folder

## Known limitations (Projeto MK 2)

- Genre, developer and publisher do not come from the account list
  (detailed-metadata phase 6 is postponed)
- Platforms keep the RA name as-is (e.g. "Mega Drive") — rename them in
  Playnite if you prefer
- Settings status/error messages are in Portuguese; labels have en_US and
  pt_BR
- The RA Web API Key may be blocked by rate limit if you force updates
  repeatedly in a short time
- With ROM detection enabled, the 1st sync downloads the whole hash catalog
  (required — the API does not look up by MD5); afterwards it uses the cache
- **Playtime**: the 1st sync issues 1 request per game played on RA, at
  1 req/s to respect the site's rate limit (≈8–9 min for 500 games, with
  progress in the status/log); afterwards only games new or played since the
  last sync are fetched. The applied time is always the larger of local vs
  RA. If RA answers 429, the addon waits (15/60/180s, honoring
  `Retry-After`), pauses all requests and, if it still exhausts, stops with
  the partial cache saved — the next sync continues where it left off
  (informational notice, not a failure)
- **Activity**: the RA date comes in UTC and is converted to local time;
  `LastActivity` only moves forward (never backward), `PlayCount` only turns
  to 1
- **GameActivity**: the GameActivity plugin ignores Playnite's `Playtime`
  field in its stats (it only sums its own sessions). With the checkbox on,
  the addon writes **incremental sessions** per game: the sum of the
  extension's sessions (identified by a fixed `SourceID`) is the base, and
  each sync appends a new session with only the time since the previous one,
  dated on the last time played — old sessions stay and a repeated sync with
  no new game writes nothing (no time inflation; the single session written
  by older versions becomes the base). **Limit:** the RA API does not expose
  per-session/per-day history, so plays between two syncs become a single
  session and the old history is not split by date. Without GameActivity
  installed the sync goes on and only logs a notice. Sessions of games
  launched by Playnite are counted separately by GA (same limitation as
  other addons)
- Automatic activity sync runs in the background on every library update
  (result in the log; a notification only when something changed or failed)
- `GetGames` progress (import/detection) does not appear in Playnite's UI
  (log only) — postponed
- Cancelling mid-download of the catalog does not resume where it left off —
  postponed (the playtime cache **already** writes incrementally)

## Links

- Repo: <https://github.com/DenkaAkumaPedro/biblioteca-ra-playnite>
- Releases: <https://github.com/DenkaAkumaPedro/biblioteca-ra-playnite/releases>
- RA API: <https://api-docs.retroachievements.org/>
- Playnite SDK: <https://api.playnite.link/docs/tutorials/extensions/plugins.html>
