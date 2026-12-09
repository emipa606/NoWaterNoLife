using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MizuMod;

public class CompDestroyMessage : ThingComp
{
    private List<DestroyMode> DestroyModes => Props.destroyModes;

    private string MessageKey => Props.messageKey;

    private CompProperties_DestroyMessage Props => (CompProperties_DestroyMessage)props;

    public override void PostDestroy(DestroyMode mode, Map previousMap)
    {
        base.PostDestroy(mode, previousMap);

        if (string.IsNullOrEmpty(MessageKey))
        {
            return;
        }

        if (DestroyModes == null || !DestroyModes.Contains(mode))
        {
            return;
        }

        MoteMaker.ThrowText(
            parent.TrueCenter() + new Vector3(0.5f, 0f, 0.5f),
            previousMap,
            MessageKey.Translate(),
            Color.white);
    }
}