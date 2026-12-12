using System;
using SlackOfDescent;

namespace RopeBonds;

internal sealed class Crawl(BoneLayer body)
{
    private const string Controller = NativeEventNames.EnginePrefix + "objects/objController/3/";
    private const string Interaction = NativeEventNames.EnginePrefix + "objects/objControllableDoll/4/";
    private const double Speed = 30;

    public void Attach(ModContext context)
    {
        context.Subscribe("ropebonds.crawl.move", NativeEventNames.StepBegin, NativeEventPhase.Before, _ => Move());
        foreach (string action in new[] { "0/13", "0/17", "0/18", "0/22", "0/23", "2/6", "2/11" })
            context.Subscribe("ropebonds.crawl.block." + action, Controller + action, NativeEventPhase.Before, BlockAction);
        foreach (int target in new[] { 385, 390, 398, 399, 400 })
            context.Subscribe("ropebonds.crawl.interact." + target, Interaction + target + "/0", NativeEventPhase.Before, BlockInteraction);
        context.Subscribe("ropebonds.crawl.unbind", Controller + "0/28", NativeEventPhase.Before, value => BindFlag(value, false));
        context.Subscribe("ropebonds.crawl.rebind", Controller + "0/28", NativeEventPhase.After, value => BindFlag(value, true));
    }

    private ActorContext? Target(NativeGameEvent value)
    {
        if (value.Actor is not { } controller) return null;
        foreach (var actor in body.Actors)
            if (Active(actor) && NativeActorActions.Controller(actor) == controller.Instance) return actor;
        return null;
    }

    private static bool Active(ActorContext actor) =>
        !actor.Instance.Destroyed && actor.Instance.Active && actor.Read("BINDED") == 0;

    private void BlockAction(NativeGameEvent value)
    {
        if (Target(value) is not null) value.Handled = true;
    }

    private void BlockInteraction(NativeGameEvent value)
    {
        if (value.Actor is { } actor && body.Holds(actor.Id)) value.Handled = true;
    }

    private void BindFlag(NativeGameEvent value, bool bound)
    {
        if (Target(value) is not { } actor) return;
        actor.Write("HALFBINDED", bound ? 1 : 0);
        if (bound) value.Actor!.Write("BindCounter", 0);
    }

    private void Move()
    {
        foreach (var actor in body.Actors)
        {
            if (!Active(actor)) continue;
            actor.Write("HALFBINDED", 1);
            if (!NativeActorActions.MotionMatches(actor, "DOWN_0")) NativeActorActions.Motion(actor, "DOWN_0");
            actor.HorizontalSpeed = 0;
            if (actor.VerticalSpeed < 0) actor.VerticalSpeed = 0;
            if (actor.World.Globals.ReadOr("PlayerHP").Number <= 0 || !NativeActorActions.Grounded(actor)) continue;
            var input = actor.Services.Frame.Input;
            int direction = (input.Down(NativeActorActions.Key(actor, 1)) ? 1 : 0) - (input.Down(NativeActorActions.Key(actor, 0)) ? 1 : 0);
            if (direction == 0) continue;
            actor.Write("Direction", direction);
            double rate = Math.Clamp(actor.World.Engine.Read("room_speed").Number, 1, 60);
            NativeActorActions.MoveHorizontal(actor, direction * Speed / rate);
        }
    }
}
