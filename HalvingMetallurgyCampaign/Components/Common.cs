using Quintessential.Components;
using System;

namespace HalvingMetallurgyCampaign.Components;

public static class Common
{
    public static void StartPlayback(SolutionEditorScreen ses, Sim sim)
    {
        Puzzle p = ses.GetSolution().GetPuzzle();
        if (p.TryGetComponent(VisualModifierRoot.Id, out IPuzzleComponent component))
        {
            VisualModifierRoot cast = (VisualModifierRoot)component;
            switch (cast.modifier)
            {
                case 0:
                    // before half metal proxies are inserted
                    sim.AddComponent(new HalfMetalFacader());
                    break;
                default:
                    break;
            }
        }
    }
}