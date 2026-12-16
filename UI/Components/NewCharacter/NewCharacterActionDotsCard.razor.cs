using Microsoft.AspNetCore.Components;
using Models.Characters;
using Models.Settings;
using UI.ViewModels;

namespace UI.Components.NewCharacter;
public partial class NewCharacterActionDotsCard
{
	[Parameter, EditorRequired]
	public Character Character { get; set; } = Character.Empty();

	[Parameter, EditorRequired]
	public GameSetting GameSetting { get; set; } = EmptyGameSetting.Game();

	private V4ActionDots ViewModel { get; set; } = V4ActionDots.Empty();

	string HeritageSuggestion => GameSetting.Heritages
		.FirstOrDefault(h => h.Name == Character.Dossier.Heritage.Name)?.SuggestedActions ?? string.Empty;
	
	string BackgroundSuggestion => GameSetting.Backgrounds
		.FirstOrDefault(b => b.Name == Character.Dossier.Background.Name)?.SuggestedActions ?? string.Empty;
	
	protected override void OnParametersSet()
	{
		ViewModel = new(Character, GameSetting, Character.Playbook.Name);

		base.OnParametersSet();
	}

	static string DotLabel(string actionName, int dot, bool isFilled) =>
		$"{actionName} dot {dot} {(isFilled ? "filled" : "unfilled")}";
}
