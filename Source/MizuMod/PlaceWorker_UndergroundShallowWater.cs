using Verse;

namespace MizuMod;

public class PlaceWorker_UndergroundShallowWater : PlaceWorker_UndergroundWater
{
    protected override MapComponent_WaterGrid WaterGrid
    {
        get
        {
            if (field != null)
            {
                return field;
            }

            var visibleMap = Find.CurrentMap;
            field = visibleMap.GetComponent<MapComponent_ShallowWaterGrid>();

            return field;
        }
    }
}