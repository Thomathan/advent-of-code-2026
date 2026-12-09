using System.Diagnostics.Contracts;
using System.Xml.Schema;

var lines = new List<string>();
string? input;

Console.Write("Enter square: ");
while ((input = Console.ReadLine()) != "done")
{
    if (!string.IsNullOrEmpty(input))
    {
        lines.Add(input);
    }
}

var map = new int[lines.Count][];
int bound = lines.Count;

for(int i = 0; i < lines.Count; i++)
{   
    var line = lines[i];
    if  (bound != line.Length)
    {
       Console.WriteLine("Height and width do not match");
       Environment.Exit(1);
    }

    map[i] = new int[line.Length];

    for(var j = 0; j < line.Length; j++)
    {
        var point = line[j] == '#' ? 1 : 0;
        map[i][j] = point;
    }
}

var totalSquares = 0;

for(int i = 0; i < map.Length-1; i++)
{   
    var print = map[i];
    var maxSize = bound - i;

    for(var j = 0; j < print.Length-1; j++)
    {
        var value = print[j];
        
        if (value == 0)
        {
            continue;
        }

        //scan for squares
        var squares = CountSquares(i, j);
        totalSquares += squares;
    }
}

Console.WriteLine($"Total squares: {totalSquares}");

int CountSquares(int x, int y)
{
    var squares = 0;
    for(int a = y + 1; a < bound; a++)
    {
        var topRight = map[x][a];
        if (topRight == 0)
        {
            continue;
        }

        var width = a - y;
        
        if ((x + width) >= bound)
        {
            break;
        }

        var hasBottomLeft = map[x+width][y] == 1;
        var hasBottomRight = map[x+width][a] == 1;

        if (hasBottomLeft && hasBottomRight)
        {
            squares++;
        }
    }
    return squares;
}