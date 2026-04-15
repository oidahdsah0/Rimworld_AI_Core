using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RimAI.Core.Source.Infrastructure.Localization;
using RimAI.Core.Source.Modules.Prompting.Models;

namespace RimAI.Core.Source.Modules.Prompting.Composers.Server
{
    // Prepends the inspection system base at the very top for ServerInspection scope
    internal sealed class ServerInspectionBaseComposer : IPromptComposer
    {
        private readonly ILocalizationService _loc;
        public ServerInspectionBaseComposer(ILocalizationService loc) { _loc = loc; }
        public PromptScope Scope => PromptScope.ServerInspection;
        public int Order => 1; // very early, before identity/persona/temperature
        public string Id => "server_inspection_base";

        public Task<ComposerOutput> ComposeAsync(PromptBuildContext ctx, CancellationToken ct)
        {
            var lines = new List<string>();
            try
            {
                var locale = ctx?.Locale ?? (_loc?.GetDefaultLocale() ?? "en");
                var title = _loc?.Get(locale, "ui.server.inspection.base.name", "[System Base]") ?? "[System Base]";
                var value = _loc?.Get(locale, "ui.server.inspection.base.value", "You are the colony's resident AI server. Be steady and factual; prefer structured, actionable outputs; avoid meta explanations.") ?? "You are the colony's resident AI server. Be steady and factual; prefer structured, actionable outputs; avoid meta explanations.";
                lines.Add(title);
                lines.Add(value);
            }
            catch { }
            return Task.FromResult(new ComposerOutput { SystemLines = lines, ContextBlocks = System.Array.Empty<ContextBlock>() });
        }
    }
}
