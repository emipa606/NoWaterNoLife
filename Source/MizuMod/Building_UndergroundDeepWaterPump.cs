using Verse;

namespace MizuMod;

public class Building_UndergroundDeepWaterPump : Building_UndergroundWaterPump
{
    protected override MapComponent_WaterGrid WaterGrid
    {
        get
        {
            if (field != null)
            {
                return field;
            }

            field = Map.GetComponent<MapComponent_DeepWaterGrid>();
            if (field == null)
            {
                Log.Message("[NoWaterNoLife]: Found no watergrid");
            }

            return field;
        }
    }
}