using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using Models.Characters;
using Models.Settings;
using Toolbelt.Blazor.HotKeys2;
using Icons = Microsoft.FluentUI.AspNetCore.Components.Icons;
using Microsoft.JSInterop;
using System.Text;

namespace UI.Pages;
public partial class CharacterSheet
{
	[Parameter, EditorRequired]
	public string Id { get; set; } = string.Empty;

	public GameSetting GameSetting { get; set; } = EmptyGameSetting.Game();

	public Character Character { get; set; } = Character.Empty();

	PlaybookSetting PlaybookSetting => GameSetting.GetPlaybookSetting(Character.Playbook.Name);

	private bool isSaving = false;

	private HotKeysContext? hotKeysContext;

	Icon SaveIcon => isSaving ? new Icons.Filled.Size32.CheckmarkCircle()
		: new Icons.Filled.Size28.Save();

	protected override void OnInitialized()
	{
		this.hotKeysContext = Hotkeys.CreateContext()
			.Add(ModCode.Ctrl, Code.S, HackSave, "Save character sheet");

		base.OnInitialized();
	}

	protected override async Task OnParametersSetAsync()
	{
		Character = await Storage.Load(Id);
		GameSetting = await Loader.LoadSetting(Character.GameName, Character.Language);

		await base.OnParametersSetAsync();
	}

	async ValueTask HackSave() => await Save();

	protected async virtual Task Save()
	{
		isSaving = true;
		try
		{
			await Storage.Save(Character!);
		}
		catch (Exception ex)
		{
			Toaster.ShowError($"Failed to save, contact arazni on github and let her know: {ex}");
			Console.Write(ex);
			isSaving = false;
			return;
		}

		Toaster.ShowSuccess("Saved!");
		isSaving = false;
	}

	async Task Download()
	{
		try
		{
			await Storage.Save(Character);
			var json = await Storage.GetFile(Character.Id);
			var bytes = Encoding.Unicode.GetBytes(json);
			using var memory = new MemoryStream(bytes);
			using var streamRef = new DotNetStreamReference(memory);
			await using var module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Index.razor.js");
			await module.InvokeVoidAsync("downloadFileFromStream", $"{Character.Dossier.Name} BitS.json", streamRef);
		}
		catch (Exception ex)
		{
			Toaster.ShowError($"Failed to download: {ex.Message}");
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (this.hotKeysContext != null)
			await this.hotKeysContext.DisposeAsync();
		GC.SuppressFinalize(this);
	}
}
