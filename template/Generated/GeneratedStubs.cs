// Declarations of the partial methods BossMod.SourceGen implements, copied from BossModReborn. Keep this file as it is.
// If a plugin update breaks the build with CS0759 / CS8795 in *.g.cs files, update it from upstream's GeneratedRegistries.cs,
// Config/GeneratedConfigMetadata.cs, Util/GeneratedEnumMetadata.cs, Util/GeneratedFactories.cs and Automation/Planner/GeneratedStrategies.cs.
namespace BossMod
{
    internal static partial class GeneratedRegistries
    {
        internal static partial void RegisterBossModules(Action<BossModuleRegistry.Info> register);
        internal static partial void RegisterZoneModules(Action<ZoneModuleRegistry.Info> register);
        internal static partial void RegisterRotationModules(Dictionary<Type, Autorotation.RotationModuleRegistry.Entry> modules, Dictionary<string, Type> modulesByName);
        internal static partial void RegisterActionDefinitions(ActionDefinitions definitions);
        internal static partial void RegisterConfigNodes(Action<Type, ConfigNode> register);
        internal static partial bool TryCreateBossComponent<T>(BossModule module, out T component) where T : BossComponent;
    }

    internal static partial class GeneratedConfigMetadata
    {
        private static partial void Register(Dictionary<Type, ConfigTypeMetadata> metadata);
    }

    internal static partial class GeneratedEnumMetadata
    {
        private static partial void Register(Dictionary<Type, Lazy<EnumMetadata>> metadata);
    }

    internal static partial class GeneratedFactories
    {
        private static partial void RegisterTypes(Dictionary<string, Type> types);
        internal static partial bool TryCreateStrategyRenderer(Type type, out Autorotation.IStrategyRenderer renderer);
        internal static partial bool TryCreatePropertyRenderer(Type type, out PropertyRenderer renderer);
        internal static partial R CreateUnmanagedRotation<R>(BossModule module) where R : QuestBattle.UnmanagedRotation;
    }
}

namespace BossMod.Autorotation
{
    internal static partial class GeneratedStrategies
    {
        internal static partial void AddStrategies<S>(RotationModuleDefinition definition) where S : struct;
        internal static partial T ConvertValues<T>(StrategyValues values) where T : struct;
    }
}