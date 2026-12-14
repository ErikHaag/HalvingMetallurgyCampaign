using Lithos;

namespace HalvingMetallurgyCampaign;
internal static class Tips
{
    internal static void RegisterTips()
    {
        LApi.PrepareTipPuzzles(HMC.Instance, "hmc-t-", "Divide And Conquer");

        LApi.RegisterTip(HMC.Instance.GetIdentifier("halves"), new()
        {
            name = HalvingMetallurgy.Glyphs.Halves.name,
            description = HMC.Instance.Translate("tips.halves"),
            fileName = "HalvingMetallurgyCampaign/halves",
            simulationOffset = new Vector2(20f, 31f)
        });
    }
}
