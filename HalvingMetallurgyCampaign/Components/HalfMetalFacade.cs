using Quintessential;
using Quintessential.Components;
using System;
using System.Collections.Generic;

namespace HalvingMetallurgyCampaign.Components;

public class HalfMetalFacade : IAtomComponent
{
    private static readonly AtomType[] metals = new AtomType[5];

    private const int frames = 128;

    public static readonly Identifier Id = HMC.Instance.GetIdentifier("half_metal_facade");
    Identifier IComponentBase<Atom>.Id => Id;

    private static readonly Random rng = new(1729);

    private Atom host = null;

    public int frameOffset = 0;

    public HalfMetalFacade()
    {
    }

    public CycleEvent.CycleEventExecutionType CallbackType => CycleEvent.CycleEventExecutionType.None;

    public void OnAddToMolecule(Molecule molecule, HexIndex hexPos)
    {
    }

    public void OnBind(Atom self, Molecule arg1)
    {
        host = self;
        frameOffset = rng.GetInt(0, frames - 1);
    }

    public void OnClone(ref Atom cloned)
    {
    }

    public void OnCycleCallback(Sim sim, CycleEvent.CycleEventExecutionType executionType)
    {
    }

    public void OnRemoveFromMolecule(Molecule molecule, HexIndex hexPos)
    {
    }

    public void OnReplace(AtomType newType)
    {
    }

    public void OnUnbind(Atom self, Molecule arg1)
    {
        host = null;
    }

    public void OnRender(Action doRender, ref AtomType type, ref Vector2 translation, ref float scaleMultiplier, ref float opacityMultiplier, ref float height, ref float shadowStrength, ref float shadowOffset, ref float shadowAngle, Texture shadow, Texture overlayEffect, bool isOutputRender, SolutionEditorBase solutionEditor)
    {
        int belowIndex = host.atomType.Id.name switch
        {
            "faux_wolfram" => 0,
            "faux_vulcan" => 1,
            "faux_nickel" => 2,
            "faux_zinc" => 3,
            "faux_sednum" => 4,
            "faux_osmium" => -1,
            _ => -2
        };

        if (belowIndex == -2)
        {
            goto skipShake;
        }

        int frame = ((int)(60f * Time.NowInSeconds()) + frameOffset) % frames;
        if (belowIndex >= 0 && frame >= (frames >> 1))
        {
            type = metals[belowIndex];
        }
        translation += new Vector2(rng.GetInt(-2, 2), rng.GetInt(-1, 1));
    skipShake:
        doRender();
    }

    internal static void Register()
    {
        metals[0] = AtomTypes.lead;
        metals[1] = AtomTypes.tin;
        metals[2] = AtomTypes.iron;
        metals[3] = AtomTypes.copper;
        metals[4] = AtomTypes.silver;

        QApi.AddComponentToAtom(Atoms.fauxLead.Id, static (_) => new HalfMetalFacade());
    }
}