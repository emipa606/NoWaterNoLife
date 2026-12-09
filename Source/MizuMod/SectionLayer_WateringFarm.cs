using RimWorld;
using UnityEngine;
using Verse;

namespace MizuMod;

public class SectionLayer_WateringFarm : SectionLayer
{
    private readonly Material material = new(MatBases.Snow);

    private readonly Texture2D texture = ContentFinder<Texture2D>.Get("Things/Mizu_Watering");

    public SectionLayer_WateringFarm(Section section)
        : base(section)
    {
        relevantChangeTypes = MapMeshFlagDefOf.Terrain;
        material.mainTexture = texture;
        material.color = new Color(1f, 1f, 1f, 0.1f);
    }

    public override void Regenerate()
    {
        var wateringComp = Map.GetComponent<MapComponent_Watering>();

        ClearSubMeshes(MeshParts.All);
        foreach (var current in section.CellRect)
        {
            if (wateringComp.Get(Map.cellIndices.CellToIndex(current)) > 0)
            {
                Printer_Plane.PrintPlane(this, current.ToVector3Shifted(), Vector2.one, material);
            }
        }

        FinalizeMesh(MeshParts.All);
    }

    // 仮
    private static void MakeBaseGeometry(Section section, LayerSubMesh sm, AltitudeLayer altitudeLayer)
    {
        sm.Clear(MeshParts.Verts | MeshParts.Tris);
        var cellRect = new CellRect(section.botLeft.x, section.botLeft.z, 17, 17);
        cellRect.ClipInsideMap(section.map);
        var y = altitudeLayer.AltitudeFor();
        sm.verts.Capacity = cellRect.Area * 9;
        for (var i = cellRect.minX; i <= cellRect.maxX; i++)
        {
            for (var j = cellRect.minZ; j <= cellRect.maxZ; j++)
            {
                sm.verts.Add(new Vector3(i, y, j));
                sm.verts.Add(new Vector3(i, y, j + 0.5f));
                sm.verts.Add(new Vector3(i, y, j + 1));
                sm.verts.Add(new Vector3(i + 0.5f, y, j + 1));
                sm.verts.Add(new Vector3(i + 1, y, j + 1));
                sm.verts.Add(new Vector3(i + 1, y, j + 0.5f));
                sm.verts.Add(new Vector3(i + 1, y, j));
                sm.verts.Add(new Vector3(i + 0.5f, y, j));
                sm.verts.Add(new Vector3(i + 0.5f, y, j + 0.5f));
            }
        }

        var num = cellRect.Area * 8 * 3;
        sm.tris.Capacity = num;
        var num2 = 0;
        while (sm.tris.Count < num)
        {
            sm.tris.Add(num2 + 7);
            sm.tris.Add(num2);
            sm.tris.Add(num2 + 1);
            sm.tris.Add(num2 + 1);
            sm.tris.Add(num2 + 2);
            sm.tris.Add(num2 + 3);
            sm.tris.Add(num2 + 3);
            sm.tris.Add(num2 + 4);
            sm.tris.Add(num2 + 5);
            sm.tris.Add(num2 + 5);
            sm.tris.Add(num2 + 6);
            sm.tris.Add(num2 + 7);
            sm.tris.Add(num2 + 7);
            sm.tris.Add(num2 + 1);
            sm.tris.Add(num2 + 8);
            sm.tris.Add(num2 + 1);
            sm.tris.Add(num2 + 3);
            sm.tris.Add(num2 + 8);
            sm.tris.Add(num2 + 3);
            sm.tris.Add(num2 + 5);
            sm.tris.Add(num2 + 8);
            sm.tris.Add(num2 + 5);
            sm.tris.Add(num2 + 7);
            sm.tris.Add(num2 + 8);
            num2 += 9;
        }

        sm.FinalizeMesh(MeshParts.Verts | MeshParts.Tris);
    }
}