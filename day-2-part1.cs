Console.Write("Enter waypoints: ");
var waypoints = Console.ReadLine();
Console.Write("Enter program: ");
var program = Console.ReadLine();

if (string.IsNullOrEmpty(waypoints) || string.IsNullOrEmpty(program))
{
    Console.WriteLine("Invalid input");
    Environment.Exit(1);
}

var fullPath = waypoints;
var waypointIndex = 0;

foreach (char c in program)
{
    var subpath = fullPath.Substring(waypointIndex);
    var wasZero = false;

    var nextWaypoint = subpath.IndexOf(c);
    if (nextWaypoint == 0)
    {
        nextWaypoint = subpath.IndexOf(c, 1);
        wasZero = true;
    } 
    
    if( nextWaypoint == -1)
    {
        fullPath += waypoints;
        subpath = fullPath.Substring(waypointIndex);
        nextWaypoint = subpath.IndexOf(c);
    }

    if (wasZero)
    {
        nextWaypoint = subpath.IndexOf(c, 1);
    } 

    waypointIndex += nextWaypoint;
    if (waypointIndex > fullPath.Length)
    {
        fullPath += waypoints;
    }
}

Console.WriteLine($"Total distance {waypointIndex}");