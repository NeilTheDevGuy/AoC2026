using System.Text;
using System.Xml;

namespace AoC2026.Days;

public static class Day2
{
    public static async Task Run()
    {
        var input = await InputGetter.GetAllAsString(2);
        var waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
        var timedExecutor = new TimedExecutor();
        await timedExecutor.ExecuteTimed(() => PartOne(input, waypoints)); //3856        
        await timedExecutor.ExecuteTimed(() => PartTwo(input, waypoints)); //6415
    }

    private static async Task PartOne(string input, string waypoints)
    {        
        var distance = RunProgram(input, waypoints);
        Console.WriteLine($"PartOne: {distance}");
    }

    private static async Task PartTwo(string input, string waypoints)
    {        
        var waypointIdx = 0;

        StringBuilder oldProgram = new(input);
        StringBuilder newProgram = new();

        while (oldProgram.Length > 0)
        {            
            if (waypoints.IndexOf('r', waypointIdx + 1) <= 0 ||
                waypoints.IndexOf('o', waypointIdx + 1) <= 0 ||
                waypoints.IndexOf('y', waypointIdx + 1) <= 0 ||
                waypoints.IndexOf('g', waypointIdx + 1) <= 0 || 
                waypoints.IndexOf('b', waypointIdx + 1) <= 0 || 
                waypoints.IndexOf('v', waypointIdx + 1) <= 0 )
            {
                waypoints += waypoints; //This would be 100000x more efficient if we wrapped around to the start of the string instead.
            }

            var availInstructions = oldProgram.ToString().Distinct().ToList();
            var furthestIntruction = GetNextFurthestInstruction(waypoints, waypointIdx, availInstructions);
            waypointIdx = waypoints.IndexOf(furthestIntruction, waypointIdx + 1);
            newProgram.Append(furthestIntruction);
            //Remove one of the instructions from the oldProgram, shouldn't matter which one.
            for (int i = 0; i < oldProgram.Length; i++){
                if (oldProgram[i] == furthestIntruction)
                {
                    oldProgram.Remove(i, 1);
                    break;
                }
            }
        }
        Console.WriteLine($"New Program: {newProgram}");
        var distance = RunProgram(newProgram.ToString(), waypoints);
        Console.WriteLine($"PartTwo: {distance}");
    }

    private static long RunProgram(string input, string waypoints)
    {
        var waypointIdx = 0;
        long distance = 0;

        foreach (var waypoint in input)
        {
            if (waypoints.IndexOf(waypoint, waypointIdx + 1) <= 0)
            {
                waypoints += waypoints; //This would be 100000x more efficient if we wrapped around to the start of the string instead.
            }
            var nextWaypoint = waypoints.IndexOf(waypoint, waypointIdx + 1);
            var thisDistance = nextWaypoint - waypointIdx;
            distance += thisDistance;
            waypointIdx = nextWaypoint;            
        }
        
        return distance;
    }

    private static char GetNextFurthestInstruction(string waypoints, int waypointIdx, List<char> availInstructions)
    {
        Dictionary<char,int> dists = [];

        foreach (var instr in availInstructions)
        {
            var dist = waypoints.IndexOf(instr, waypointIdx + 1);
            dists.Add(instr, dist);
        }
    
        return dists.MaxBy(kv => kv.Value).Key;
    }
}
