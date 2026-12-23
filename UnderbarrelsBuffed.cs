using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace UnderbarrelsBuffed;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.hazeofdream.underbarrelsbuffed";
    public string Name { get; init; } = "Underbarrels Buffed";
    public string Author { get; init; } = "Haze_of_dream";

    public List<string>? Contributors { get; init; } = null;

    public SemanticVersioning.Version Version { get; init; } = new("1.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");

    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = null;

    public string? Url { get; init; } = "https://github.com/Hazeofdream/UnderBarrelsBuffed";

    public bool HasPrepatcher { get; init; } = false;

    public List<string>? Incompatibilities { get; init; } = null;

    public string License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.SaveCallbacks - 1)]
public class UnderbarrelsBuffed(
    TemplateTable templateTable,
    ItemHelper itemHelper)
    : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var itemDatabase = templateTable.Items;

        foreach (var (itemId, item) in itemDatabase)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var props = item.Properties;
            if (props == null) continue;

            // Only target underbarrel grenade launchers
            if (itemHelper.IsOfBaseclass(itemId, "55818b014bdc2ddc698b456b"))
            {
                props.Ergonomics = 0.0;
                props.Weight = 0.5;
            }
        }

        return Task.CompletedTask;
    }
}