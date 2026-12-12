using System;
using SlackOfDescent;

namespace RopeBonds;

internal sealed class DeathShow(ActorContext actor)
{
    private static readonly (string Bone, string Sprite)[] Tips =
    [
        ("HAND3_ABOVE", "sprHand3_Above"),
        ("HAND3_BELOW", "sprHand3_Below"),
        ("FOOT3_ABOVE", "sprFoot3_Above"),
        ("FOOT3_BELOW", "sprFoot3_Below")
    ];
    private readonly double start = actor.Services.Frame.GameTime;
    private int step;

    public void Tick()
    {
        if (!actor.World.Globals.ReadOr("config_Blood").Truth)
        {
            step = Tips.Length;
            return;
        }
        double elapsed = actor.Services.Frame.GameTime - start;
        while (step < Tips.Length && elapsed >= step * .1)
        {
            var (bone, sprite) = Tips[step++];
            if (actor.Part(bone) is { } tip && actor.World.Constants.TryGetValue(sprite, out var id))
                Separate(tip, id.Int);
        }
    }

    private void Separate(ActorContext tip, int sprite)
    {
        ActorContext piece = actor.Services.Instances.Spawn("objCutParts", tip.X, tip.Y);
        piece.Write("sprite_index", sprite);
        piece.Write("image_index", tip.Read("PartPicture"));
        piece.Write("image_xscale", actor.Read("Direction"));
        piece.Write("rot", tip.Read("image_angle"));
        piece.Write("rotSpeed", 15);
        piece.Write("vspeed", -8);
        piece.Write("hspeed", Random.Shared.NextDouble() * -10 * actor.Read("Direction"));
        piece.Write("gravity", .9);
        piece.Write("width", 3);
        piece.Write("height", 3);
        piece.Write("offsetx", 1);
        piece.Write("offsety", 1);
        piece.Write("blood", 1);
        actor.Services.Instances.UserEvent(piece, 0);
        tip.Write("image_alpha", 0);
        actor.Call("Fluid", tip.X, tip.Y, actor.World.Constants["COLOR_BLOOD"], 24, 5, 15, 0, 360, .5);
    }
}
