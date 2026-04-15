using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RimAI.Core.Source.Infrastructure.Localization;
using RimAI.Core.Source.Modules.Server;
using RimAI.Core.Source.Modules.World;
using RimAI.Core.Source.Modules.Prompting.Models;

namespace RimAI.Core.Source.Modules.Prompting.Composers.Server
{
    internal sealed class ServerTemperatureComposer : IPromptComposer
    {
        private readonly PromptScope _scope;
        private readonly ILocalizationService _loc;
        private readonly IWorldDataService _world;
        private readonly IServerPromptPresetManager _presets;
        public ServerTemperatureComposer(PromptScope scope, ILocalizationService loc, IWorldDataService world, IServerPromptPresetManager presets)
        {
            _scope = scope;
            _loc = loc;
            _world = world;
            _presets = presets;
        }
        public PromptScope Scope => _scope;
        public int Order => 30;
        public string Id => "server_temperature";

        public async Task<ComposerOutput> ComposeAsync(PromptBuildContext ctx, CancellationToken ct)
        {
            var lines = new List<string>();
            try
            {
                var locale = ctx?.Locale ?? "en";
                var preset = await _presets.GetAsync(locale, ct).ConfigureAwait(false);

                // 猜测 entityId（thing:<id>）
                string entityId = null;
                try
                {
                    var pid = ctx?.Request?.ParticipantIds ?? Array.Empty<string>();
                    foreach (var p in pid)
                    {
                        if (string.IsNullOrWhiteSpace(p)) continue;
                        if (p.StartsWith("thing:")) { entityId = p; break; }
                        if (p.StartsWith("server:")) { var id = p.Substring(7); if (int.TryParse(id, out var n)) { entityId = $"thing:{n}"; break; } }
                    }
                }
                catch { }
                if (string.IsNullOrWhiteSpace(entityId)) return new ComposerOutput { SystemLines = lines, ContextBlocks = Array.Empty<ContextBlock>() };

                // 读取服务器温度（当前 WorldDataService 返回固定 37；后续 M2 会扩展）
                var snap = await _world.GetAiServerSnapshotAsync(entityId, ct).ConfigureAwait(false);
                int t = snap?.TemperatureC ?? 37;
                var title = _loc?.Get(locale, "ui.server.env.temp.title", "[Server Room Temperature]") ?? "[Server Room Temperature]";
                string line = null;
                if (t < 30) line = preset?.Env?.temp_low;
                else if (t < 70) line = preset?.Env?.temp_mid;
                else line = preset?.Env?.temp_high;
                if (!string.IsNullOrWhiteSpace(line))
                {
                    lines.Add(title);
                    lines.Add(line);
                }
            }
            catch { }
            return new ComposerOutput { SystemLines = lines, ContextBlocks = Array.Empty<ContextBlock>() };
        }
    }
}
