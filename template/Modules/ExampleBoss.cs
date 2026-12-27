namespace BossMod.Custom.Example;

// A minimal new boss module. Replace the IDs with the real ones (see the README); as it is, it never activates.

public enum OID : uint
{
    Boss = 0xFFFFFF // the boss's object ID; the module starts when an actor with this ID appears
}

public enum AID : uint
{
    Firestorm = 0xFFFFFF // an action ID: cast by the boss, a circle of radius 6 around a location
}

sealed class Firestorm(BossModule module) : Components.SimpleAOEs(module, (uint)AID.Firestorm, 6f);

sealed class ExampleBossStates : StateMachineBuilder
{
    public ExampleBossStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Firestorm>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.WIP, Contributors = "you", GroupType = BossModuleInfo.GroupType.Hunt, GroupID = (uint)BossModuleInfo.HuntRank.A, NameID = 0)]
public sealed class ExampleBoss(WorldState ws, Actor primary) : SimpleBossModule(ws, primary);