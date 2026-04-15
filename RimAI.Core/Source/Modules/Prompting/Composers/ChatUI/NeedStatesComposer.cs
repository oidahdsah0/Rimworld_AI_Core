using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RimAI.Core.Source.Modules.Prompting.Models;

namespace RimAI.Core.Source.Modules.Prompting.Composers.ChatUI
{
	internal sealed class NeedStatesComposer : IPromptComposer
	{
		private readonly RimAI.Core.Source.Modules.World.IWorldDataService _world;

		public NeedStatesComposer(RimAI.Core.Source.Modules.World.IWorldDataService world)
		{
			_world = world;
		}

		public PromptScope Scope => PromptScope.ChatUI;
		public int Order => 84;
		public string Id => "need_states";

		public async Task<ComposerOutput> ComposeAsync(PromptBuildContext ctx, CancellationToken ct)
		{
			var lines = new System.Collections.Generic.List<string>();
			try
			{
				var list = await _world.GetMoodThoughtOffsetsAsync(ctx?.Request?.PawnLoadId ?? 0, 10, ct).ConfigureAwait(false);
				if (list != null && list.Count > 0)
				{
					var title = ctx?.L?.Invoke("prompt.section.need_states", "[Need States]") ?? "[Need States]";
					var sep = ctx?.L?.Invoke("prompt.punct.list_semicolon", "; ") ?? "; ";
					var items = list.Select(t => $"{t.Label}({(t.MoodOffset > 0 ? "+" : string.Empty)}{t.MoodOffset})");
					lines.Add(title + " " + string.Join(sep, items));
				}
			}
			catch { }
			return new ComposerOutput { SystemLines = System.Array.Empty<string>(), ContextBlocks = System.Array.Empty<ContextBlock>() };
		}
	}
}


