using HalvingMetallurgyCampaign.Components;
using Quintessential;

namespace HalvingMetallurgyCampaign;

public class HMC : QuintessentialMod, IDataMod {
    public static HMC Instance
    {
        get;
    }
    public override string ModId => "halving_metallurgy_campaign";

    public override void Load() {
        Instance.Log.Info("Good morning, Saverio.");
    }

    public override void LoadContent() {
        if (!PuzzleSelectScreen.HasDRM())
        {
            Instance.Log.Warn("Unbought DLC: De Re Metallica.");
        }
        Atoms.Init();
        Instance.Log.Info("Registering Components");
        HalfMetalFacade.Register();
        HalfMetalFacader.Init();
        VisualModifierRoot.Register();
        Instance.Log.Info("Ok.");
        Tips.RegisterTips();

    }
    public override void LoadCompatContent() { }
    public override void FinaliseContent() { }

    public override void PostLoad() {}
    public override void Unload() { }
}
