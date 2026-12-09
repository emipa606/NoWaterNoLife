using Verse;

namespace MizuMod;

public class GenStep_HiddenWaterSpot : GenStep
{
    private readonly int allSpotNum = 100;
    private readonly int blockSizeX = 30;
    private readonly int blockSizeZ = 30;

    public override int SeedPart => 38449900;

    public override void Generate(Map map, GenStepParams parms)
    {
        map.GetComponent<MapComponent_HiddenWaterSpot>()
            .CreateWaterSpot(blockSizeX, blockSizeZ, allSpotNum * map.Area / (250 * 250));
    }
}