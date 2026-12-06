using RimWorld;
using Verse;

namespace MSDrugMix;

public class PlaceWorker_MSDrugMixHopper : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        for (var i = 0; i < 4; i++)
        {
            var c = loc + NewMethod(i);
            if (!c.InBounds(map))
            {
                continue;
            }

            var thingList = c.GetThingList(map);
            if (thingList.Any(listThing =>
                    GenConstruct.BuiltDefOf(listThing.def) is ThingDef { building: not null, defName: "MSDrugMixer" } &&
                    IsCorrectSide(listThing, c)))
            {
                return true;
            }
        }

        return "MustPlaceNextToHopperAccepter".Translate();
    }

    private static IntVec3 NewMethod(int i)
    {
        return GenAdj.CardinalDirections[i];
    }

    private static bool IsCorrectSide(Thing t, IntVec3 c)
    {
        var tRot = t.Rotation;
        var tPos = t.Position;
        switch (tRot.AsInt)
        {
            case 0 when c.x > tPos.x:
            case 1 when c.z >= tPos.z:
            case 2 when tPos.x > c.x:
            case 3 when tPos.z >= c.z:
                return true;
            default:
                return false;
        }
    }
}