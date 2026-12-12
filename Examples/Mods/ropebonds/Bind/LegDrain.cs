using System;
using SlackOfDescent;

namespace RopeBonds;

internal sealed class LegDrain(ActorContext actor)
{
    private const double Interval = .5;
    private DeathShow? death;
    private double nextDrain = actor.Services.Frame.GameTime + Interval;
    private double stamina = actor.World.Globals.ReadOr("PlayerST").Number;

    public void Tick()
    {
        if (!actor.Instance.Active) return;
        double hp = actor.World.Globals.ReadOr("PlayerHP").Number;
        if (hp > 0) Drain(hp);
        if (actor.World.Globals.ReadOr("PlayerHP").Number <= 0)
        {
            death ??= new DeathShow(actor);
            death.Tick();
        }
    }

    private void Drain(double hp)
    {
        var globals = actor.World.Globals;
        bool blood = globals.ReadOr("config_Blood").Truth;
        double current = globals.ReadOr("PlayerST").Number;
        stamina = blood ? current : Math.Min(stamina, current);
        if (current > stamina) globals.Write("PlayerST", stamina);
        if (actor.Services.Frame.GameTime < nextDrain) return;
        nextDrain += Interval;
        if (!blood && stamina > 0)
        {
            stamina = Math.Max(0, stamina - 5);
            globals.Write("PlayerST", stamina);
            return;
        }
        hp = Math.Max(0, hp - (blood ? 5 : 2));
        globals.Write("PlayerHP", hp);
        if (blood) PlayDamageVoice(hp);
    }

    private void PlayDamageVoice(double hp)
    {
        double max = actor.World.Globals.ReadOr("PlayerHPMAX", 100).Number;
        actor.Call(hp < max * .25 ? "DamageVoiceRandom_High" : hp < max * .5 ? "DamageVoiceRandom_Mid" : "DamageVoiceRandom_Low");
    }
}
