using Quintessential;
namespace HalvingMetallurgyCampaign;

public static class Atoms
{
    internal static AtomType fauxLead, fauxWolfram, fauxTin, fauxVulcan, fauxIron, fauxNickel, fauxCopper, fauxZinc, fauxSilver, fauxSednum, fauxGold, fauxOsmium;

    private static AtomType Clone(AtomType atom)
    {
        return new AtomType()
        {
            isMetallic = atom.isMetallic,
            metallicTextures = atom.metallicTextures,
            symbol = atom.symbol,
            shadow = atom.shadow
        };
    }

    internal static void Init()
    {
        fauxLead = Clone(AtomTypes.lead);
        fauxWolfram = Clone(AtomTypes.tin);
        fauxTin = Clone(AtomTypes.tin);
        fauxVulcan = Clone(AtomTypes.iron);
        fauxIron = Clone(AtomTypes.iron);
        fauxNickel = Clone(AtomTypes.copper);
        fauxCopper = Clone(AtomTypes.copper);
        fauxZinc = Clone(AtomTypes.silver);
        fauxSilver = Clone(AtomTypes.silver);
        fauxSednum = Clone(AtomTypes.gold);
        fauxGold = Clone(AtomTypes.gold);
        fauxOsmium = Clone(AtomTypes.gold);

        HMC.Instance.AddAtomType(fauxLead, "faux_lead");
        HMC.Instance.AddAtomType(fauxWolfram, "faux_wolfram");
        HMC.Instance.AddAtomType(fauxTin, "faux_tin");
        HMC.Instance.AddAtomType(fauxVulcan, "faux_vulcan");
        HMC.Instance.AddAtomType(fauxIron, "faux_iron");
        HMC.Instance.AddAtomType(fauxNickel, "faux_nickel");
        HMC.Instance.AddAtomType(fauxCopper, "faux_copper");
        HMC.Instance.AddAtomType(fauxZinc, "faux_zinc");
        HMC.Instance.AddAtomType(fauxSilver, "faux_silver");
        HMC.Instance.AddAtomType(fauxSednum, "faux_sednum");
        HMC.Instance.AddAtomType(fauxGold, "faux_gold");
        HMC.Instance.AddAtomType(fauxOsmium, "faux_osmium");
        // remove from molecule editor
        QApi.ModAtomTypes.RemoveAll(static (a) => a.Id.namespc == HMC.Instance.ModId);
    }

}
