using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;

namespace _2EditDatabase;

/// <summary>
/// This is the replacement for the former package.json data. This is required for all mods.
///
/// This is where we define all the metadata associated with this mod.
/// You don't have to do anything with it, other than fill it out.
/// All properties must be overriden, properties you don't use may be left null.
/// It is read by the mod loader when this mod is loaded.
/// </summary>
public record ModMetadata : AbstractModMetadata
{
    /// <summary>
    /// Any string can be used for a modId, but it should ideally be unique and not easily duplicated
    /// a 'bad' ID would be: "mymod", "mod1", "questmod"
    /// It is recommended (but not mandatory) to use the reverse domain name notation,
    /// see: https://docs.oracle.com/javase/tutorial/java/package/namingpkgs.html
    /// </summary>
    public override string ModGuid { get; init; } = "com.acidphantasm.defaultfiremode";
    public override string Name { get; init; } = "Default Firemode Fixer";
    public override string Author { get; init; } = "acidphantasm";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string? License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class DefaultFireMode(
    ISptLogger<DefaultFireMode> logger,
    DatabaseService databaseService,
    ItemHelper itemHelper)
    : IOnLoad
{
    
    public Task OnLoad()
    {
        EditWeapFireType();
        return Task.CompletedTask;
    }
    
    private void EditWeapFireType()
    {
        // Let's edit settings in the GLOBALS file (database/globals.json)
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            if (itemHelper.IsOfBaseclass(item.Id, BaseClasses.WEAPON) && item.Properties?.WeapFireType != null)
            {
                item.Properties.WeapFireType = item.Properties.WeapFireType.OrderByDescending((x) => x.Length).ToHashSet();
            }
        }
    }
}
