using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RimAI.Core.Source.Modules.Prompting.Models;
using RimAI.Core.Source.Infrastructure.Localization;

namespace RimAI.Core.Source.Modules.Prompting.Composers.ChatUI
{
	internal sealed class PlayerTitleComposer : IPromptComposer
	{
		private readonly ILocalizationService _locSvc;

		public PlayerTitleComposer(ILocalizationService locSvc)
		{
			_locSvc = locSvc;
		}

		public PromptScope Scope => PromptScope.ChatUI;
		public int Order => 1; // 紧随系统基底之后
		public string Id => "player_title";

		public Task<ComposerOutput> ComposeAsync(PromptBuildContext ctx, CancellationToken ct)
		{
			var lines = new System.Collections.Generic.List<string>();
			var locale = ctx?.Locale ?? "en";
			var titleLoc = ctx?.PlayerTitle ?? (_locSvc?.Get(locale, "ui.chat.player_title.value", _locSvc?.Get("en", "ui.chat.player_title.value", "governor") ?? "governor") ?? (_locSvc?.Get("en", "ui.chat.player_title.value", "governor") ?? "governor"));
			var nameLoc = _locSvc?.Get(locale, "ui.chat.player_title.name", string.Empty) ?? string.Empty;
			var nameEn = _locSvc?.Get("en", "ui.chat.player_title.name", "[You should address the player as]") ?? "[You should address the player as]";
			var titleEn = ctx?.PlayerTitle ?? (_locSvc?.Get("en", "ui.chat.player_title.value", "governor") ?? "governor");
			bool useEn = string.IsNullOrWhiteSpace(nameLoc) || string.IsNullOrWhiteSpace(titleLoc);
			var name = useEn ? nameEn : nameLoc;
			var title = useEn ? titleEn : titleLoc;
			if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(title))
			{
				lines.Add(name + title);
			}
			return Task.FromResult(new ComposerOutput { SystemLines = lines, ContextBlocks = System.Array.Empty<ContextBlock>() });
		}
	}
}




