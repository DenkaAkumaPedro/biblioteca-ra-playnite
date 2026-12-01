using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Playnite.SDK;
using Playnite.SDK.Models;

namespace BibliotecaRA.Services
{
    public class LaunchActionResult
    {
        public int Converted { get; set; }
        public int Unmatched { get; set; }
    }

    public class LaunchActionService
    {
        // Placar máximo: extensão exata (2) * 4 + plataforma (1).
        private const int MaxScore = 9;

        private readonly IPlayniteAPI api;
        private readonly Guid pluginId;
        private readonly ILogger logger;

        public LaunchActionService(IPlayniteAPI api, Guid pluginId, ILogger logger)
        {
            this.api = api;
            this.pluginId = pluginId;
            this.logger = logger;
        }

        public LaunchActionResult ConfigureInstalledGames()
        {
            var result = new LaunchActionResult();
            var definitionCache = new Dictionary<string, EmulatorDefinition>(StringComparer.OrdinalIgnoreCase);

            using (api.Database.BufferedUpdate())
            {
                foreach (var game in api.Database.Games)
                {
                    if (game.PluginId != pluginId || !game.IsInstalled || game.GameActions == null)
                    {
                        continue;
                    }

                    var fileIndex = -1;
                    var hasEmulatorAction = false;
                    for (var i = 0; i < game.GameActions.Count; i++)
                    {
                        var action = game.GameActions[i];
                        if (action == null)
                        {
                            continue;
                        }

                        if (action.Type == GameActionType.Emulator)
                        {
                            hasEmulatorAction = true;
                            break;
                        }

                        if (fileIndex < 0 && action.IsPlayAction && action.Type == GameActionType.File)
                        {
                            fileIndex = i;
                        }
                    }

                    // Já configurado pelo usuário (ou por uma passada anterior): não mexe.
                    if (hasEmulatorAction || fileIndex < 0)
                    {
                        continue;
                    }

                    var playAction = game.GameActions[fileIndex];
                    if (!IsRomPath(playAction.Path))
                    {
                        continue;
                    }

                    var match = FindMatch(playAction.Path, game, definitionCache);
                    if (match == null)
                    {
                        result.Unmatched++;
                        logger.Debug("Biblioteca RA: sem emulador compatível para \"" + game.Name + "\".");
                        continue;
                    }

                    var emulator = api.Database.Emulators.Get(match.EmulatorId);
                    game.GameActions[fileIndex] = new GameAction
                    {
                        Type = GameActionType.Emulator,
                        EmulatorId = match.EmulatorId,
                        EmulatorProfileId = match.ProfileId,
                        IsPlayAction = true,
                        Name = string.IsNullOrWhiteSpace(playAction.Name) ? game.Name : playAction.Name
                    };

                    EnsureRomFirst(game, playAction.Path);
                    api.Database.Games.Update(game);
                    result.Converted++;
                    logger.Debug("Biblioteca RA: \"" + game.Name + "\" → emulador \"" +
                                 (emulator?.Name ?? match.EmulatorId.ToString()) + "\".");
                }
            }

            if (result.Converted > 0 || result.Unmatched > 0)
            {
                logger.Info("Biblioteca RA: execução via emulador — " + result.Converted +
                            " convertido(s), " + result.Unmatched + " sem emulador compatível.");
            }

            return result;
        }

        private sealed class EmulatorMatch
        {
            public Guid EmulatorId;
            public string ProfileId;
        }

        private EmulatorMatch FindMatch(
            string romPath,
            Game game,
            Dictionary<string, EmulatorDefinition> definitionCache)
        {
            var ext = NormalizeExtension(Path.GetExtension(romPath ?? string.Empty));
            if (ext.Length == 0)
            {
                return null;
            }

            var gamePlatformIds = game.PlatformIds;
            var gameSpecIds = GetGameSpecIds(game);
            EmulatorMatch best = null;
            var bestScore = -1;

            foreach (var emulator in api.Database.Emulators)
            {
                if (bestScore >= MaxScore)
                {
                    break;
                }

                if (emulator == null)
                {
                    continue;
                }

                if (emulator.CustomProfiles != null)
                {
                    foreach (var profile in emulator.CustomProfiles)
                    {
                        if (profile == null || string.IsNullOrEmpty(profile.Id))
                        {
                            continue;
                        }

                        var score = ScoreProfile(
                            ext, profile.ImageExtensions,
                            PlatformMatch(profile.Platforms, gamePlatformIds));
                        if (score > bestScore)
                        {
                            bestScore = score;
                            best = new EmulatorMatch
                            {
                                EmulatorId = emulator.Id,
                                ProfileId = profile.Id
                            };
                        }

                        if (bestScore >= MaxScore)
                        {
                            break;
                        }
                    }
                }

                if (bestScore >= MaxScore)
                {
                    break;
                }

                var definition = ResolveDefinition(emulator, definitionCache);
                if (definition?.Profiles != null && emulator.BuiltinProfiles != null)
                {
                    foreach (var builtin in emulator.BuiltinProfiles)
                    {
                        if (builtin == null || string.IsNullOrEmpty(builtin.Id))
                        {
                            continue;
                        }

                        var defProfile = FindDefinitionProfile(definition, builtin.BuiltInProfileName);
                        if (defProfile == null)
                        {
                            continue;
                        }

                        var score = ScoreProfile(
                            ext, defProfile.ImageExtensions,
                            SpecPlatformMatch(defProfile.Platforms, gameSpecIds));
                        if (score > bestScore)
                        {
                            bestScore = score;
                            best = new EmulatorMatch
                            {
                                EmulatorId = emulator.Id,
                                ProfileId = builtin.Id
                            };
                        }

                        if (bestScore >= MaxScore)
                        {
                            break;
                        }
                    }
                }
            }

            return best;
        }

        private static int ScoreProfile(string ext, List<string> imageExtensions, bool platformMatch)
        {
            if (imageExtensions == null || imageExtensions.Count == 0)
            {
                return -1;
            }

            var exact = false;
            var wildcard = false;
            foreach (var entry in imageExtensions)
            {
                var norm = NormalizeExtensionEntry(entry);
                if (norm.Length == 0)
                {
                    continue;
                }

                if (norm == "*")
                {
                    wildcard = true;
                }
                else if (norm == ext)
                {
                    exact = true;
                    break;
                }
            }

            if (!exact && !wildcard)
            {
                return -1;
            }

            return (exact ? 2 : 1) * 4 + (platformMatch ? 1 : 0);
        }

        private static string NormalizeExtension(string ext)
        {
            if (string.IsNullOrEmpty(ext))
            {
                return string.Empty;
            }

            return ext.Trim().TrimStart('.').ToLowerInvariant();
        }

        private static string NormalizeExtensionEntry(string entry)
        {
            if (string.IsNullOrWhiteSpace(entry))
            {
                return string.Empty;
            }

            var norm = entry.Trim();
            if (norm.StartsWith("*.", StringComparison.Ordinal))
            {
                norm = norm.Substring(2);
            }
            else if (norm.StartsWith(".", StringComparison.Ordinal))
            {
                norm = norm.Substring(1);
            }

            return norm.ToLowerInvariant();
        }

        private static bool PlatformMatch(List<Guid> profilePlatforms, List<Guid> gamePlatformIds)
        {
            if (profilePlatforms == null || profilePlatforms.Count == 0 ||
                gamePlatformIds == null || gamePlatformIds.Count == 0)
            {
                return false;
            }

            foreach (var platformId in profilePlatforms)
            {
                if (gamePlatformIds.Contains(platformId))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool SpecPlatformMatch(List<string> profileSpecIds, List<string> gameSpecIds)
        {
            if (profileSpecIds == null || profileSpecIds.Count == 0 ||
                gameSpecIds == null || gameSpecIds.Count == 0)
            {
                return false;
            }

            foreach (var specId in profileSpecIds)
            {
                if (string.IsNullOrWhiteSpace(specId))
                {
                    continue;
                }

                foreach (var gameSpecId in gameSpecIds)
                {
                    if (string.Equals(specId, gameSpecId, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private List<string> GetGameSpecIds(Game game)
        {
            if (game.PlatformIds == null || game.PlatformIds.Count == 0)
            {
                return null;
            }

            List<string> specIds = null;
            foreach (var platformId in game.PlatformIds)
            {
                var platform = api.Database.Platforms.Get(platformId);
                if (platform == null || string.IsNullOrWhiteSpace(platform.SpecificationId))
                {
                    continue;
                }

                if (specIds == null)
                {
                    specIds = new List<string>();
                }

                specIds.Add(platform.SpecificationId);
            }

            return specIds;
        }

        private EmulatorDefinition ResolveDefinition(
            Emulator emulator, Dictionary<string, EmulatorDefinition> cache)
        {
            var configId = emulator.BuiltInConfigId;
            if (string.IsNullOrWhiteSpace(configId))
            {
                return null;
            }

            if (cache.TryGetValue(configId, out var cached))
            {
                return cached;
            }

            EmulatorDefinition definition = null;
            try
            {
                definition = api.Emulation.GetEmulator(configId);
            }
            catch (Exception e)
            {
                logger.Warn("Biblioteca RA: falha ao resolver definição de emulador \"" +
                            configId + "\": " + e.Message);
            }

            cache[configId] = definition;
            return definition;
        }

        private static EmulatorDefinitionProfile FindDefinitionProfile(
            EmulatorDefinition definition, string profileName)
        {
            if (string.IsNullOrEmpty(profileName))
            {
                return null;
            }

            foreach (var profile in definition.Profiles)
            {
                if (profile != null &&
                    string.Equals(profile.Name, profileName, StringComparison.Ordinal))
                {
                    return profile;
                }
            }

            return null;
        }

        private static bool IsRomPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string ext;
            try
            {
                ext = Path.GetExtension(path);
            }
            catch (ArgumentException)
            {
                return false;
            }

            if (string.IsNullOrEmpty(ext))
            {
                return false;
            }

            switch (ext.ToLowerInvariant())
            {
                case ".exe":
                case ".bat":
                case ".cmd":
                case ".lnk":
                    return false;
                default:
                    return true;
            }
        }

        private static void EnsureRomFirst(Game game, string romPath)
        {
            if (game.Roms == null)
            {
                game.Roms = new ObservableCollection<GameRom>();
            }

            if (game.Roms.Count > 0 &&
                string.Equals(game.Roms[0].Path, romPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            for (var i = 0; i < game.Roms.Count; i++)
            {
                if (!string.Equals(game.Roms[i].Path, romPath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var existing = game.Roms[i];
                game.Roms.RemoveAt(i);
                game.Roms.Insert(0, existing);
                return;
            }

            game.Roms.Insert(0, new GameRom(GetRomName(romPath), romPath));
        }

        private static string GetRomName(string path)
        {
            try
            {
                var name = Path.GetFileNameWithoutExtension(path);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
            }
            catch (ArgumentException)
            {
                // Caminho com caracteres inválidos; usa o caminho como nome.
            }

            return path;
        }
    }
}
