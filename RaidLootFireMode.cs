// ReSharper disable InconsistentNaming
namespace DefaultFireModeFixer;

using System.Reflection;
using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Generators.Loot;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Location;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.InRaid;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1337)]
public class RaidLootFireMode(TemplateTable templateTable)
    : IOnLoad
{
    private static TemplateTable? _raidLootTemplateTable;

    public Task OnLoadAsync(CancellationToken token)
    {
        _raidLootTemplateTable = templateTable;
        new LooseLootPatch().Enable();
        new AirdropLootPatch().Enable();
        
        return Task.CompletedTask;
    }

    private static void FixLootFireModes(IEnumerable<Item> items)
    {
        var templates = _raidLootTemplateTable?.Items;
        if (templates == null)
        {
            return;
        }

        foreach (var item in items)
        {
            var upd = item.Upd;
            var fireMode = upd?.FireMode;
            if (upd == null || fireMode?.FireMode != "single")
            {
                continue;
            }

            if (!templates.TryGetValue(item.Template, out var template) || template.Properties.WeapFireType?.Contains("fullauto") != true)
            {
                continue;
            }

            fireMode.FireMode = "fullauto";
        }
    }

    private class LooseLootPatch : AbstractPatch
    {
        protected override MethodBase? GetTargetMethod()
        {
            return AccessTools.Method(typeof(LocationLootGenerator), "CreateDynamicLootItem");
        }

        [PatchPostfix]
        private static void Postfix(ContainerItem __result)
        {
            if (__result.Items != null)
            {
                FixLootFireModes(__result.Items);
            }
        }
    }

    private class AirdropLootPatch : AbstractPatch
    {
        protected override MethodBase? GetTargetMethod()
        {
            return AccessTools.Method(typeof(AirdropService), nameof(AirdropService.GenerateAirdropLoot));
        }

        [PatchPostfix]
        private static void Postfix(GetAirdropLootResponse __result)
        {
            FixLootFireModes(__result.Container);
        }
    }
}
