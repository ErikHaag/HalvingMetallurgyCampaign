using Quintessential;
using Quintessential.Components;

namespace HalvingMetallurgyCampaign.Components;

public class HalfMetalFacader : ISimComponent
{
    public static readonly Identifier Id = HMC.Instance.GetIdentifier("HalfMetalFacader");
    Identifier IComponentBase<Sim>.Id => Id;

    private bool displayedWarning = false;

    private static LocString errorEngine;
    private static LocString errorConsole;

    public CycleEvent.CycleEventExecutionType CallbackType => CycleEvent.CycleEventExecutionType.AfterEarlyGlyphs | CycleEvent.CycleEventExecutionType.AfterLateGlyphs;

    public void OnBind(Sim self)
    {
    }

    public void OnCycleCallback(Sim sim, CycleEvent.CycleEventExecutionType executionType)
    {
        foreach (Molecule m in sim.molecules)
        {
            foreach (var a in m.GetAtoms())
            {
                if (a.Value.atomType.Id.namespc != "halving_metallurgy")
                {
                    continue;
                }

                if (a.Value.atomType.Id.name is "beryl" or "osmium")
                {
                    sim.solutionEditor.HandleSimulationError(sim.solutionEditor.GetClampedCycleTime(), errorEngine, [HexGrid.standardGrid.ToPixelCoords(a.Key)]);
                    return;
                }

                if (a.Value.atomType.Id.name is "wolfram" or "vulcan" or "nickel" or "zinc" or "sednum")
                {
                    if (!displayedWarning)
                    {
                        HMC.Instance.Log.Warn(errorConsole);
                        displayedWarning = true;
                    }
                    a.Value.AddComponentSafe(HalfMetalFacade.Id, static () => new HalfMetalFacade());
                }
            }
        }
    }

    public void OnUnbind(Sim self)
    {
    }

    internal static void Init()
    {
        errorConsole = Translations.Translate("halving_metallurgy_campaign.error.unknown_element");
        errorEngine = Translations.Translate("halving_metallurgy_campaign.error.approximation_failure");
    }
}