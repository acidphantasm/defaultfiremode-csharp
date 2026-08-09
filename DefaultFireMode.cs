namespace DefaultFireModeFixer;

using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1337)]
public class DefaultFireMode(
    TemplateTable templateTable,
    TradersTable tradersTable,
    ItemHelper itemHelper)
    : IOnLoad
{
    
    public Task OnLoadAsync(CancellationToken token)
    {
        SortWeaponFireType();
        FixTraderAssorts();
        return Task.CompletedTask;
    }

    private void SortWeaponFireType()
    {
        var items = templateTable.Items;

        foreach (var (_, item) in items)
        {
            if (itemHelper.IsOfBaseclass(item.Id, BaseClasses.WEAPON) && item.Properties?.WeapFireType != null)
            {
                item.Properties.WeapFireType = item.Properties.WeapFireType.OrderByDescending((x) => x.Length).ToHashSet();
            }
        }
    }
    
    private void FixTraderAssorts()
    {
        foreach (var trader in tradersTable.Values)
        {
            foreach (var item in trader.Assort.Items)
            {
                if (!itemHelper.IsItemInDb(item.Template) ||
                    !itemHelper.IsOfBaseclass(item.Template, BaseClasses.WEAPON))
                {
                    continue;
                }

                var itemWeapFireType = itemHelper.GetItem(item.Template).Value?.Properties?.WeapFireType;

                if (itemWeapFireType == null || !itemWeapFireType.Contains("fullauto"))
                {
                    continue;
                }

                item.Upd ??= new Upd();
                item.Upd.FireMode ??= new UpdFireMode();

                item.Upd.FireMode.FireMode = "fullauto";
            }
        }
    }
}
