using Quintessential;
using Quintessential.Components;
using Quintessential.Serialization;

namespace HalvingMetallurgyCampaign.Components;

public class VisualModifierRoot : IPuzzleComponent
{
    public int modifier;
    private static readonly Codec<IPuzzleComponent> CODEC = Codec<IPuzzleComponent>.Create(
        Codecs.INT.Seal<IPuzzleComponent>(
            "Modifier", static (c) => ((VisualModifierRoot)c).modifier, 0
        ),
        static (f) => new VisualModifierRoot() { modifier = f }
    );

    internal static void Register()
    {
        Puzzle.RegisterComponent(Id, CODEC);
    }

    public static readonly Identifier Id = HMC.Instance.GetIdentifier("visual_modifier_root");
    Identifier IComponentBase<Puzzle>.Id => Id;

    public void OnBind(Puzzle self)
    {
    }

    public void OnUnbind(Puzzle self)
    {
    }
}
