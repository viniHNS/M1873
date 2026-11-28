using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;

namespace M1873;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.vinihns.m1873";
    public string Name { get; init; } = "Vini's M1873 'Trapdoor'";
    public string Author { get; init; } = "viniHNS";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public Range SptVersion { get; init; } = new("~4.1.6");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }

    // The .45-70 Government rounds the rifle fires are items of Lots of Ammo.
    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new Range("~3.0.6") },
        { "com.vinihns.lotsofammo", new Range("~2.0.0") },
    };

    public string? Url { get; init; } = "https://github.com/viniHNS/M1873";
    public string License { get; init; } = "MIT";
}

// runs right after WTT-CommonLib (Preload) and Lots of Ammo (Preload + 1), which owns the .45-70 rounds
[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class M1873Mod(
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    ISptLogger<M1873Mod> logger) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();

        await wttCommon.CustomItemServiceExtended.CreateCustomItems(assembly);
        await wttCommon.CustomWeaponPresetService.CreateCustomWeaponPresets(assembly);
        await wttCommon.CustomLocaleService.CreateCustomLocales(assembly);
        await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(assembly);

        logger.Success("[M1873] Springfield Model 1873 \"Trapdoor\" .45-70 rifle, barrel, rear sight and scout rail mount loaded.");
    }
}
