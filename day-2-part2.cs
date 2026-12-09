using System.Diagnostics;

Console.Write("Enter waypoints: ");
//var waypoints = Console.ReadLine();
var waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
Console.Write("Enter program: ");
var program = Console.ReadLine();

if (string.IsNullOrEmpty(waypoints) || string.IsNullOrEmpty(program))
{
    Console.WriteLine("Invalid input");
    Environment.Exit(1);
}

var uniqueInstructions = program.GroupBy(x => x).ToDictionary(x=> x.Key, x => x.Count());

var position = 0;
var totalDistance = 0;

while(uniqueInstructions.Count > 0)
{
    var keys = uniqueInstructions.Keys;
    char furthestKey = 'a';
    var furthestIndex = 0;

    foreach (var key in keys)
    {
        var distance = GetDistance(key, position);

        if (distance >= furthestIndex)
        {
            furthestIndex = distance;
            furthestKey = key;
        }
    }

    totalDistance += furthestIndex;

    if (position + furthestIndex > waypoints.Length)
    {
        var wrappedLength = (position + furthestIndex) - waypoints.Length;
        position = wrappedLength;
    } else
    {
        position += furthestIndex;
    }

    uniqueInstructions[furthestKey]--;
    if(uniqueInstructions[furthestKey] == 0)
    {
        uniqueInstructions.Remove(furthestKey);
    }
}

Console.WriteLine($"Total distance {totalDistance}");

int GetDistance(char key, int startingPointA)
{
    var startingPoint = startingPointA != waypoints.Length ? startingPointA : 0;
    var nextWaypoint = waypoints.IndexOf(key, startingPoint);

    if (nextWaypoint == startingPoint)
    {
        var recD =  GetDistance(key, startingPoint + 1) + 1;
        return recD;
    } 

    if (nextWaypoint > 0)
    { 
        return nextWaypoint - startingPoint;
    }
    
    var remainingWaypoints = waypoints.Length - startingPoint;
    nextWaypoint = waypoints.IndexOf(key);
   
    return remainingWaypoints + nextWaypoint;
}