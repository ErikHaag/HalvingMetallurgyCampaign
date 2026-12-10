using HalvingMetallurgyCampaign.Components;
using MonoMod;

[MonoModPatch(nameof(SolutionEditorScreen))]
public class patch_SolutionEditorScreen
{
    [MonoModIgnore]
    public extern void orig_StartPlayback(Sim sim);

    public void StartPlayback(Sim sim)
    {
        orig_StartPlayback(sim);
        Common.StartPlayback((SolutionEditorScreen)(object)this, sim);
    }
}
